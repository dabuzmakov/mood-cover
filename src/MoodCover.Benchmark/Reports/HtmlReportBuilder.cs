using System.Net;
using System.Text;

namespace MoodCover.Benchmark.Reports;

public class HtmlReportBuilder : IReportBuilder
{
    public string Extension => ".html";

    public async Task SaveAsync(BenchmarkResult result, string reportPath)
    {
        var fullPath = Path.GetFullPath(reportPath);
        var reportDirectory = Path.GetDirectoryName(fullPath)!;
        var report = new StringBuilder();

        report.AppendLine($$"""
            <!DOCTYPE html>
            <html lang="ru">
            <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <title>MoodCover: отчёт сравнения производительности</title>
                <style>
                    body { max-width: 900px; margin: 32px auto; padding: 0 20px; font-family: system-ui, sans-serif; line-height: 1.5; color: #242424; }
                    pre { padding: 16px; background: #f4f4f4; border-radius: 8px; overflow-x: auto; }
                    section { margin: 24px 0; padding: 20px; border: 1px solid #ddd; border-radius: 8px; }
                    img { display: block; max-width: 100%; height: auto; margin-top: 16px; }
                    a { color: #2459a6; overflow-wrap: anywhere; }
                </style>
            </head>
            <body>
                <h1>MoodCover: отчёт сравнения производительности</h1>
                <h2>Конфигурация</h2>
                <pre><code>{{WebUtility.HtmlEncode(result.Options.ToJson())}}</code></pre>
                <h2>Результаты</h2>
            """);

        for (var i = 0; i < result.Measurements.Count; i++)
        {
            var measurement = result.Measurements[i];
            var imagePath = Path.GetRelativePath(reportDirectory, measurement.ImagePath)
                .Replace('\\', '/');
            var imageLink = WebUtility.HtmlEncode(imagePath);

            report.AppendLine($$"""
                <section>
                    <h3>Запуск {{i + 1}}</h3>
                    <ul>
                        <li>Потоки: {{measurement.ThreadCount}}</li>
                        <li>Время: {{measurement.Elapsed.TotalMilliseconds:F3}} мс</li>
                        <li>Ускорение относительно одного потока: {{measurement.Speedup:F2}}x</li>
                        <li>Изображение: <a href="{{imageLink}}">{{imageLink}}</a></li>
                    </ul>
                    <img src="{{imageLink}}" alt="Результат запуска {{i + 1}}">
                </section>
                """);
        }

        report.AppendLine("</body>");
        report.AppendLine("</html>");

        await File.WriteAllTextAsync(fullPath, report.ToString());
    }
}
