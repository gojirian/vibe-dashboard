namespace GithubActionsDashboard.Configuration;

/// <summary>
/// Centralised constants for talking to the GitHub REST API. Keeping these in
/// one place means the typed <c>HttpClient</c> and the service share a single
/// source of truth for the base address, headers and the statuses we treat as
/// "active".
/// </summary>
public static class GitHubConstants
{
    /// <summary>Base address for the GitHub REST API.</summary>
    public const string BaseUrl = "https://api.github.com/";

    /// <summary>Value for the <c>X-GitHub-Api-Version</c> header.</summary>
    public const string ApiVersion = "2022-11-28";

    /// <summary>Value for the <c>Accept</c> header.</summary>
    public const string AcceptHeader = "application/vnd.github+json";

    /// <summary>Value for the <c>User-Agent</c> header (required by GitHub).</summary>
    public const string UserAgent = "GithubActionsDashboard";

    /// <summary>Name of the response header carrying the remaining rate limit.</summary>
    public const string RateLimitRemainingHeader = "X-RateLimit-Remaining";

    /// <summary>
    /// Workflow run statuses we consider "active" and therefore worth showing on
    /// the dashboard. GitHub's <c>status</c> query parameter only accepts a single
    /// value per request, so the service queries each of these and merges the
    /// results. Extending the dashboard to cover more statuses later is just a
    /// matter of adding to this list.
    /// </summary>
    public static readonly IReadOnlyList<string> ActiveStatuses = new[]
    {
        "in_progress",
        "queued",
    };
}
