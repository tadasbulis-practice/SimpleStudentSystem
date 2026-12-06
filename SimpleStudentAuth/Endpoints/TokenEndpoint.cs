using System.Text;
using SimpleStudentAuth.Models;
using SimpleStudentAuth.Services;

namespace SimpleStudentAuth.Endpoints;

/// <summary>
/// POST /connect/token – OAuth 2.0 token endpoint (RFC 6749), stage 1: grant_type=client_credentials.
///
/// Request (Content-Type: application/x-www-form-urlencoded):
///   grant_type=client_credentials&amp;client_id=simplestudent-wpf&amp;client_secret=wpf-dev-secret&amp;scope=students.read
/// The client may also send its id and secret as "Authorization: Basic base64(id:secret)" (Swagger UI does).
/// scope is optional – without it the client gets all scopes it is allowed.
/// </summary>
public static class TokenEndpoint
{
    public static void MapTokenEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/connect/token", HandleAsync)
           .WithName("Token")
           .WithTags("OAuth 2.0")
           .WithSummary("Get an access token (client credentials)")
           .WithDescription("Form body: grant_type=client_credentials, client_id, client_secret, optional scope. " +
                            "Returns a JWT access token for the SimpleStudent APIs.")
           .Accepts<TokenRequestForm>("application/x-www-form-urlencoded")
           .Produces<TokenResponse>(StatusCodes.Status200OK)
           .Produces<TokenError>(StatusCodes.Status400BadRequest)
           .Produces<TokenError>(StatusCodes.Status401Unauthorized);
    }

    private static async Task<IResult> HandleAsync(
        HttpRequest request, IClientStore clients, ISecretHasher hasher, ITokenService tokens, ILoggerFactory loggers)
    {
        var log = loggers.CreateLogger("TokenEndpoint");

        if (!request.HasFormContentType)
            return Error("invalid_request", "Send the parameters as application/x-www-form-urlencoded.");

        var form = await request.ReadFormAsync();

        // 1. Grant type – only client_credentials in stage 1
        var grantType = form["grant_type"].ToString();
        if (string.IsNullOrEmpty(grantType)) return Error("invalid_request", "grant_type is missing.");
        if (grantType != "client_credentials")
            return Error("unsupported_grant_type", $"grant_type '{grantType}' is not supported (only client_credentials).");

        // 2. Who is asking: Basic header or form fields
        var (clientId, clientSecret) = ReadClientCredentials(request, form);
        if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
            return Error("invalid_client", "client_id and client_secret are required.", StatusCodes.Status401Unauthorized);

        var client = await clients.FindAsync(clientId);
        if (client is null || !client.Enabled || !hasher.Verify(clientSecret, client.SecretHash))
        {
            log.LogWarning("Rejected token request for client {ClientId}", clientId);
            // The same message for "unknown client" and "wrong secret" – do not tell an attacker which one it was
            return Error("invalid_client", "Unknown client or wrong secret.", StatusCodes.Status401Unauthorized);
        }

        // 3. Scopes: requested ⊆ allowed (nothing requested → everything allowed)
        var requested = form["scope"].ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var notAllowed = requested.Except(client.ScopeList).ToList();
        if (notAllowed.Count > 0)
            return Error("invalid_scope", $"Client '{clientId}' may not request: {string.Join(' ', notAllowed)}.");

        var granted = requested.Length > 0 ? requested.Distinct().ToList() : client.ScopeList.ToList();

        // 4. The token
        var response = tokens.CreateClientToken(client, granted);
        log.LogInformation("Token issued to {ClientId} with scope '{Scope}'", clientId, response.Scope);

        // Tokens must not be cached by browsers or proxies (RFC 6749 §5.1)
        request.HttpContext.Response.Headers.CacheControl = "no-store";
        return Results.Ok(response);
    }

    private static (string? Id, string? Secret) ReadClientCredentials(HttpRequest request, IFormCollection form)
    {
        var header = request.Headers.Authorization.ToString();
        if (header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header["Basic ".Length..].Trim()));
                var separator = decoded.IndexOf(':');
                if (separator > 0)
                    return (Uri.UnescapeDataString(decoded[..separator]), Uri.UnescapeDataString(decoded[(separator + 1)..]));
            }
            catch (FormatException)
            {
                return (null, null);
            }
        }

        return (form["client_id"].ToString(), form["client_secret"].ToString());
    }

    private static IResult Error(string error, string description, int status = StatusCodes.Status400BadRequest) =>
        Results.Json(new TokenError(error, description), statusCode: status);
}

/// <summary>Only for the Swagger document – the endpoint reads the form itself.</summary>
public sealed class TokenRequestForm
{
    /// <example>client_credentials</example>
    public string grant_type { get; set; } = "client_credentials";

    /// <example>simplestudent-wpf</example>
    public string client_id { get; set; } = "";

    /// <example>wpf-dev-secret</example>
    public string client_secret { get; set; } = "";

    /// <example>students.read students.write</example>
    public string? scope { get; set; }
}
