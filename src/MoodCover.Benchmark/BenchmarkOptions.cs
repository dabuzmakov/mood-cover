using MoodCover.Core.Options;
using System.Text.Json;

namespace MoodCover.Benchmark;

public record BenchmarkOptions(
    FractalFlameOptions RenderOptions,
    IReadOnlyList<int> ThreadCounts)
{
    public string ToJson()
    {
        var config = new
        {
            RenderOptions = new
            {
                RenderOptions.Width,
                RenderOptions.Height,
                RenderOptions.Iterations,
                RenderOptions.Seed,
                RenderOptions.Threads,
                RenderOptions.Gamma,
                Palette = RenderOptions.Palette.Name,
                Functions = RenderOptions.VariationSelectonRules.Select(rule => new
                {
                    rule.Variation.Name,
                    rule.Weight
                }),
                RenderOptions.AffineParams
            },
            ThreadCounts
        };

        return JsonSerializer.Serialize(config, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
}
