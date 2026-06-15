using Meziantou.Framework.Win32;

namespace GithubActionsDashboard.Services;

/// <summary>
/// Stores the GitHub token in Windows Credential Manager under a fixed target
/// name, persisted for the local machine so it survives application restarts.
/// </summary>
public sealed class TokenStore : ITokenStore
{
    private const string TargetName = "GithubActionsDashboard:GitHubToken";
    private const string UserName = "GithubActionsDashboard";

    public string? Get()
    {
        var credential = CredentialManager.ReadCredential(TargetName);
        return string.IsNullOrEmpty(credential?.Password) ? null : credential.Password;
    }

    public void Save(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("Token must not be empty.", nameof(token));
        }

        CredentialManager.WriteCredential(
            applicationName: TargetName,
            userName: UserName,
            secret: token,
            persistence: CredentialPersistence.LocalMachine);
    }

    public void Clear()
    {
        // DeleteCredential throws if the target does not exist, so only delete
        // when something is actually stored.
        if (CredentialManager.ReadCredential(TargetName) is not null)
        {
            CredentialManager.DeleteCredential(TargetName);
        }
    }
}
