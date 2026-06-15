namespace GithubActionsDashboard.Models;

/// <summary>
/// Strongly-typed view of a workflow run's status. Parsed once from GitHub's
/// string value so the rest of the app (status pill colour, labels) never has to
/// compare raw strings.
/// </summary>
public enum WorkflowRunStatus
{
    /// <summary>An unrecognised status (forward-compatibility safety net).</summary>
    Unknown = 0,

    /// <summary>Waiting for a runner.</summary>
    Queued,

    /// <summary>Actively running.</summary>
    InProgress,

    /// <summary>Finished (not normally shown on the dashboard).</summary>
    Completed,
}
