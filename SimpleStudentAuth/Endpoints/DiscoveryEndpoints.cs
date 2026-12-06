using Microsoft.Extensions.Options;
using SimpleStudentAuth.Configuration;
using SimpleStudentAuth.Services;

namespace SimpleStudentAuth.Endpoints;

/// <summary>
/// Standard discovery documents. An API needs only the issuer address: ASP.NET Core (AddJwtBearer), Node (jose),
/// Python (PyJWT) and PHP read /.well-known/openid-configuration, follow "jwks_uri" and download the public keys.
/// </summary>
public static class DiscoveryEndpoints
{
    public static void MapDiscoveryEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/.well-known/openid-configuration", (HttpRequest request, IOptions<AuthOptions> options) =>
            {
                // URLs of THIS request (e.g. http://simplestudentauth:8080 inside Docker, http://localhost:6050 outside),
                // so every caller gets addresses it can reach. The issuer is a fixed name from configuration.
                var baseUrl = $"{request.Scheme}://{request.Host}";
                return Results.Ok(new
                {
                    issuer = options.Value.Issuer,
                    token_endpoint = $"{baseUrl}/connect/token",
                    jwks_uri = $"{baseUrl}/.well-known/jwks.json",
                    grant_types_supported = new[] { "client_credentials" },
                    token_endpoint_auth_methods_supported = new[] { "client_secret_post", "client_secret_basic" },
                    scopes_supported = options.Value.Scopes.Keys,
                    id_token_signing_alg_values_supported = new[] { "RS256" },
                });
            })
           .WithName("OpenIdConfiguration")
           .WithTags("Discovery")
           .WithSummary("Discovery document (issuer, token endpoint, keys)");

        app.MapGet("/.well-known/jwks.json", (ISigningKeyProvider keys) =>
                Results.Ok(new { keys = new[] { keys.PublicJwk } }))
           .WithName("Jwks")
           .WithTags("Discovery")
           .WithSummary("Public keys (JWKS) to verify token signatures");
    }
}
