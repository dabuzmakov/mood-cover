using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Options;
using MoodCover.Core.Render;
using System.Diagnostics;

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

    public async Task<BenchmarkResult> MeasureAllAsync(BenchmarkOptions options, string outputPath)
    {
        var threadCounts = options.ThreadCounts.ToArray();
        var baseDirectory = GetBasePath(outputPath);
        Directory.CreateDirectory(baseDirectory);

        await JITWarmUpAsync(options.RenderOptions);

        var baselineIndex = Array.IndexOf(threadCounts, 1);
        var baselinePath = GetImagePath(baseDirectory, baselineIndex + 1, 1);
        var baselineElapsed = await MeasureAsync(
            options.RenderOptions with { Threads = 1 }, baselinePath);

        var measurements = new List<Measurement>();

        for (var i = 0; i < threadCounts.Length; i++)
        {
            if (i == baselineIndex)
            {
                measurements.Add(new Measurement(
                    ThreadCount: 1,
                    Elapsed: baselineElapsed,
                    Speedup: 1.0,
                    ImagePath: baselinePath));
                continue;
            }

            var localOptions = options.RenderOptions with
            {
                Threads = threadCounts[i]
            };
            var imagePath = GetImagePath(baseDirectory, i + 1, threadCounts[i]);
            var elapsed = await MeasureAsync(localOptions, imagePath);

            measurements.Add(new Measurement(
                ThreadCount: localOptions.Threads,
                Elapsed: elapsed,
                Speedup: baselineElapsed.TotalSeconds / elapsed.TotalSeconds,
                ImagePath: imagePath));
        }

        return new BenchmarkResult(
            Options: options,
            Measurements: measurements
        );
    }

    private async Task<TimeSpan> MeasureAsync(
        FractalFlameOptions options,
        string imagePath)
    {
        var sw = Stopwatch.StartNew();
        var buffer = await _renderer.AccumulateHitsAsync(options);
        sw.Stop();

        var elapsed = sw.Elapsed;

        if (elapsed == TimeSpan.Zero)
        {
            throw new InvalidOperationException(
                "Рендер завершился слишком быстро для измерения. Увеличьте количество итераций.");
        }

        await _saver.SaveAsync(buffer, imagePath, options.Gamma);

        return elapsed;
    }

    private async Task JITWarmUpAsync(FractalFlameOptions options)
    {
        var warmUpOptions = options with
        {
            Width = 64,
            Height = 64,
            Iterations = 10000,
        };

        await _renderer.AccumulateHitsAsync(warmUpOptions with { Threads = 1 });
        await _renderer.AccumulateHitsAsync(warmUpOptions with { Threads = 2 });
    }

    private static string GetBasePath(string outputPath)
    {
        var reportDirectory = Path.GetDirectoryName(Path.GetFullPath(outputPath))!;
        var directoryName =
            $"benchmark-{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}-{Guid.NewGuid():N}";

        return Path.Combine(reportDirectory, directoryName);
    }

    private static string GetImagePath(string directory, int runNumber, int threads)
    {
        return Path.Combine(directory, $"{runNumber:D3}-threads-{threads}.png");
    }
}
