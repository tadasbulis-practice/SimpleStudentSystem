using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SimpleStudentAuth.Configuration;

namespace SimpleStudentAuth.Services;

/// <summary>The key the tokens are signed with (private part) and published with (public part).</summary>
public interface ISigningKeyProvider
{
    /// <summary>Private key + algorithm – used only inside this service to sign tokens.</summary>
    SigningCredentials SigningCredentials { get; }

    /// <summary>Public key in JWK format – published at /.well-known/jwks.json for the APIs.</summary>
    object PublicJwk { get; }
}

/// <summary>
/// RSA 2048 key, algorithm RS256. On the first start a new key is generated and saved as PEM
/// (Docker: volume auth_keys), so restarting the service does not invalidate tokens already given out.
/// Asymmetric key on purpose: the APIs get only the PUBLIC key – they can check tokens but never create them.
/// </summary>
public sealed class RsaSigningKeyProvider : ISigningKeyProvider
{
    public RsaSigningKeyProvider(IOptions<AuthOptions> options, IHostEnvironment environment, ILogger<RsaSigningKeyProvider> logger)
    {
        var path = Path.IsPathRooted(options.Value.KeyFile)
            ? options.Value.KeyFile
            : Path.Combine(environment.ContentRootPath, options.Value.KeyFile);

        RSA rsa;
        if (File.Exists(path))
        {
            rsa = RSA.Create();
            rsa.ImportFromPem(File.ReadAllText(path));
            logger.LogInformation("Signing key loaded from {Path}", path);
        }
        else
        {
            rsa = RSA.Create(2048);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, rsa.ExportRSAPrivateKeyPem());
            logger.LogInformation("New signing key created: {Path}", path);
        }

        // Public part only – this is what leaves the service
        var publicParameters = rsa.ExportParameters(includePrivateParameters: false);
        var keyId = Base64UrlEncoder.Encode(
            SHA256.HashData(publicParameters.Modulus!).AsSpan(0, 8).ToArray());   // short stable id ("kid")

        SigningCredentials = new SigningCredentials(
            new RsaSecurityKey(rsa) { KeyId = keyId }, SecurityAlgorithms.RsaSha256);

        PublicJwk = new
        {
            kty = "RSA",
            use = "sig",
            alg = SecurityAlgorithms.RsaSha256,          // "RS256"
            kid = keyId,
            n = Base64UrlEncoder.Encode(publicParameters.Modulus),
            e = Base64UrlEncoder.Encode(publicParameters.Exponent),
        };
    }

    public SigningCredentials SigningCredentials { get; }

    public object PublicJwk { get; }
}
