namespace SimpleStudentAuth.Configuration;

/// <summary>
/// The "Auth" section of appsettings.json (or environment variables Auth__Issuer, Auth__TokenLifetimeMinutes ...).
/// Bound once at start-up with the options pattern: builder.Services.Configure&lt;AuthOptions&gt;(...).
/// </summary>
public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    /// <summary>
    /// "iss" claim of every token, and the "issuer" in /.well-known/openid-configuration.
    /// The APIs accept only tokens from this issuer. It is a NAME – it does not have to be reachable
    /// from everywhere (inside Docker the API downloads the keys from http://simplestudentauth:8080).
    /// </summary>
    public string Issuer { get; set; } = "http://localhost:6050";

    /// <summary>"aud" claim: which API the token is for.</summary>
    public string Audience { get; set; } = "simplestudent-api";

    public int TokenLifetimeMinutes { get; set; } = 60;

    /// <summary>PEM file with the RSA private key; created on the first start if it does not exist.</summary>
    public string KeyFile { get; set; } = "keys/signing-key.pem";

    /// <summary>Scope name → description (shown in the discovery document and Swagger).</summary>
    public Dictionary<string, string> Scopes { get; set; } = [];

    /// <summary>Clients written into AuthDb at start-up (development seed).</summary>
    public List<ClientSeed> Clients { get; set; } = [];
}

/// <summary>One client from appsettings.json – the secret is stored only as a hash in the database.</summary>
public sealed class ClientSeed
{
    public string ClientId { get; set; } = "";
    public string Secret { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public List<string> Scopes { get; set; } = [];
}
