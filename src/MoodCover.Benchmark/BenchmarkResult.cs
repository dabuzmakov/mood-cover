namespace MoodCover.Benchmark;

public record BenchmarkResult(
    BenchmarkOptions Options,
    IReadOnlyList<Measurement> Measurements);