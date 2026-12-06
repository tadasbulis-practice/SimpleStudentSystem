namespace SimpleStudentAuth.Models;

/// <summary>
/// A registered client application (table "Clients" in AuthDb).
/// The secret itself is never stored – only <see cref="SecretHash"/> (PBKDF2, see Pbkdf2SecretHasher).
/// </summary>
public class Client
{
    public int Id { get; set; }

    /// <summary>Public name of the app, sent in every token request, e.g. "simplestudent-wpf".</summary>
    public string ClientId { get; set; } = "";

    public string SecretHash { get; set; } = "";

    public string DisplayName { get; set; } = "";

    /// <summary>Space separated, as in OAuth: "students.read students.write".</summary>
    public string AllowedScopes { get; set; } = "";

    public bool Enabled { get; set; } = true;

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

    public IReadOnlyList<string> ScopeList =>
        AllowedScopes.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
