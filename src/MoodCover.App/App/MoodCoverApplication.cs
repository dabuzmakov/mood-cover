using MoodCover.App.App.Exceptions;
using MoodCover.App.Logging;
using MoodCover.Benchmark;
using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Render;

namespace MoodCover.App.App;

public class MoodCoverApplication
{
    private readonly FractalFlameRenderer _renderer;
    private readonly BenchmarkRunner _benchmark;
    private readonly PngImageSaver _imageSaver;
    private readonly MarkdownReportBuilder _reportBuilder;
    private readonly ILogger _logger;

    public MoodCoverApplication(
        FractalFlameRenderer renderer,
        BenchmarkRunner benchmark,
        PngImageSaver saver,
        MarkdownReportBuilder reportBuilder,
        ILogger logger)
    {
        _renderer = renderer;
        _benchmark = benchmark;
        _imageSaver = saver;
        _reportBuilder = reportBuilder;
        _logger = logger;
    }

    public async Task RenderAsync(RenderRequest request)
    {
        if (request.BatchCount == 1)
        {
            await RenderInnerAsync(request);
            return;
        }

        for (var i = 0; i < request.BatchCount; i++)
        {
            var innerRequest = request with
            {
                Options = request.Options with { Seed = unchecked(request.Options.Seed + i) },
                Path = Path.Combine(
                    Path.GetDirectoryName(request.Path)!,
                    $"{i + 1:D3}-{Path.GetFileName(request.Path)}")
            };

            try
            {
                await RenderInnerAsync(innerRequest, i + 1);
            }
            catch (OperationFailedException exception)
            {
                throw new OperationFailedException(
                    $"Серия прервана, сохранено {i} из {request.BatchCount} изображений. {exception.Message}",
                    exception);
            }
        }

        _logger.LogInfo($"Генерация завершена. Сохранено изображений: {request.BatchCount}.");
    }

    public async Task BenchmarkAsync(BenchmarkRequest request)
    {
        _logger.LogInfo(
            $"Запуск бенчмарка. Количество потоков: {string.Join(", ", request.Options.ThreadCounts)}.");

        var result = await _benchmark.MeasureAsync(request.Options);

        await _reportBuilder.SaveAsync(result, request.Path);

        _logger.LogInfo($"Отчёт сохранён: {request.Path}");
    }

    private async Task RenderInnerAsync(RenderRequest request, int imageNumber = 1)
    {
        var buffer = await _renderer.AccumulateHitsAsync(request.Options);

        try
        {
            await _imageSaver.SaveAsync(buffer, request.Path, request.Options.Gamma);
        }
        catch (Exception exception) when
            (exception is DirectoryNotFoundException
            or UnauthorizedAccessException
            or IOException)
        {
            throw new OperationFailedException($"Не удалось сохранить изображение, {exception.Message}");
        }
        catch (ArgumentException exception)
        {
            throw new UserInputException(exception.Message);
        }

        _logger.LogInfo($"Изображение сохранено: {request.Path}");
    }
}
