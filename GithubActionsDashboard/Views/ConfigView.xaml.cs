using System.Windows.Controls;

namespace GithubActionsDashboard.Views;

/// <summary>
/// The settings panel. Pure view: it binds to a <c>ConfigViewModel</c> supplied
/// as its data context and contains no logic beyond <c>InitializeComponent</c>.
/// </summary>
public partial class ConfigView : UserControl
{
    public ConfigView()
    {
        InitializeComponent();
    }
}
