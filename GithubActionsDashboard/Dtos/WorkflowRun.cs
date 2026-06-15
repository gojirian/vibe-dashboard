namespace GithubActionsDashboard.Dtos;

/// <summary>
/// A single GitHub Actions workflow run. Only the fields the dashboard displays
/// are mapped; any other JSON properties in the response are ignored.
/// </summary>
public sealed record WorkflowRun(
    long Id,
    string Name,
    string HeadBranch,
    string Status,            // "queued" | "in_progress" | "completed"
    string? Conclusion,       // null while running
    string Event,             // "push" | "pull_request" | "schedule" | ...
    int RunNumber,
    string DisplayTitle,
    string HtmlUrl,
    DateTimeOffset? RunStartedAt,
    Actor Actor);
