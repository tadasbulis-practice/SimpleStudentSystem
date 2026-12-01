namespace SimpleStudent.Core.Configuration;

/// <summary>Where the API runs.</summary>
public enum ApiEnvironment
{
    /// <summary>The .NET API in Docker on your computer (docker compose up → http://localhost:6001).</summary>
    Dev,

    /// <summary>Supabase Edge Function, project "SimpleStudent System Test" – same contract, writing allowed.</summary>
    Test,

    /// <summary>Supabase Edge Function, project "SimpleStudentSystem" – read-only (POST / PUT / DELETE → 403).</summary>
    Production,

    /// <summary>Any address, e.g. the .NET API on another computer: http://192.168.1.20:6001</summary>
    Custom,
}

/// <summary>One item of the environment selector (combo box / picker) in the apps.</summary>
/// <param name="Environment">Which environment.</param>
/// <param name="Label">Text shown in the UI.</param>
/// <param name="Address">Base address, or a hint for <see cref="ApiEnvironment.Custom"/>.</param>
public sealed record EnvironmentOption(ApiEnvironment Environment, string Label, string Address)
{
    /// <summary>Combo boxes and pickers show this text.</summary>
    public override string ToString() => Label;

    /// <summary>All environments, with the Dev address of this device.</summary>
    public static IReadOnlyList<EnvironmentOption> All(string devBaseUrl) =>
    [
        new(ApiEnvironment.Dev, "Dev – .NET API in Docker", devBaseUrl),
        new(ApiEnvironment.Test, "Test – Supabase", ApiConnection.TestBaseUrl),
        new(ApiEnvironment.Production, "Production – Supabase (read-only)", ApiConnection.ProductionBaseUrl),
        new(ApiEnvironment.Custom, "Custom address", "http://<computer IP>:6001"),
    ];
}
