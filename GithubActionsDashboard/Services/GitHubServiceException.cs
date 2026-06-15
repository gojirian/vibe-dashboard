using System.Net;

namespace GithubActionsDashboard.Services;

/// <summary>
/// Raised by <see cref="IGitHubService"/> when a request fails — whether due to a
/// non-success status code, a network error, or an unparseable response. The view
/// model decides how to present it.
/// </summary>
public sealed class GitHubServiceException : Exception
{
    public GitHubServiceException(string message, HttpStatusCode? statusCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    /// <summary>The HTTP status code, when the failure came from a response (otherwise <c>null</c>).</summary>
    public HttpStatusCode? StatusCode { get; }
}
