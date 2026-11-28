using MoodCover.App.App.Exceptions;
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
            throw new UserInputException(
                "--functions: ожидается формат swirl:1.0,linear:0.5...");
        }

        if (!result.GetValue<string?>("--affine-params")
                .TryParseAffine(out var affines))
        {
            throw new UserInputException("--affine-params: ожидается формат a,b,c,d,e,f;a,b...");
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
