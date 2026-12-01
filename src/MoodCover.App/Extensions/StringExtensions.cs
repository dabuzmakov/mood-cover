using MoodCover.App.UI;
using MoodCover.Core.Options;
using System.Globalization;

namespace MoodCover.App.Extensions;

public static class StringExtensions
{
    public static bool TryParseFunctions(this string? text, out FunctionSettings[]? result)
    {
        result = null;

        if (text is null)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var functions = new List<FunctionSettings>();

        foreach (var item in text.Split(',', StringSplitOptions.TrimEntries))
        {
            var parts = item.Split(':', StringSplitOptions.TrimEntries);

            if (parts.Length != 2 ||
                string.IsNullOrWhiteSpace(parts[0]) ||
                !double.TryParse(
                    parts[1],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var weight))
            {
                return false;
            }

            functions.Add(new FunctionSettings(parts[0], weight));
        }

        result = functions.ToArray();
        return true;
    }

    public static bool TryParseAffine(this string? text, out AffineParameters[]? result)
    {
        result = null;

        if (text is null)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var affines = new List<AffineParameters>();

        foreach (var item in text.Split(';', StringSplitOptions.TrimEntries))
        {
            var parts = item.Split(',', StringSplitOptions.TrimEntries);

            if (parts.Length != 6)
            {
                return false;
            }

            var values = new double[6];

            for (var i = 0; i < 6; i++)
            {
                if (!double.TryParse(
                    parts[i],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out values[i]))
                {
                    return false;
                }
            }

            affines.Add(new AffineParameters(
                values[0], values[1], values[2],
                values[3], values[4], values[5]));
        }

        result = affines.ToArray();
        return true;
    }

    public static bool TryParseThreadCounts(this string? text, out int[]? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var counts = new List<int>();

        foreach (var item in text.Split(',', StringSplitOptions.TrimEntries))
        {
            if (!int.TryParse(
                item,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var count))
            {
                return false;
            }

            counts.Add(count);
        }

        result = counts.ToArray();
        return true;
    }
}
