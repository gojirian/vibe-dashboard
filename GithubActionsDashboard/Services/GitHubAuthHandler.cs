using System.Net.Http.Headers;

namespace GithubActionsDashboard.Services;

/// <summary>
/// Adds the <c>Authorization: Bearer {token}</c> header to every GitHub request,
/// reading the token fresh from <see cref="ITokenStore"/> each time. Because the
/// token is not baked in at startup, updating or clearing it takes effect on the
/// very next request without restarting the app.
/// </summary>
public sealed class GitHubAuthHandler : DelegatingHandler
{
    private readonly ITokenStore _tokenStore;

    public GitHubAuthHandler(ITokenStore tokenStore)
    {
        _tokenStore = tokenStore;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _tokenStore.Get();
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
