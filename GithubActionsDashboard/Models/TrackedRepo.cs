using System.Text.Json.Serialization;

namespace GithubActionsDashboard.Models;

/// <summary>
/// A repository the user wants to watch, identified by its owner and name.
/// </summary>
public sealed record TrackedRepo(string Owner, string Repo)
{
    /// <summary>The canonical <c>owner/repo</c> form, e.g. <c>octocat/Hello-World</c>.</summary>
    [JsonIgnore]
    public string FullName => $"{Owner}/{Repo}";
}
