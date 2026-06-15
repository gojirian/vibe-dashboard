using System.Net;
using System.Text.Json;
using GithubActionsDashboard.Configuration;
using GithubActionsDashboard.Dtos;
using GithubActionsDashboard.Models;

namespace GithubActionsDashboard.Services;

/// <summary>
/// Talks to the GitHub Actions REST API over a typed <see cref="HttpClient"/>
/// whose base address and standing headers are configured once in the DI
/// container. Auth is applied by <see cref="GitHubAuthHandler"/>, so this class
/// never sees the token.
/// </summary>
public sealed class GitHubService : IGitHubService
{
    private readonly HttpClient _httpClient;

    public GitHubService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public RateLimitStatus? LastRateLimitStatus { get; private set; }

    public async Task<IReadOnlyList<WorkflowRun>> GetActiveRunsAsync(
        TrackedRepo repo, CancellationToken ct = default)
    {
        // GitHub's `status` filter only accepts one value per request, so query
        // each active status and merge, de-duping by run id (a run can change
        // status between the two calls and appear in both responses).
        var runsById = new Dictionary<long, WorkflowRun>();

        foreach (var status in GitHubConstants.ActiveStatuses)
        {
            var runs = await GetRunsForStatusAsync(repo, status, ct).ConfigureAwait(false);
            foreach (var run in runs)
            {
                runsById[run.Id] = run;
            }
        }

        return runsById.Values
            .OrderByDescending(run => run.RunStartedAt ?? DateTimeOffset.MinValue)
            .ToList();
    }

    private async Task<IReadOnlyList<WorkflowRun>> GetRunsForStatusAsync(
        TrackedRepo repo, string status, CancellationToken ct)
    {
        var requestUri = $"repos/{repo.Owner}/{repo.Repo}/actions/runs?status={status}&per_page=50";

        try
        {
            using var response = await _httpClient.GetAsync(requestUri, ct).ConfigureAwait(false);

            UpdateRateLimit(response);

            if (!response.IsSuccessStatusCode)
            {
                throw new GitHubServiceException(
                    $"GitHub returned {(int)response.StatusCode} {response.ReasonPhrase} for {repo.FullName}.",
                    response.StatusCode);
            }

            await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            var payload = await JsonSerializer
                .DeserializeAsync<WorkflowRunsResponse>(stream, GitHubJson.Options, ct)
                .ConfigureAwait(false);

            return payload?.WorkflowRuns ?? Array.Empty<WorkflowRun>();
        }
        catch (HttpRequestException ex)
        {
            throw new GitHubServiceException(
                $"Could not reach GitHub for {repo.FullName}: {ex.Message}", innerException: ex);
        }
        catch (JsonException ex)
        {
            throw new GitHubServiceException(
                $"Could not parse GitHub's response for {repo.FullName}.", innerException: ex);
        }
    }

    private void UpdateRateLimit(HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues(GitHubConstants.RateLimitRemainingHeader, out var remainingValues)
            || !int.TryParse(remainingValues.FirstOrDefault(), out var remaining))
        {
            return;
        }

        int? limit = null;
        if (response.Headers.TryGetValues("X-RateLimit-Limit", out var limitValues)
            && int.TryParse(limitValues.FirstOrDefault(), out var parsedLimit))
        {
            limit = parsedLimit;
        }

        LastRateLimitStatus = new RateLimitStatus(remaining, limit);
    }
}
