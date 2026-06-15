namespace GithubActionsDashboard.Models;

/// <summary>
/// User configuration persisted to disk as JSON. The GitHub token is
/// deliberately not part of this model — it lives in Windows Credential Manager.
/// </summary>
public sealed record AppConfig(
    IReadOnlyList<TrackedRepo> Repos,
    int PollIntervalSeconds = 20)
{
    /// <summary>The interval the UI falls back to when none has been configured.</summary>
    public const int DefaultPollIntervalSeconds = 20;

    /// <summary>The smallest poll interval we allow, to stay friendly to the API.</summary>
    public const int MinimumPollIntervalSeconds = 5;

    /// <summary>An empty configuration used on first run.</summary>
    public static AppConfig Empty { get; } =
        new(Array.Empty<TrackedRepo>(), DefaultPollIntervalSeconds);
}
