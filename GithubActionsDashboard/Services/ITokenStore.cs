namespace GithubActionsDashboard.Services;

/// <summary>
/// Stores the GitHub Personal Access Token securely. The token never touches the
/// config file or source — implementations are expected to use the operating
/// system's secure credential store.
/// </summary>
public interface ITokenStore
{
    /// <summary>Returns the stored token, or <c>null</c> if one has not been set.</summary>
    string? Get();

    /// <summary>Saves (or overwrites) the token.</summary>
    void Save(string token);

    /// <summary>Removes the stored token, if any. Safe to call when nothing is stored.</summary>
    void Clear();
}
