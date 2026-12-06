using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SimpleStudentAuth.Configuration;
using SimpleStudentAuth.Models;

namespace SimpleStudentAuth.Services;

/// <summary>Creates access tokens. Stage 3 (users, Google login) will add a method for user tokens.</summary>
public interface ITokenService
{
    /// <summary>Signed JWT for a client; the scopes were already checked by the caller.</summary>
    TokenResponse CreateClientToken(Client client, IReadOnlyList<string> scopes);
}

/// <summary>
/// JWT (JSON Web Token) = header.payload.signature, each part base64url.
/// Payload ("claims") of our tokens:
///   iss  who issued it (AuthOptions.Issuer)        aud   for which API (simplestudent-api)
///   sub  who it is about (here: the client)        client_id
///   scope  what it may do ("students.read students.write")
///   iat / nbf / exp  issued at, not before, expires     jti  unique id of this token
/// Paste a token into https://jwt.io to see it – the payload is readable, only the signature protects it.
/// </summary>
public sealed class JwtTokenService(IOptions<AuthOptions> options, ISigningKeyProvider keys, TimeProvider clock) : ITokenService
{
    private readonly JsonWebTokenHandler _handler = new();

    public TokenResponse CreateClientToken(Client client, IReadOnlyList<string> scopes)
    {
        var settings = options.Value;
        var now = clock.GetUtcNow().UtcDateTime;
        var lifetime = TimeSpan.FromMinutes(settings.TokenLifetimeMinutes);
        var scope = string.Join(' ', scopes);

        var token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now + lifetime,
            SigningCredentials = keys.SigningCredentials,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = client.ClientId,
                ["client_id"] = client.ClientId,
                ["scope"] = scope,
                [JwtRegisteredClaimNames.Jti] = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)),
            },
        });

        return new TokenResponse(token, "Bearer", (int)lifetime.TotalSeconds, scope);
    }
}
