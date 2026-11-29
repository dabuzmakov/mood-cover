using MoodCover.App.App.Exceptions;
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

    public MoodCoverApplication(
        FractalFlameRenderer renderer,
        BenchmarkRunner benchmark,
        PngImageSaver saver,
        MarkdownReportBuilder reportBuilder)
    {
        _renderer = renderer;
        _benchmark = benchmark;
        _imageSaver = saver;
        _reportBuilder = reportBuilder;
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

            await RenderInnerAsync(innerRequest);
        }
    }

    public async Task BenchmarkAsync(BenchmarkRequest request)
    {
        var result = await _benchmark.MeasureAsync(request.Options);

        await _reportBuilder.SaveAsync(result, request.Path);
    }

    private async Task RenderInnerAsync(RenderRequest request)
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
    }
}
