namespace SafeCleaner.Helpers;

public static class FileSizeFormatter
{
    private static readonly string[] SizeUnits = ["B", "KB", "MB", "GB", "TB"];

    public static string Format(long bytes)
    {
        if (bytes < 0) return "0 B";
        if (bytes == 0) return "0 B";

        var order = 0;
        double size = bytes;

        while (size >= 1024 && order < SizeUnits.Length - 1)
        {
            order++;
            size /= 1024;
        }

        return order == 0
            ? $"{size.ToString("0", System.Globalization.CultureInfo.InvariantCulture)} {SizeUnits[order]}"
            : $"{size.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)} {SizeUnits[order]}";
    }

    public static string FormatPrecise(long bytes)
    {
        if (bytes < 0) return "0 B";
        if (bytes == 0) return "0 B";

        var order = 0;
        double size = bytes;

        while (size >= 1024 && order < SizeUnits.Length - 1)
        {
            order++;
            size /= 1024;
        }

        return $"{size.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)} {SizeUnits[order]}";
    }
}
