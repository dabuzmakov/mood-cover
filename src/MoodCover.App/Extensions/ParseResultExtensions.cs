using MoodCover.App.UI;
using System.CommandLine;

namespace MoodCover.App.Extensions;

public static class ParseResultExtensions
{
    public static RenderSettings ToSettings(this ParseResult result)
    {
        if (!result.GetValue<string?>("--functions")
                .TryParseFunctions(out var functions))
        {
            throw new ArgumentException("Некорректный формат --functions.");
        }

        if (!result.GetValue<string?>("--affine-params")
                .TryParseAffine(out var affines))
        {
            throw new ArgumentException("Некорректный формат --affine-params.");
        }

        return new RenderSettings
        {
            Width = result.GetValue<int?>("--width"),
            Height = result.GetValue<int?>("--height"),
            Gamma = result.GetValue<double?>("--gamma"),
            Iterations = result.GetValue<int?>("--iterations"),
            Seed = result.GetValue<int?>("--seed"),
            Preset = result.GetValue<string?>("--preset"),
            Palette = result.GetValue<string?>("--palette"),
            Functions = functions,
            AffineParams = affines
        };
    }
}
