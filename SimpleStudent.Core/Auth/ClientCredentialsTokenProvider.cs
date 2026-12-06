using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SimpleStudent.Core.Auth;

/// <summary>
/// OAuth 2.0 client credentials: POST /connect/token with client_id + client_secret → JWT access token.
/// The token is cached and reused until shortly before it expires – one token request per hour, not per API call.
/// </summary>
public sealed class ClientCredentialsTokenProvider : ITokenProvider
{
    private static readonly TimeSpan RenewBeforeExpiry = TimeSpan.FromMinutes(1);

    private readonly ClientCredentials _credentials;
    private readonly HttpClient _http;
    private readonly TimeProvider _clock;
    private readonly SemaphoreSlim _lock = new(1, 1);     // two parallel API calls → still one token request

    private string? _token;
    private DateTimeOffset _expiresAt;

    public ClientCredentialsTokenProvider(ClientCredentials credentials, HttpClient? http = null, TimeProvider? clock = null)
    {
        _credentials = credentials;
        _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (IsValid) return _token!;

        await _lock.WaitAsync(cancellationToken);
        try
        {
            if (IsValid) return _token!;                   // another call got it while we were waiting

            var response = await RequestTokenAsync(cancellationToken);
            _token = response.AccessToken;
            _expiresAt = _clock.GetUtcNow().AddSeconds(response.ExpiresIn);
            return _token;
        }
        finally
        {
            _lock.Release();
        }
    }

    public void Invalidate() => _token = null;

    private bool IsValid => _token is not null && _clock.GetUtcNow() < _expiresAt - RenewBeforeExpiry;

    private async Task<TokenResponse> RequestTokenAsync(CancellationToken cancellationToken)
    {
        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _credentials.ClientId,
            ["client_secret"] = _credentials.ClientSecret,
        };
        if (!string.IsNullOrWhiteSpace(_credentials.Scope)) form["scope"] = _credentials.Scope;

        HttpResponseMessage response;
        try
        {
            response = await _http.PostAsync(_credentials.TokenUrl, new FormUrlEncodedContent(form), cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            throw new TokenRequestException($"Cannot reach the auth service ({_credentials.TokenUrl}): {ex.Message}");
        }

        using (response)
        {
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken)
                       ?? throw new TokenRequestException("The auth service returned an empty answer.");

            // {"error": "invalid_client", "error_description": "..."} – RFC 6749 §5.2
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var description = TryReadError(body) ?? body;
            throw new TokenRequestException($"The auth service refused the token: {description}", (int)response.StatusCode);
        }
    }

    private static string? TryReadError(string body)
    {
        try
        {
            var error = JsonSerializer.Deserialize<TokenError>(body);
            return error?.Error is null ? null : $"{error.Error} – {error.Description}";
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);

    private sealed record TokenError(
        [property: JsonPropertyName("error")] string? Error,
        [property: JsonPropertyName("error_description")] string? Description);
}
