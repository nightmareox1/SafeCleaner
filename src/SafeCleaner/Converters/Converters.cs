using System.Globalization;
using System.Windows.Data;

namespace SafeCleaner.Converters;

public class FileSizeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is long bytes)
            return Helpers.FileSizeFormatter.Format(bytes);
        return "0 B";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            // Support inversion via parameter
            if (parameter is string param && param == "Invert")
                boolValue = !boolValue;
            return boolValue ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        }
        return System.Windows.Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class PercentageConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double percentage)
            return $"{percentage:0}%";
        return "0%";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class StatusToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Models.CleanupStatus status)
        {
            return status switch
            {
                Models.CleanupStatus.Success => new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(16, 185, 129)),  // Green
                Models.CleanupStatus.Partial => new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(239, 68, 68)),   // Red
                Models.CleanupStatus.Failed => new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(239, 68, 68)),   // Red
                Models.CleanupStatus.Cancelled => new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(245, 158, 11)),  // Amber
                _ => new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(156, 163, 175)), // Gray
            };
        }
        return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(156, 163, 175));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public class ScanStatusToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Models.ScanStatus status)
        {
            return status switch
            {
                Models.ScanStatus.Pending => "Pending scan...",
                Models.ScanStatus.Scanning => "Scanning",
                Models.ScanStatus.Complete => "Analysis complete",
                Models.ScanStatus.Error => "Error",
                Models.ScanStatus.Skipped => "Skipped",
                _ => string.Empty
            };
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
