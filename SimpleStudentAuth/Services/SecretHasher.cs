using System.Security.Cryptography;

namespace SimpleStudentAuth.Services;

/// <summary>Turns a client secret into a hash for the database, and checks a secret against a hash.</summary>
public interface ISecretHasher
{
    string Hash(string secret);

    bool Verify(string secret, string storedHash);
}

/// <summary>
/// PBKDF2 (SHA-256, 100 000 iterations, random 16-byte salt) – built into .NET, no extra package.
/// Stored format:  pbkdf2-sha256$100000$&lt;salt base64&gt;$&lt;hash base64&gt;
/// Why not plain SHA-256? A salt makes equal secrets hash differently, and many iterations make guessing slow.
/// </summary>
public sealed class Pbkdf2SecretHasher : ISecretHasher
{
    private const string Prefix = "pbkdf2-sha256";
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public string Hash(string secret)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(secret, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verify(string secret, string storedHash)
    {
        var parts = storedHash.Split('$');
        if (parts.Length != 4 || parts[0] != Prefix || !int.TryParse(parts[1], out var iterations)) return false;

        var salt = Convert.FromBase64String(parts[2]);
        var expected = Convert.FromBase64String(parts[3]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(secret, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

        // Constant-time comparison: the time does not reveal how many bytes matched
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
