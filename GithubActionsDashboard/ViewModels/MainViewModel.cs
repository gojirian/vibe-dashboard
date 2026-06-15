using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GithubActionsDashboard.Models;
using GithubActionsDashboard.Services;

namespace GithubActionsDashboard.ViewModels;

/// <summary>
/// Drives the dashboard: it owns the flat list of active runs (grouped by repo in
/// the view), runs the auto-refresh poll loop, and tracks loading / empty / error
/// state. It depends on the <see cref="ConfigViewModel"/> for the current repo list
/// and poll interval, and never touches <c>HttpClient</c> directly.
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly IGitHubService _gitHubService;
    private readonly ITokenStore _tokenStore;

    private CancellationTokenSource? _pollCancellation;
    private Task? _pollLoopTask;
    private bool _promptedForToken;

    public MainViewModel(IGitHubService gitHubService, ITokenStore tokenStore, ConfigViewModel config)
    {
        _gitHubService = gitHubService;
        _tokenStore = tokenStore;
        Config = config;
    }

    public ObservableCollection<RunViewModel> Runs { get; } = new();

    public ConfigViewModel Config { get; }

    public bool HasRuns => Runs.Count > 0;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RefreshCommand))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LastUpdatedText))]
    private DateTimeOffset? _lastUpdated;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _infoMessage;

    [ObservableProperty]
    private string? _rateLimitWarning;

    [ObservableProperty]
    private bool _isConfigVisible;

    public string LastUpdatedText =>
        LastUpdated is null
            ? "Not yet refreshed"
            : $"Last updated {LastUpdated.Value.LocalDateTime:HH:mm:ss}";

    /// <summary>Loads config then starts the poll loop. Call once, after the UI is ready.</summary>
    public async Task InitializeAsync()
    {
        await Config.LoadAsync();
        StartPolling();
    }

    public void StartPolling()
    {
        if (_pollLoopTask is not null)
        {
            return;
        }

        _pollCancellation = new CancellationTokenSource();
        _pollLoopTask = RunPollLoopAsync(_pollCancellation.Token);
    }

    public void StopPolling() => _pollCancellation?.Cancel();

    [RelayCommand]
    private void ToggleConfig() => IsConfigVisible = !IsConfigVisible;

    [RelayCommand(CanExecute = nameof(CanRefresh))]
    private Task RefreshAsync() => RefreshCoreAsync(_pollCancellation?.Token ?? CancellationToken.None);

    private bool CanRefresh() => !IsLoading;

    private async Task RunPollLoopAsync(CancellationToken ct)
    {
        try
        {
            await RefreshCoreAsync(ct);

            using var timer = new PeriodicTimer(GetPollInterval());
            while (await timer.WaitForNextTickAsync(ct))
            {
                // Pick up interval changes made on the config screen.
                timer.Period = GetPollInterval();
                await RefreshCoreAsync(ct);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when the window closes.
        }
    }

    private async Task RefreshCoreAsync(CancellationToken ct)
    {
        if (IsLoading)
        {
            return;
        }

        if (_tokenStore.Get() is null)
        {
            ReplaceRuns(Array.Empty<RunViewModel>());
            ErrorMessage = null;
            RateLimitWarning = null;
            InfoMessage = "Add a GitHub token in Settings to start monitoring.";
            PromptForTokenOnce();
            return;
        }

        var repos = Config.Repos.ToList();
        if (repos.Count == 0)
        {
            ReplaceRuns(Array.Empty<RunViewModel>());
            ErrorMessage = null;
            InfoMessage = "No repositories tracked yet. Add one in Settings.";
            return;
        }

        IsLoading = true;
        try
        {
            var results = await Task.WhenAll(repos.Select(repo => FetchRepoAsync(repo, ct)));
            ct.ThrowIfCancellationRequested();

            var runs = results.SelectMany(result => result.Runs).ToList();
            ReplaceRuns(runs);

            var failures = results
                .Where(result => result.Error is not null)
                .Select(result => $"{result.Repo.FullName}: {result.Error}")
                .ToList();

            ErrorMessage = failures.Count > 0 ? string.Join(Environment.NewLine, failures) : null;
            InfoMessage = runs.Count == 0 && failures.Count == 0 ? "Nothing running right now 🎉" : null;

            LastUpdated = DateTimeOffset.Now;
            UpdateRateLimitWarning();
        }
        catch (OperationCanceledException)
        {
            // Expected when the window closes mid-refresh.
        }
        catch (Exception ex)
        {
            // Keep the poll loop alive even if something unforeseen goes wrong.
            ErrorMessage = $"Unexpected error while refreshing: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task<RepoFetchResult> FetchRepoAsync(TrackedRepo repo, CancellationToken ct)
    {
        try
        {
            var runs = await _gitHubService.GetActiveRunsAsync(repo, ct).ConfigureAwait(false);
            var viewModels = runs.Select(run => new RunViewModel(run, repo)).ToList();
            return new RepoFetchResult(repo, viewModels, null);
        }
        catch (GitHubServiceException ex)
        {
            return new RepoFetchResult(repo, Array.Empty<RunViewModel>(), ex.Message);
        }
    }

    private void ReplaceRuns(IReadOnlyList<RunViewModel> runs)
    {
        Runs.Clear();
        foreach (var run in runs)
        {
            Runs.Add(run);
        }

        OnPropertyChanged(nameof(HasRuns));
    }

    private void UpdateRateLimitWarning()
    {
        var rateLimit = _gitHubService.LastRateLimitStatus;
        RateLimitWarning = rateLimit is { IsLow: true }
            ? $"Low GitHub API rate limit — {rateLimit.Remaining} request(s) remaining."
            : null;
    }

    private void PromptForTokenOnce()
    {
        if (_promptedForToken)
        {
            return;
        }

        _promptedForToken = true;
        IsConfigVisible = true;
    }

    private TimeSpan GetPollInterval()
    {
        var seconds = Math.Max(AppConfig.MinimumPollIntervalSeconds, Config.PollIntervalSeconds);
        return TimeSpan.FromSeconds(seconds);
    }

    private sealed record RepoFetchResult(TrackedRepo Repo, IReadOnlyList<RunViewModel> Runs, string? Error);
}
