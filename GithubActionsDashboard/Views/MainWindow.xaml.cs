using System.Windows;
using GithubActionsDashboard.ViewModels;

namespace GithubActionsDashboard.Views;

/// <summary>
/// The single application window. It only wires the view model to the view and
/// hooks the window lifecycle to the poll loop — no business logic lives here.
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e) => await _viewModel.InitializeAsync();

    private void OnClosed(object? sender, EventArgs e) => _viewModel.StopPolling();
}
