using System.Windows;
using GithubActionsDashboard.Configuration;
using GithubActionsDashboard.Views;
using Microsoft.Extensions.DependencyInjection;

namespace GithubActionsDashboard;

/// <summary>
/// Composition root. Builds the DI container, then resolves and shows the main
/// window. The WPF-free services and view models are registered by
/// <see cref="ServiceRegistration.AddDashboardServices"/>; only the window itself
/// is added here.
/// </summary>
public partial class App : Application
{
    private readonly ServiceProvider _services;

    public App()
    {
        var services = new ServiceCollection();
        services.AddDashboardServices();
        services.AddSingleton<MainWindow>();
        _services = services.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _services.GetRequiredService<MainWindow>().Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services.Dispose();
        base.OnExit(e);
    }
}
