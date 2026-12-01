using MoodCover.Core.Options;

namespace MoodCover.Benchmark;

public record BenchmarkOptions(
    FractalFlameOptions RenderOptions,
    IReadOnlyList<int> ThreadCounts);
