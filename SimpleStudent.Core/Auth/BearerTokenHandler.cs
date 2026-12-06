using System.Net;
using System.Net.Http.Headers;

namespace SimpleStudent.Core.Auth;

/// <summary>
/// A link in the HttpClient pipeline (DelegatingHandler = Decorator / Chain of Responsibility):
/// adds "Authorization: Bearer &lt;token&gt;" to every request. The generated StudentApiClient does not know about it.
///
///   StudentApiClient → BearerTokenHandler → HttpClientHandler → network → API
///
/// If no token can be obtained (auth service not running), the request is sent without one: an API with
/// Auth:Required=false still answers. If the API then answers 401, the auth service's error is shown instead.
/// </summary>
public sealed class BearerTokenHandler(ITokenProvider tokens) : DelegatingHandler(new HttpClientHandler())
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        TokenRequestException? tokenError = null;
        try
        {
            var token = await tokens.GetAccessTokenAsync(cancellationToken);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        catch (TokenRequestException ex)
        {
            tokenError = ex;
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            if (tokenError is not null)
            {
                response.Dispose();
                throw tokenError;                          // the real reason: no token
            }

            tokens.Invalidate();                           // token expired or key changed – a fresh one next time
        }

        return response;
    }
}
