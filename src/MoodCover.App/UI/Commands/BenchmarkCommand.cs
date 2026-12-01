using MoodCover.App.App;
using MoodCover.App.Exceptions;
using MoodCover.App.Extensions;
using System.CommandLine;

namespace MoodCover.App.UI.Commands;

public class BenchmarkCommand : CommandFactory<Command>
{
    private readonly MoodCoverApplication _app;
    private readonly SettingsResolver _resolver;

    public BenchmarkCommand(
        MoodCoverApplication app,
        SettingsResolver resolver)
    {
        _app = app;
        _resolver = resolver;
    }

    protected override Command CreateCommand() =>
        new("benchmark", "Сравнение генерации на различном числе потоков");

    protected override async Task<int> ExecuteAsync(
        ParseResult result,
        CancellationToken cancellationToken)
    {
        var threadsText = result.GetValue<string>("--threads");

        if (!threadsText.TryParseThreadCounts(out var threadCounts))
        {
            throw new UserInputException(
                "Параметр --threads должен содержать целые числа через запятую, например 1,2,4,8.");
        }

        var request = await _resolver.ResolveBenchmarkAsync(
            result.GetValue<string?>("--config"),
            result.ToSettings(),
            threadCounts!,
            result.GetValue<string>("--output")!);

        await _app.BenchmarkAsync(request);
        return 0;
    }

    protected override IEnumerable<Option> CreateOptions() =>
    [
        new Option<string>("--threads")
        {
            Required = true,
            Description = "Количества потоков через запятую, например 1,2,4,8"
        },
        new Option<string>("--output")
        {
            Required = true,
            Description = "Путь к отчёту (.md или .html); формат определяется расширением"
        }
    ];
}
