namespace MoodCover.Benchmark.Reports;

public interface IReportBuilder
{
    string Extension { get; }

    Task SaveAsync(BenchmarkResult result, string reportPath);
}
