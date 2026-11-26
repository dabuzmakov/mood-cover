using MoodCover.App.Extensions;
using MoodCover.App.UI;
using System.CommandLine;

namespace MoodCover.App.CLI;

public class CliRunner
{
    private readonly MoodCoverApplication _app;
    private readonly SettingsResolver _resolver;

    public CliRunner(MoodCoverApplication app, SettingsResolver resolver)
    {
        _app = app;
        _resolver = resolver;
    }

    private readonly Option[] _rootCommandOptions =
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
            Description = "Пресет настроения: chill, energy, focus, party",
            Recursive = true
        },
        new Option<string?>("--palette")
        {
            Description = "Цветовая палитра: warm, cold, neon, pastel, mono, rainbow",
            Recursive = true
        },
        new Option<string?>("--functions")
        {
            Description = "Трансформации с весами: swirl:1.0,horseshoe:0.8",
            Recursive = true
        },
        new Option<string?>("--affine-params")
        {
            Description = "Аффинные преобразования: a,b,c,d,e,f;...",
            Recursive = true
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

    private readonly Option[] _benchmarkOptions =
    [
       new Option<string>("--threads")
        {
            Required = true,
            Description = "Количества потоков через запятую, например 1,2,4,8"
        },
        new Option<string>("--output")
        {
            Required = true,
            Description = "Путь к Markdown-отчёту"
        }
    ];

    public Task<int> RunAsync(string[] args)
    {
        var root = new RootCommand("Генерация fractal flame изображений");

        foreach (var option in _rootCommandOptions)
            root.Options.Add(option);

        var benchmark = new Command("benchmark", "Сравнение числа потоков");

        foreach (var option in _benchmarkOptions)
            benchmark.Options.Add(option);

        root.SetAction(async (result, _) => 
        {
            var settings = result.ToSettings() with
            {
                Threads = result.GetValue<int?>("--threads"),
                Output = result.GetValue<string?>("--output")
            };

            var request = await _resolver.ResolveRenderAsync(
                result.GetValue<string?>("--config"),
                settings);

            await _app.RenderAsync(request);
            return 0;
        });

        benchmark.SetAction(async (result, _)  =>
        {
            var threadsText = result.GetValue<string>("--threads");

            if (!threadsText.TryParseThreadCounts(out var counts))
                throw new ArgumentException("Некорректный формат --threads.");

            var request = await _resolver.ResolveBenchmarkAsync(
                result.GetValue<string?>("--config"),
                result.ToSettings(),
                counts!,
                result.GetValue<string>("--output")!);

            await _app.BenchmarkAsync(request);
            return 0;
        });

        root.Subcommands.Add(benchmark);
        return root.Parse(args).InvokeAsync();
    }
}
