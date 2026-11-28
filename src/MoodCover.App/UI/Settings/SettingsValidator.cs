using MoodCover.App.App;
using MoodCover.Core.Fractal_Flame.Palettes;
using MoodCover.Core.Fractal_Flame.Variations;

namespace MoodCover.App.UI.Settings;

public class SettingsValidator
{
    private readonly NamedRegistry<IVariation> _variations;
    private readonly NamedRegistry<IPalette> _palettes;
    private readonly NamedRegistry<RenderPreset> _presets;

    public SettingsValidator(
        NamedRegistry<IVariation> variations,
        NamedRegistry<IPalette> palettes,
        NamedRegistry<RenderPreset> presets)
    {
        _variations = variations;
        _palettes = palettes;
        _presets = presets;
    }

    public void ValidateRenderSettings(RenderSettings settings)
    {
        ValidateCommonSettings(settings);

        ValidatePositive(settings.Threads, "threads");
        ValidateOutputPath(settings.Output, ".png");
    }

    public void ValidateBenchmarkSettings(
        RenderSettings settings,
        IReadOnlyList<int> threadCounts,
        string reportPath)
    {
        ValidateCommonSettings(settings);

        ArgumentNullException.ThrowIfNull(threadCounts);

        if (threadCounts.Count == 0)
            throw new ArgumentException(
                "threads: список должен содержать хотя бы одно значение.");

        foreach (var count in threadCounts)
            ValidatePositive(count, "threads");

        ValidateOutputPath(reportPath, ".md");
    }

    private void ValidateCommonSettings(RenderSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        ValidatePositive(settings.Width, "width");
        ValidatePositive(settings.Height, "height");
        ValidatePositive(settings.Iterations, "iterations");

        _presets.Get(settings.Preset!);
        _palettes.Get(settings.Palette!);

        ValidateGamma(settings.Gamma);
        ValidateFunctions(settings);
        ValidateAffineParams(settings);
    }
    private static void ValidateGamma(double? gamma)
    {
        if (gamma is not double value ||
            !double.IsFinite(value) ||
            value <= 0)
        {
            throw new ArgumentException(
                "gamma: значение должно быть конечным числом больше нуля.");
        }
    }

    private void ValidateFunctions(RenderSettings settings)
    {
        if (settings.Functions is null || settings.Functions.Count == 0)
            throw new ArgumentException(
                "functions: список трансформаций не должен быть пустым.");

        var totalWeight = 0.0;

        foreach (var function in settings.Functions)
        {
            if (function is null || string.IsNullOrWhiteSpace(function.Name))
                throw new ArgumentException(
                    "functions: имя трансформации не должно быть пустым.");

            _variations.Get(function.Name);

            if (!double.IsFinite(function.Weight) || function.Weight < 0)
            {
                throw new ArgumentException(
                    $"functions: вес {function.Name} должен быть " +
                    "конечным неотрицательным числом.");
            }

            totalWeight += function.Weight;
        }

        if (!double.IsFinite(totalWeight))
            throw new ArgumentException(
                "functions: сумма весов слишком велика.");

        if (totalWeight <= 0)
            throw new ArgumentException(
                "functions: хотя бы один вес должен быть больше нуля.");
    }

    private static void ValidateAffineParams(RenderSettings settings)
    {
        if (settings.AffineParams is null || settings.AffineParams.Count == 0)
        {
            throw new ArgumentException(
                "affineParams: список преобразований не должен быть пустым.");
        }

        foreach (var affine in settings.AffineParams)
        {
            if (!double.IsFinite(affine.A) ||
                !double.IsFinite(affine.B) ||
                !double.IsFinite(affine.C) ||
                !double.IsFinite(affine.D) ||
                !double.IsFinite(affine.E) ||
                !double.IsFinite(affine.F))
            {
                throw new ArgumentException(
                    "affineParams: все коэффициенты должны быть конечными числами.");
            }
        }
    }

    private static void ValidatePositive(int? value, string name)
    {
        if (value is not > 0)
            throw new ArgumentException(
                $"{name}: значение должно быть больше нуля.");
    }

    private static void ValidateOutputPath(
        string? path, string expectedExtension)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("output: путь не задан.");

        string fullPath;

        try
        {
            fullPath = Path.GetFullPath(path);
        }
        catch (Exception exception) when (
            exception is ArgumentException or
            NotSupportedException or
            PathTooLongException)
        {
            throw new ArgumentException(
                "output: некорректный путь.", exception);
        }

        if (string.IsNullOrWhiteSpace(
                Path.GetFileNameWithoutExtension(fullPath)))
        {
            throw new ArgumentException("output: имя файла не задано.");
        }

        if (!string.Equals(
                Path.GetExtension(fullPath),
                expectedExtension,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                $"output: ожидается расширение {expectedExtension}.");
        }
    }
}
