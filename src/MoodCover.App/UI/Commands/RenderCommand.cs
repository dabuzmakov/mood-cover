using MoodCover.App.App;
using MoodCover.App.Extensions;
using System.CommandLine;
using System.Globalization;

namespace MoodCover.App.UI.Commands;

public class RenderCommand : CommandFactory<RootCommand>
{
    private readonly MoodCoverApplication _app;
    private readonly SettingsResolver _resolver;

    public RenderCommand(
        MoodCoverApplication app,
        SettingsResolver resolver)
    {
        _app = app;
        _resolver = resolver;
    }

    protected override RootCommand CreateCommand() =>
        new("Генерация fractal flame изображений");

    protected override async Task<int> ExecuteAsync(
        ParseResult result,
        CancellationToken cancellationToken)
    {
        var settings = result.ToSettings() with
        {
            Threads = result.GetValue<int?>("--threads"),
            Output = result.GetValue<string?>("--output")
        };

        var request = await _resolver.ResolveRenderAsync(
            result.GetValue<string?>("--config"),
            result.GetValue<int?>("--batch"),
            settings);

        await _app.RenderAsync(request);
        return 0;
    }

    protected override IEnumerable<Option> CreateOptions() =>
    [
        new Option<string?>("--config")
        {
            Description = "Путь к JSON-файлу конфигурации",
            Recursive = true
        },
        new Option<int?>("--width")
        {
            Description = "Ширина изображения в пикселях",
            Recursive = true
        },
        new Option<int?>("--height")
        {
            Description = "Высота изображения в пикселях",
            Recursive = true
        },
        new Option<double?>("--gamma")
        {
            Description = "Гамма-коррекция",
            Recursive = true,
            CustomParser = result =>
            {
                if (result.Tokens.Count == 1 &&
                    double.TryParse(
                        result.Tokens[0].Value,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out var gamma))
                {
                    return gamma;
                }

                result.AddError("Укажите число с точкой в качестве десятичного разделителя.");
                return null;
            }
        },
        new Option<int?>("--iterations")
        {
            Description = "Количество итераций генерации",
            Recursive = true
        },
        new Option<int?>("--seed")
        {
            Description = "Начальное значение генератора случайных чисел",
            Recursive = true
        },
        new Option<string?>("--preset")
        {
            Description = "Пресет настроения: chill, energy, focus, party...",
            Recursive = true
        },
        new Option<string?>("--palette")
        {
            Description = "Цветовая палитра: warm, cold, neon, pastel, mono, rainbow...",
            Recursive = true
        },
        new Option<string?>("--functions")
        {
            Description = "Трансформации с весами: swirl:1.0,horseshoe:0.8...",
            Recursive = true
        },
        new Option<string?>("--affine-params")
        {
            Description = "Аффинные преобразования: a,b,c,d,e,f;...",
            Recursive = true
        },
        new Option<int?>("--batch")
        {
            Description = "Количество изображений batch генерации"
        },
        new Option<int?>("--threads")
        {
            Description = "Количество потоков генерации"
        },
        new Option<string?>("--output")
        {
            Description = "Путь к выходному PNG-файлу"
        }
    ];
}
