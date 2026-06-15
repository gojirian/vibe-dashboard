using GithubActionsDashboard.Dtos;
using GithubActionsDashboard.Models;

namespace GithubActionsDashboard.Services;

/// <summary>
/// Reads active GitHub Actions workflow runs. Implementations know nothing about
/// WPF; they only talk to the GitHub REST API.
/// </summary>
public interface IGitHubService
{
    /// <summary>
    /// Returns the active runs (<c>in_progress</c> + <c>queued</c>) for a single
    /// repo, merged and de-duped by id and ordered newest-first.
    /// </summary>
    /// <exception cref="GitHubServiceException">The request failed.</exception>
    Task<IReadOnlyList<WorkflowRun>> GetActiveRunsAsync(TrackedRepo repo, CancellationToken ct = default);

    /// <summary>
    /// The rate limit observed on the most recent response, or <c>null</c> until a
    /// request has completed. Exposed so the UI can surface a low-budget warning
    /// without the view model ever touching <c>HttpClient</c>.
    /// </summary>
    RateLimitStatus? LastRateLimitStatus { get; }
}
