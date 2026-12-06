using System.Text.Json.Serialization;

namespace SimpleStudentAuth.Models;

/// <summary>Successful token response – RFC 6749 §5.1 (names are snake_case by the standard).</summary>
public sealed record TokenResponse(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("token_type")] string TokenType,
    [property: JsonPropertyName("expires_in")] int ExpiresIn,
    [property: JsonPropertyName("scope")] string Scope);

/// <summary>Error response – RFC 6749 §5.2, e.g. {"error": "invalid_client", "error_description": "..."}.</summary>
public sealed record TokenError(
    [property: JsonPropertyName("error")] string Error,
    [property: JsonPropertyName("error_description")] string Description);
