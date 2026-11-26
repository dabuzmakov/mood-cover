using MoodCover.Benchmark;
using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Options;
using MoodCover.Core.Render;

namespace MoodCover.App;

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

    public async Task RenderAsync(FractalFlameOptions renderOptions, string imagePath)
    {
        var buffer = await _renderer.AccumulateHitsAsync(renderOptions);

        await _imageSaver.SaveAsync(buffer, imagePath);
    }

    public async Task BenchmarkAsync(BenchmarkOptions benchmarkOptions, string reportPath)
    {
        var result = await _benchmark.MeasureAsync(benchmarkOptions);

        await _reportBuilder.SaveAsync(result, reportPath);
    }
}
