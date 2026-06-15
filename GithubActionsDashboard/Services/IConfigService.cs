using GithubActionsDashboard.Models;

namespace GithubActionsDashboard.Services;

/// <summary>
/// Loads and saves the user's <see cref="AppConfig"/> (tracked repos + poll
/// interval). The token is intentionally not handled here — see
/// <see cref="ITokenStore"/>.
/// </summary>
public interface IConfigService
{
    /// <summary>Loads the config, returning a sensible default on first run.</summary>
    Task<AppConfig> LoadAsync();

    /// <summary>Persists the config to disk, creating the folder if needed.</summary>
    Task SaveAsync(AppConfig config);
}
