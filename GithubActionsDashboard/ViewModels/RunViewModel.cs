using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GithubActionsDashboard.Dtos;
using GithubActionsDashboard.Models;

namespace GithubActionsDashboard.ViewModels;

/// <summary>
/// Display-ready wrapper around a <see cref="WorkflowRun"/> and the repo it
/// belongs to. All fields are pre-formatted strings so the view binds to this and
/// never to a raw DTO.
/// </summary>
public sealed partial class RunViewModel : ObservableObject
{
    public RunViewModel(WorkflowRun run, TrackedRepo repo)
    {
        RepoFullName = repo.FullName;
        WorkflowName = run.Name;
        DisplayTitle = run.DisplayTitle;
        Details = $"{run.HeadBranch} · {run.Event} · #{run.RunNumber}";
        TriggeredBy = run.Actor.Login;
        StartedAgo = FormatStartedAgo(run.RunStartedAt);
        Status = ParseStatus(run.Status);
        StatusLabel = FormatStatusLabel(Status);
        HtmlUrl = run.HtmlUrl;
    }

    public string RepoFullName { get; }
    public string WorkflowName { get; }
    public string DisplayTitle { get; }

    /// <summary>The "branch · event · #run" subtitle line.</summary>
    public string Details { get; }

    public string TriggeredBy { get; }

    /// <summary>Human-friendly relative start time, e.g. "3m ago".</summary>
    public string StartedAgo { get; }

    public WorkflowRunStatus Status { get; }
    public string StatusLabel { get; }
    public string HtmlUrl { get; }

    [RelayCommand]
    private void OpenInBrowser()
    {
        if (string.IsNullOrWhiteSpace(HtmlUrl))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(HtmlUrl) { UseShellExecute = true });
        }
        catch (Exception)
        {
            // Best-effort: failing to launch a browser must not crash the dashboard.
        }
    }

    private static WorkflowRunStatus ParseStatus(string status) => status switch
    {
        "queued" => WorkflowRunStatus.Queued,
        "in_progress" => WorkflowRunStatus.InProgress,
        "completed" => WorkflowRunStatus.Completed,
        _ => WorkflowRunStatus.Unknown,
    };

    private static string FormatStatusLabel(WorkflowRunStatus status) => status switch
    {
        WorkflowRunStatus.Queued => "Queued",
        WorkflowRunStatus.InProgress => "In progress",
        WorkflowRunStatus.Completed => "Completed",
        _ => "Unknown",
    };

    private static string FormatStartedAgo(DateTimeOffset? startedAt)
    {
        if (startedAt is null)
        {
            return "—";
        }

        var elapsed = DateTimeOffset.Now - startedAt.Value;
        if (elapsed < TimeSpan.Zero)
        {
            elapsed = TimeSpan.Zero;
        }

        if (elapsed.TotalSeconds < 60)
        {
            return "just now";
        }

        if (elapsed.TotalMinutes < 60)
        {
            return $"{(int)elapsed.TotalMinutes}m ago";
        }

        if (elapsed.TotalHours < 24)
        {
            return $"{(int)elapsed.TotalHours}h ago";
        }

        return $"{(int)elapsed.TotalDays}d ago";
    }
}
