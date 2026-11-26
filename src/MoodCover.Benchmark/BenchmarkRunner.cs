using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Render;

namespace MoodCover.Benchmark;

public class BenchmarkRunner
{
    private readonly FractalFlameRenderer _renderer;
    private readonly PngImageSaver _saver;

    public BenchmarkRunner(
        FractalFlameRenderer renderer,
        PngImageSaver saver)
    {
        _renderer = renderer;
        _saver = saver;
    }

    public async Task<BenchmarkResult> MeasureAsync(BenchmarkOptions options)
    {
        throw new NotImplementedException();
    }
}
