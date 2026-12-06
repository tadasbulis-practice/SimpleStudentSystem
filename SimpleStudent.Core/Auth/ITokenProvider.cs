namespace SimpleStudent.Core.Auth;

/// <summary>Gives out a valid access token. Who asks does not know how it is obtained (client credentials now, user login later).</summary>
public interface ITokenProvider
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);

    /// <summary>Forget the cached token (e.g. after the API answered 401), the next call gets a new one.</summary>
    void Invalidate();
}

/// <summary>The auth service refused to give a token (wrong client, wrong secret, scope not allowed ...).</summary>
public sealed class TokenRequestException(string message, int? statusCode = null) : Exception(message)
{
    public int? StatusCode { get; } = statusCode;
}
