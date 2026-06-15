using GithubActionsDashboard.Services;
using GithubActionsDashboard.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace GithubActionsDashboard.Configuration;

/// <summary>
/// Registers everything the app needs that isn't part of the WPF shell. Kept
/// separate from <c>App.xaml.cs</c> so the service graph and the GitHub
/// <see cref="HttpClient"/> configuration contain no WPF types.
/// </summary>
public static class ServiceRegistration
{
    public static IServiceCollection AddDashboardServices(this IServiceCollection services)
    {
        services.AddSingleton<IConfigService, ConfigService>();
        services.AddSingleton<ITokenStore, TokenStore>();

        // Auth is applied per-request by the handler, so the token is never baked
        // into the client at startup.
        services.AddTransient<GitHubAuthHandler>();
        services.AddHttpClient<IGitHubService, GitHubService>(ConfigureGitHubClient)
                .AddHttpMessageHandler<GitHubAuthHandler>();

        services.AddSingleton<ConfigViewModel>();
        services.AddSingleton<MainViewModel>();

        return services;
    }

    /// <summary>
    /// Sets the base address and the standing headers GitHub requires. Public so it
    /// can be exercised in isolation by tests.
    /// </summary>
    public static void ConfigureGitHubClient(HttpClient client)
    {
        client.BaseAddress = new Uri(GitHubConstants.BaseUrl);
        client.DefaultRequestHeaders.Accept.ParseAdd(GitHubConstants.AcceptHeader);
        client.DefaultRequestHeaders.UserAgent.ParseAdd(GitHubConstants.UserAgent);
        client.DefaultRequestHeaders.Add("X-GitHub-Api-Version", GitHubConstants.ApiVersion);
    }
}
