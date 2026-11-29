using MoodCover.App.App;
using MoodCover.App.Exceptions;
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

    public void ValidateRenderSettings(RenderSettings settings, int? batchCount)
    {
        if (batchCount is not null && batchCount.Value < 1)
        {
            throw new UserInputException(
                "Количество изображений в серии должно быть больше нуля.");
        }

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
        {
            throw new UserInputException(
                "Для бенчмарка укажите хотя бы одно количество потоков.");
        }

        foreach (var count in threadCounts)
        {
            ValidatePositive(count, "threads");
        }

        ValidateOutputPath(reportPath, ".md");
    }

    private void ValidateCommonSettings(RenderSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        ValidatePositive(settings.Width, "width");
        ValidatePositive(settings.Height, "height");
        ValidatePositive(settings.Iterations, "iterations");

        if (string.IsNullOrWhiteSpace(settings.Preset) ||
            !_presets.TryGet(settings.Preset, out _))
        {
            throw new UserInputException(
                $"Неизвестный пресет {settings.Preset}.");
        }

        if (string.IsNullOrWhiteSpace(settings.Palette) ||
            !_palettes.TryGet(settings.Palette, out _))
        {
            throw new UserInputException(
                $"Неизвестная палитра {settings.Palette}.");
        }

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
            throw new UserInputException(
                "Параметр gamma должен быть конечным числом больше нуля.");
        }
    }

    private void ValidateFunctions(RenderSettings settings)
    {
        if (settings.Functions is null || settings.Functions.Count == 0)
        {
            throw new UserInputException("Укажите хотя бы одну трансформацию.");
        }

        var totalWeight = 0.0;

        foreach (var function in settings.Functions)
        {
            if (function is null || string.IsNullOrWhiteSpace(function.Name))
            {
                throw new UserInputException(
                    "Имя трансформации не должно быть пустым.");
            }

            if (!_variations.TryGet(function.Name, out _))
            {
                throw new UserInputException(
                    $"Неизвестная трансформация {function.Name}.");
            }

            if (!double.IsFinite(function.Weight) || function.Weight < 0)
            {
                throw new UserInputException(
                    $"Вес трансформации {function.Name} должен быть " +
                    "конечным неотрицательным числом.");
            }

            totalWeight += function.Weight;
        }

        if (!double.IsFinite(totalWeight))
        {
            throw new UserInputException(
                "Сумма весов трансформаций слишком велика.");
        }

        if (totalWeight <= 0)
        {
            throw new UserInputException(
                "Хотя бы одна трансформация должна иметь вес больше нуля.");
        }
    }

    private static void ValidateAffineParams(RenderSettings settings)
    {
        if (settings.AffineParams is null || settings.AffineParams.Count == 0)
        {
            throw new UserInputException(
                "Укажите хотя бы один набор аффинных коэффициентов.");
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
                throw new UserInputException(
                    "Все аффинные коэффициенты должны быть конечными числами.");
            }
        }
    }

    private static void ValidatePositive(int? value, string name)
    {
        if (value is not > 0)
        {
            throw new UserInputException(
                $"Параметр {name} должен быть больше нуля.");
        }
    }

    private static void ValidateOutputPath(
        string? path, string expectedExtension)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new UserInputException("Укажите путь к выходному файлу.");
        }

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
            throw new UserInputException(
                $"Некорректный путь к выходному файлу {path}.", exception);
        }

        if (string.IsNullOrWhiteSpace(
                Path.GetFileNameWithoutExtension(fullPath)))
        {
            throw new UserInputException("Укажите имя выходного файла.");
        }

        if (!string.Equals(
                Path.GetExtension(fullPath),
                expectedExtension,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new UserInputException(
                $"Выходной файл должен иметь расширение {expectedExtension}.");
        }
    }
}
