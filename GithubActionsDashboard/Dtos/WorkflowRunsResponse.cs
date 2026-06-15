namespace GithubActionsDashboard.Dtos;

/// <summary>
/// Envelope returned by <c>GET /repos/{owner}/{repo}/actions/runs</c>.
/// </summary>
public sealed record WorkflowRunsResponse(
    int TotalCount,
    IReadOnlyList<WorkflowRun> WorkflowRuns);
