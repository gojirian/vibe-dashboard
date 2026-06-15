using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using GithubActionsDashboard.Models;

namespace GithubActionsDashboard.Converters;

/// <summary>
/// Maps a <see cref="WorkflowRunStatus"/> to the brush used for its status pill:
/// amber for in-progress, blue-grey for queued, grey for anything else.
/// </summary>
public sealed class StatusToBrushConverter : IValueConverter
{
    private static readonly Brush InProgressBrush = Frozen(0xF0, 0xA0, 0x20);
    private static readonly Brush QueuedBrush = Frozen(0x5B, 0x8D, 0xEF);
    private static readonly Brush DefaultBrush = Frozen(0x9E, 0x9E, 0x9E);

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is WorkflowRunStatus status
            ? status switch
            {
                WorkflowRunStatus.InProgress => InProgressBrush,
                WorkflowRunStatus.Queued => QueuedBrush,
                _ => DefaultBrush,
            }
            : DefaultBrush;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static Brush Frozen(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }
}
