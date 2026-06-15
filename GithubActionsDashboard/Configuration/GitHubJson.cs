using System.Text.Json;

namespace GithubActionsDashboard.Configuration;

/// <summary>
/// Shared <see cref="JsonSerializerOptions"/> for deserialising GitHub API
/// responses. GitHub uses <c>snake_case</c> property names, so configuring the
/// naming policy once here means the DTOs never need <c>[JsonPropertyName]</c>
/// attributes.
/// </summary>
public static class GitHubJson
{
    /// <summary>
    /// Options tuned for GitHub's JSON. Created once and reused for every
    /// deserialisation; <see cref="JsonSerializerOptions"/> is thread-safe once
    /// it has been used.
    /// </summary>
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };
}
