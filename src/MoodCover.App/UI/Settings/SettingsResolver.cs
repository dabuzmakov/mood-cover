using MoodCover.App.App;
using MoodCover.App.App.Exceptions;
using MoodCover.App.UI.Settings;
using MoodCover.Benchmark;
using MoodCover.Core.Fractal_Flame.Palettes;
using MoodCover.Core.Fractal_Flame.Variations;
using MoodCover.Core.Options;

namespace MoodCover.App.UI;

public class SettingsResolver
{
    private static readonly RenderSettings Defaults = new()
    {
        Preset = "chill",
        Seed = Random.Shared.Next(),
        Gamma = 1.0,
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
        int? batchCount,
        RenderSettings settingsFromCli)
    {
        var settings = await GetCumulativeSettingsAsync(configPath, settingsFromCli);
        _validator.ValidateRenderSettings(settings, batchCount);

        var options = CreateRenderOptions(settings);
        return new RenderRequest(options, Path.GetFullPath(settings.Output!), batchCount ?? 1);
    }

    public async Task<BenchmarkRequest> ResolveBenchmarkAsync(
        string? configPath,
        RenderSettings settingsFromCli,
        int[] threadCounts,
        string reportPath)
    {
        var counts = threadCounts.ToArray();
        var settings = await GetCumulativeSettingsAsync(configPath, settingsFromCli);
        _validator.ValidateBenchmarkSettings(settings, counts, reportPath);

        var renderOptions = CreateRenderOptions(settings);

        var options = new BenchmarkOptions(
            RenderOptions: renderOptions,
            ThreadCounts: counts);

        return new BenchmarkRequest(options, Path.GetFullPath(reportPath));
    }

    private async Task<RenderSettings> GetCumulativeSettingsAsync(
       string? configPath,
       RenderSettings settingsFromCli)
    {
        ArgumentNullException.ThrowIfNull(settingsFromCli);

        var settingsFromJson = configPath is null
            ? new RenderSettings()
            : await _configReader.ReadAsync(configPath);

        var settings = new RenderSettings();

        settings = ApplySettingsLayer(settings, Defaults);
        settings = ApplySettingsLayer(settings, settingsFromJson);
        settings = ApplySettingsLayer(settings, settingsFromCli);

        return settings;
    }

    private RenderSettings ApplySettingsLayer(
        RenderSettings current,
        RenderSettings layer)
    {
        if (layer.Preset is not null)
        {
            if (!_presets.TryGet(layer.Preset, out var preset))
            {
                throw new UserInputException(
                    $"preset: неизвестный пресет {layer.Preset}.");
            }

            current = current.Apply(preset.ToSettings());
        }

        return current.Apply(layer);
    }

    private FractalFlameOptions CreateRenderOptions(RenderSettings settings)
    {
        var rules = settings.Functions!
            .Where(function => function.Weight > 0)
            .Select(function => (_variations.Get(function.Name), function.Weight))
            .ToArray();

        return new FractalFlameOptions(
            VariationSelectonRules: rules,
            AffineParams: settings.AffineParams!.ToArray(),
            Palette: _palettes.Get(settings.Palette!),
            Gamma: settings.Gamma!.Value,
            Iterations: settings.Iterations!.Value,
            Threads: settings.Threads!.Value,
            Height: settings.Height!.Value,
            Width: settings.Width!.Value,
            Seed: settings.Seed!.Value);
    }
}
