using System.Text.Json;
using GithubActionsDashboard.Models;

namespace GithubActionsDashboard.Services;

/// <summary>
/// Persists <see cref="AppConfig"/> as indented JSON under
/// <c>%APPDATA%\GithubActionsDashboard\config.json</c>. This is our own file, so
/// camelCase naming is used here (unlike the snake_case GitHub DTOs).
/// </summary>
public sealed class ConfigService : IConfigService
{
    private const string AppFolderName = "GithubActionsDashboard";
    private const string ConfigFileName = "config.json";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly string _configDirectory;
    private readonly string _configFilePath;

    public ConfigService()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        _configDirectory = Path.Combine(appData, AppFolderName);
        _configFilePath = Path.Combine(_configDirectory, ConfigFileName);
    }

    public async Task<AppConfig> LoadAsync()
    {
        if (!File.Exists(_configFilePath))
        {
            return AppConfig.Empty;
        }

        await using var stream = File.OpenRead(_configFilePath);
        var config = await JsonSerializer.DeserializeAsync<AppConfig>(stream, SerializerOptions);
        return config ?? AppConfig.Empty;
    }

    public async Task SaveAsync(AppConfig config)
    {
        Directory.CreateDirectory(_configDirectory);

        await using var stream = File.Create(_configFilePath);
        await JsonSerializer.SerializeAsync(stream, config, SerializerOptions);
    }
}
