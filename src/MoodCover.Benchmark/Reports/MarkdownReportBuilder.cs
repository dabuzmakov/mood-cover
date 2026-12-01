using System.Text;

namespace MoodCover.Benchmark.Reports;

public class MarkdownReportBuilder : IReportBuilder
{
    public string Extension => ".md";

    public async Task SaveAsync(BenchmarkResult result, string reportPath)
    {
        var fullPath = Path.GetFullPath(reportPath);
        var reportDirectory = Path.GetDirectoryName(fullPath)!;

        var report = new StringBuilder();
        report.AppendLine("# MoodCover: отчёт сравнения производительности");
        report.AppendLine();
        report.AppendLine("## Конфигурация");
        report.AppendLine();
        report.AppendLine("```json");
        report.AppendLine(result.Options.ToJson());
        report.AppendLine("```");
        report.AppendLine();
        report.AppendLine("## Результаты");
        report.AppendLine();

        for (var i = 0; i < result.Measurements.Count; i++)
        {
            var measurement = result.Measurements[i];
            var imageLink = Path.GetRelativePath(reportDirectory, measurement.ImagePath)
                .Replace('\\', '/');

            report.AppendLine($"### Запуск {i + 1}");
            report.AppendLine();
            report.AppendLine($"- Потоки: {measurement.ThreadCount}");
            report.AppendLine($"- Время: {measurement.Elapsed.TotalMilliseconds:F3} мс");
            report.AppendLine($"- Ускорение относительно одного потока: {measurement.Speedup:F2}x");
            report.AppendLine($"- Изображение: [PNG](<{imageLink}>)");
            report.AppendLine();
            report.AppendLine($"![Результат запуска {i + 1}](<{imageLink}>)");
            report.AppendLine();
        }

        await File.WriteAllTextAsync(fullPath, report.ToString());
    }
}
