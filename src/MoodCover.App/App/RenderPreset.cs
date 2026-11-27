using MoodCover.App.UI;

namespace MoodCover.App.App;

public record RenderPreset(
    string Name,
    RenderSettings Settings)
{
    public RenderSettings ToSettings()
    {
        return new RenderSettings
        {
            Preset = Name,
            Width = Settings.Width,
            Height = Settings.Height,
            Iterations = Settings.Iterations,
            Palette = Settings.Palette,
            Functions = Settings.Functions,
            AffineParams = Settings.AffineParams
        };
    }
}
