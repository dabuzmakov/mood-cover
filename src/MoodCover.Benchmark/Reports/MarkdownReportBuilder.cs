namespace MoodCover.Benchmark.Reports;

public class MarkdownReportBuilder : IReportBuilder
{
    public string Extension => ".md";

    public async Task SaveAsync(BenchmarkResult result, string reportPath)
    {
        throw new NotImplementedException();
    }
}
