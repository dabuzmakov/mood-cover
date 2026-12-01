namespace MoodCover.Benchmark;

public record Measurement(
    int ThreadCount,
    TimeSpan Elapsed,
    double Speedup,
    string ImagePath);