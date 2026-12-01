namespace MoodCover.Benchmark.Reports;

public interface IReportBuilder
{
    public Task SaveAsync(BenchmarkResult result, string reportPath);
}