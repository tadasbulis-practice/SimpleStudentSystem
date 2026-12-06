namespace SimpleStudent.Core.Auth;

/// <summary>
/// Who this app is for the auth service (OAuth 2.0 "client credentials").
/// IMPORTANT: a secret inside a desktop or mobile app is NOT really secret – anyone can read it from the
/// installed files. Stage 1 only shows the mechanism; real protection for such apps comes with user login (stage 3).
/// </summary>
/// <param name="TokenUrl">e.g. http://localhost:6050/connect/token (Android emulator: http://10.0.2.2:6050/connect/token)</param>
/// <param name="ClientId">Registered in SimpleStudentAuth/appsettings.json, e.g. "simplestudent-wpf".</param>
/// <param name="ClientSecret">The development secret of that client.</param>
/// <param name="Scope">Optional, e.g. "students.read"; null = every scope the client is allowed.</param>
public sealed record ClientCredentials(string TokenUrl, string ClientId, string ClientSecret, string? Scope = null)
{
    /// <summary>The auth service in Docker (docker-compose.yml: "6050:8080").</summary>
    public const string DefaultDevTokenUrl = "http://localhost:6050/connect/token";
}
