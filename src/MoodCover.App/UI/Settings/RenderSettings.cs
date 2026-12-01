using MoodCover.Core.Options;

namespace MoodCover.App.UI;

public record RenderSettings
{
    public int? Width { get; init; }
    public int? Height { get; init; }
    public int? Iterations { get; init; }
    public int? Seed { get; init; }
    public int? Threads { get; init; }

    public double? Gamma { get; init; }

    public string? Output { get; init; }
    public string? Preset { get; init; }
    public string? Palette { get; init; }

    public IReadOnlyList<FunctionSettings>? Functions { get; init; }
    public IReadOnlyList<AffineParameters>? AffineParams { get; init; }

    public RenderSettings Apply(RenderSettings next)
    {
        return this with
        {
            Width = next.Width ?? Width,
            Height = next.Height ?? Height,
            Gamma = next.Gamma ?? Gamma,
            Iterations = next.Iterations ?? Iterations,
            Seed = next.Seed ?? Seed,
            Threads = next.Threads ?? Threads,

            Output = next.Output ?? Output,
            Preset = next.Preset ?? Preset,
            Palette = next.Palette ?? Palette,

            Functions = next.Functions ?? Functions,
            AffineParams = next.AffineParams ?? AffineParams
        };
    }
}
