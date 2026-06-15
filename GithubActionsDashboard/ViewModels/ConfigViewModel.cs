using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GithubActionsDashboard.Models;
using GithubActionsDashboard.Services;

namespace GithubActionsDashboard.ViewModels;

/// <summary>
/// Backs the configuration screen: the tracked-repo list, poll interval and token
/// management. Changes are persisted immediately via <see cref="IConfigService"/>
/// (repos + interval) and <see cref="ITokenStore"/> (token).
/// </summary>
public sealed partial class ConfigViewModel : ObservableObject
{
    private readonly IConfigService _configService;
    private readonly ITokenStore _tokenStore;

    // Suppresses persistence while we are populating state from disk in LoadAsync.
    private bool _suppressPersist;

    public ConfigViewModel(IConfigService configService, ITokenStore tokenStore)
    {
        _configService = configService;
        _tokenStore = tokenStore;
        IsTokenSet = _tokenStore.Get() is not null;
    }

    public ObservableCollection<TrackedRepo> Repos { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddRepoCommand))]
    private string _newRepoText = string.Empty;

    [ObservableProperty]
    private string? _validationMessage;

    [ObservableProperty]
    private int _pollIntervalSeconds = AppConfig.DefaultPollIntervalSeconds;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SetTokenCommand))]
    private string _tokenInput = string.Empty;

    [ObservableProperty]
    private bool _isTokenSet;

    /// <summary>Loads persisted settings into the view model without re-saving them.</summary>
    public async Task LoadAsync()
    {
        _suppressPersist = true;
        try
        {
            var config = await _configService.LoadAsync();

            Repos.Clear();
            foreach (var repo in config.Repos)
            {
                Repos.Add(repo);
            }

            PollIntervalSeconds = config.PollIntervalSeconds;
            IsTokenSet = _tokenStore.Get() is not null;
        }
        finally
        {
            _suppressPersist = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAddRepo))]
    private async Task AddRepoAsync()
    {
        if (!TryParseRepo(NewRepoText, out var repo))
        {
            ValidationMessage = "Enter a repository as owner/repo.";
            return;
        }

        if (IsAlreadyTracked(repo))
        {
            ValidationMessage = $"{repo.FullName} is already tracked.";
            return;
        }

        Repos.Add(repo);
        NewRepoText = string.Empty;
        ValidationMessage = null;
        await PersistAsync();
    }

    private bool CanAddRepo() => !string.IsNullOrWhiteSpace(NewRepoText);

    [RelayCommand]
    private async Task RemoveRepoAsync(TrackedRepo? repo)
    {
        if (repo is null)
        {
            return;
        }

        Repos.Remove(repo);
        await PersistAsync();
    }

    [RelayCommand(CanExecute = nameof(CanSetToken))]
    private void SetToken()
    {
        _tokenStore.Save(TokenInput.Trim());
        TokenInput = string.Empty;
        IsTokenSet = true;
        ValidationMessage = null;
    }

    private bool CanSetToken() => !string.IsNullOrWhiteSpace(TokenInput);

    [RelayCommand]
    private void ClearToken()
    {
        _tokenStore.Clear();
        IsTokenSet = false;
    }

    // Saving the config whenever the interval changes keeps disk in sync with the UI.
    partial void OnPollIntervalSecondsChanged(int value) => _ = PersistAsync();

    private bool IsAlreadyTracked(TrackedRepo candidate) =>
        Repos.Any(existing =>
            existing.Owner.Equals(candidate.Owner, StringComparison.OrdinalIgnoreCase) &&
            existing.Repo.Equals(candidate.Repo, StringComparison.OrdinalIgnoreCase));

    private async Task PersistAsync()
    {
        if (_suppressPersist)
        {
            return;
        }

        try
        {
            await _configService.SaveAsync(new AppConfig(Repos.ToList(), PollIntervalSeconds));
        }
        catch (Exception ex)
        {
            ValidationMessage = $"Couldn't save settings: {ex.Message}";
        }
    }

    private static bool TryParseRepo(string text, [NotNullWhen(true)] out TrackedRepo? repo)
    {
        repo = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var trimmed = text.Trim();
        if (!RepoFormat().IsMatch(trimmed))
        {
            return false;
        }

        var separator = trimmed.IndexOf('/');
        var owner = trimmed[..separator];
        var name = trimmed[(separator + 1)..];
        repo = new TrackedRepo(owner, name);
        return true;
    }

    [GeneratedRegex(@"^[A-Za-z0-9._-]+/[A-Za-z0-9._-]+$")]
    private static partial Regex RepoFormat();
}
