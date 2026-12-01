namespace MoodCover.Benchmark.Reports;

public class HtmlReportBuilder : IReportBuilder
{
    public string Extension => ".html";

    public async Task SaveAsync(BenchmarkResult result, string reportPath)
    {
        throw new NotImplementedException();
    }
}
