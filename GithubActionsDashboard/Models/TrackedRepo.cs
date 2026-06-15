namespace GithubActionsDashboard.Models;

/// <summary>
/// A repository the user wants to watch, identified by its owner and name.
/// </summary>
public sealed record TrackedRepo(string Owner, string Repo)
{
    /// <summary>The canonical <c>owner/repo</c> form, e.g. <c>octocat/Hello-World</c>.</summary>
    public string FullName => $"{Owner}/{Repo}";
}
