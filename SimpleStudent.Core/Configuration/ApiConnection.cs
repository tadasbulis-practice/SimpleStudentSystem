using SimpleStudent.Core.ApiClient;
using SimpleStudent.Core.Auth;

namespace SimpleStudent.Core.Configuration;

/// <summary>
/// Knows which API the app talks to right now and gives out a ready client for it.
/// One object for the whole app (WPF/WinForms: created in Program/App, MAUI: registered as a singleton).
/// </summary>
public sealed class ApiConnection
{
    /// <summary>Supabase Edge Function API – Test project (deployed by GitHub Actions from release/vX.Y.Z).</summary>
    public const string TestBaseUrl = "https://xkkzlqedgvztdlvgerbu.supabase.co/functions/v1/simplestudent-api";

    /// <summary>Supabase Edge Function API – Production project (deployed from tag vX.Y.Z), read-only.</summary>
    public const string ProductionBaseUrl = "https://ptkcvmldafnczhrixvcf.supabase.co/functions/v1/simplestudent-api";

    /// <summary>The .NET API in Docker (docker-compose.yml: "6001:8080").</summary>
    public const string DefaultDevBaseUrl = "http://localhost:6001";

    private readonly ITokenProvider? _devTokens;
    private IStudentApiClient? _client;

    /// <param name="devBaseUrl">
    /// Address of the .NET API on this device. Android emulator: http://10.0.2.2:6001
    /// (10.0.2.2 = the computer that runs the emulator), everywhere else http://localhost:6001.
    /// </param>
    /// <param name="devCredentials">
    /// Client id + secret for SimpleStudentAuth (docs/Auth-service_LT.md). When given, every call to the
    /// Dev API carries an access token. Test / Production (Supabase) do not use the auth service yet.
    /// </param>
    public ApiConnection(string devBaseUrl = DefaultDevBaseUrl, ClientCredentials? devCredentials = null)
    {
        DevBaseUrl = devBaseUrl;
        CustomBaseUrl = devBaseUrl;
        if (devCredentials is not null) _devTokens = new ClientCredentialsTokenProvider(devCredentials);
    }

    public string DevBaseUrl { get; }

    /// <summary>Address typed for <see cref="ApiEnvironment.Custom"/> (kept while another environment is selected).</summary>
    public string CustomBaseUrl { get; private set; }

    public ApiEnvironment Environment { get; private set; } = ApiEnvironment.Dev;

    /// <summary>The address in use now.</summary>
    public string BaseUrl => Environment switch
    {
        ApiEnvironment.Dev => DevBaseUrl,
        ApiEnvironment.Test => TestBaseUrl,
        ApiEnvironment.Production => ProductionBaseUrl,
        _ => CustomBaseUrl,
    };

    /// <summary>Production refuses POST / PUT / DELETE (403) – the UI can disable those buttons.</summary>
    public bool IsReadOnly => Environment == ApiEnvironment.Production;

    /// <summary>True when the calls carry an access token (Dev environment + client credentials given).</summary>
    public bool UsesAccessToken => Environment == ApiEnvironment.Dev && _devTokens is not null;

    /// <summary>Raised after the environment or address changed – the UI reloads its data.</summary>
    public event EventHandler? Changed;

    /// <summary>The generated client for the current address (a new one after every change).</summary>
    public IStudentApiClient Client => _client ??= new StudentApiClient(new HttpClient(
        UsesAccessToken ? new BearerTokenHandler(_devTokens!) : new HttpClientHandler())
    {
        BaseAddress = ToBaseUri(BaseUrl),
        Timeout = TimeSpan.FromSeconds(15),
    });

    /// <summary>Switches to another environment. For Custom pass the address.</summary>
    /// <exception cref="ArgumentException">The custom address is not a full http(s) address.</exception>
    public void Select(ApiEnvironment environment, string? customBaseUrl = null)
    {
        if (environment == ApiEnvironment.Custom)
        {
            var error = ValidateAddress(customBaseUrl);
            if (error is not null) throw new ArgumentException(error, nameof(customBaseUrl));
            CustomBaseUrl = customBaseUrl!.Trim();
        }

        Environment = environment;
        _client = null;                      // next access creates a client with the new address
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Null when the address is usable, otherwise a message for the user.</summary>
    public static string? ValidateAddress(string? address)
    {
        if (string.IsNullOrWhiteSpace(address)) return "Enter the API address.";
        return Uri.TryCreate(address.Trim(), UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? null
            : "Use a full address, e.g. http://192.168.1.20:6001";
    }

    /// <summary>
    /// The generated client uses relative paths ("api/students"). With an address that has a path
    /// (Supabase: .../functions/v1/simplestudent-api) the trailing "/" is required, otherwise .NET replaces
    /// the last segment: .../simplestudent-api + api/students → .../functions/v1/api/students (404).
    /// </summary>
    public static Uri ToBaseUri(string url) => new(url.EndsWith('/') ? url : url + "/");
}
