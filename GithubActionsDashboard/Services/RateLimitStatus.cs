namespace GithubActionsDashboard.Services;

/// <summary>
/// A snapshot of the GitHub REST API rate limit, parsed from the
/// <c>X-RateLimit-*</c> response headers. Surfaced so the UI can warn the user
/// before requests start failing.
/// </summary>
public sealed record RateLimitStatus(int Remaining, int? Limit)
{
    /// <summary>At or below this many remaining requests we consider the budget "low".</summary>
    public const int LowThreshold = 100;

    /// <summary>Whether the remaining budget has dropped into warning territory.</summary>
    public bool IsLow => Remaining <= LowThreshold;
}
