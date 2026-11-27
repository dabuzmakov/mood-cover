using MoodCover.App.App;
using MoodCover.Core.Fractal_Flame.Palettes;
using MoodCover.Core.Fractal_Flame.Variations;
using System.ComponentModel.DataAnnotations;

namespace MoodCover.App.UI;

public class SettingsResolver
{
    private static readonly RenderSettings Defaults = new()
    {
        Preset = "chill",
        Seed = Random.Shared.Next(),
        Threads = 1,
        Output = "result.png"
    };

    private readonly NamedRegistry<IVariation> _variations;
    private readonly NamedRegistry<IPalette> _palettes;
    private readonly NamedRegistry<RenderPreset> _presets;
    private readonly JsonSettingsReader _configReader;
    private readonly SettingsValidator _validator;

    public SettingsResolver(
        NamedRegistry<IVariation> variations,
        NamedRegistry<IPalette> palettes,
        NamedRegistry<RenderPreset> presets,
        JsonSettingsReader configReader,
        SettingsValidator validator)
    {
        _variations = variations;
        _palettes = palettes;
        _presets = presets;
        _configReader = configReader;
        _validator = validator;
    }

    public async Task<RenderRequest> ResolveRenderAsync(
        string? configPath,
        RenderSettings settingsFromCli)
    {
        throw new NotImplementedException();
    }

    public async Task<BenchmarkRequest> ResolveBenchmarkAsync(
        string? configPath,
        RenderSettings settingsFromCli,
        int[] threadCounts,
        string reportPath)
    {
        throw new NotImplementedException();
    }
}
