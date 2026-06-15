namespace GithubActionsDashboard.Dtos;

/// <summary>
/// The user that triggered a workflow run, as returned by the GitHub API.
/// </summary>
public sealed record Actor(string Login, string? AvatarUrl);
