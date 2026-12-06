using System.Text.Json;
using SimpleStudent.Core.Auth;

namespace SimpleStudent.Core.ApiClient;

/// <summary>
/// Turns exceptions from the generated client into one readable message for any UI
/// (WPF message box, WinForms status bar, MAUI alert).
/// </summary>
public static class ApiErrors
{
    public static string ToMessage(Exception ex) => ex switch
    {
        // 400 – the API returned validation errors (HttpValidationProblemDetails, documented in Swagger)
        ApiException<HttpValidationProblemDetails> v when v.Result?.Errors is { Count: > 0 } errors =>
            "Validation failed: " + string.Join("; ", errors.SelectMany(e => e.Value)),

        ApiException api when api.StatusCode == 404 => "Student not found (404).",

        // 401 – no token or an invalid one; 403 from the .NET API – the token lacks the scope (e.g. only students.read)
        ApiException api when api.StatusCode == 401 => "The API requires an access token (401). Is SimpleStudentAuth running?",
        TokenRequestException token => token.Message,

        // Other HTTP errors, e.g. 403 from the read-only Production API:
        // the body is "problem details" JSON – show its title and detail when present.
        ApiException api => ProblemText(api.Response) is { } text
            ? $"{text} (HTTP {api.StatusCode})"
            : $"The API returned HTTP {api.StatusCode}.",

        // API not running, wrong address, no network ...
        HttpRequestException http => $"Cannot reach the API: {http.Message}",
        TaskCanceledException => "The API did not answer in time.",
        _ => ex.Message
    };

    /// <summary>{"title": "...", "detail": "..."} → "title detail"; null when the body is not such JSON.</summary>
    private static string? ProblemText(string? body)
    {
        if (string.IsNullOrWhiteSpace(body)) return null;
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return null;
            var title = doc.RootElement.TryGetProperty("title", out var t) ? t.GetString() : null;
            var detail = doc.RootElement.TryGetProperty("detail", out var d) ? d.GetString() : null;
            var text = string.Join(" ", new[] { title, detail }.Where(s => !string.IsNullOrWhiteSpace(s)));
            return text.Length > 0 ? text : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
