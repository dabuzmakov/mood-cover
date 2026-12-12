using MoodCover.App.Exceptions;
using MoodCover.App.Logging;
using MoodCover.Benchmark;
using MoodCover.Benchmark.Reports;
using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Render;

namespace MoodCover.App.App;

public class MoodCoverApplication
{
    private readonly FractalFlameRenderer _renderer;
    private readonly BenchmarkRunner _benchmark;
    private readonly PngImageSaver _imageSaver;
    private readonly NamedRegistry<IReportBuilder> _reportBuilders;
    private readonly ILogger _logger;

    public MoodCoverApplication(
        FractalFlameRenderer renderer,
        BenchmarkRunner benchmark,
        PngImageSaver saver,
        NamedRegistry<IReportBuilder> reportBuilders,
        ILogger logger)
    {
        _renderer = renderer;
        _benchmark = benchmark;
        _imageSaver = saver;
        _reportBuilders = reportBuilders;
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
                    $"Генерация прервана, сохраненено {i} из {request.BatchCount} изображений. {exception.Message}",
                    exception);
            }
        }

        _logger.LogInfo($"Генерация завершена. Сохранено изображений: {request.BatchCount}.");
    }

    public async Task BenchmarkAsync(BenchmarkRequest request)
    {
        var reportBuilder = _reportBuilders.Get(Path.GetExtension(request.Path));

        _logger.LogInfo(
            $"Запуск бенчмарка. Потоки: {string.Join(", ", request.Options.ThreadCounts)}.");

        BenchmarkResult result;

        try
        {
            result = await _benchmark.MeasureAllAsync(request.Options, request.Path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw CreateSaveException("изображения бенчмарка для отчёта", request.Path, exception);
        }

        try
        {
            await reportBuilder.SaveAsync(result, request.Path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw CreateSaveException("отчёт", request.Path, exception);
        }

        _logger.LogInfo($"Отчёт сохранён: {request.Path}.");
    }

    private async Task RenderInnerAsync(RenderRequest request, int imageNumber = 1)
    {
        var buffer = await _renderer.AccumulateHitsAsync(request.Options);

        try
        {
            await _imageSaver.SaveAsync(buffer, request.Path, request.Options.Gamma);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw CreateSaveException("изображение", request.Path, exception);
        }

        _logger.LogInfo(request.BatchCount == 1
            ? $"Изображение сохранено: {request.Path}."
            : $"Изображение {imageNumber}/{request.BatchCount} сохранено: {request.Path}.");
    }

    private static OperationFailedException CreateSaveException(
        string item, string path, Exception exception)
    {
        var reason = exception switch
        {
            DirectoryNotFoundException => "Каталог не найден.",
            UnauthorizedAccessException =>
                "Нет доступа к файлу. Проверьте права доступа и убедитесь, что путь не указывает на каталог.",
            _ => "Ошибка записи. Проверьте имя файла, не занят ли он другим процессом и достаточно ли места на диске."
        };

        return new OperationFailedException($"Не удалось сохранить {item} {path}. {reason}", exception);
    }
}
