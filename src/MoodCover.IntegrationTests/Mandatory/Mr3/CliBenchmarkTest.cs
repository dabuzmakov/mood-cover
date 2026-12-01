using FluentAssertions;
using MoodCover.IntegrationTests.Support;

namespace MoodCover.IntegrationTests.Mandatory.Mr3;

/// <summary>
/// Интеграционные тесты MR3: запускают собранный исполняемый файл в
/// benchmark-режиме и проверяют отчёт.
///
/// Многопоточный рендер «в памяти» проверяется юнит-тестами в
/// <c>MoodCover.Tests.Mandatory.Mr3.MultithreadingTest</c>.
/// </summary>
public class CliBenchmarkTest : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("MoodCover.CliBenchmarkTest-").FullName;

    [Theory(DisplayName = "Benchmark-отчёт создан и содержит строки для 1/2/4/8 потоков")]
    [InlineData(".md")]
    [InlineData(".html")]
    public void BenchmarkReportHasAllThreadCounts(string extension)
    {
        WriteConfig();

        var result = CliRunner.Run(_directory, null,
            "benchmark", "--config", "config.json", "--threads", "1,2,4,8",
            "--output", Path.Combine("reports", $"result{extension}"));

        var reportPath = Path.Combine(_directory, "reports", $"result{extension}");
        File.Exists(reportPath).Should().BeTrue();

        var report = File.ReadAllText(reportPath);
        report.Should().ContainAll(
            "Конфигурация",
            "Потоки: 1", "Потоки: 2", "Потоки: 4", "Потоки: 8",
            "Время:",
            "Ускорение относительно одного потока:",
            "Путь к изображению:");
    }

    private void WriteConfig()
    {
        File.WriteAllText(Path.Combine(_directory, "config.json"), """
            {
              "width": 64,
              "height": 64,
              "iterations": 10000,
              "seed": 1,
              "threads": 1,
              "gamma": 1.0,
              "output": "result.png",
              "palette": "warm",
              "functions": [
                { "name": "linear", "weight": 1.0 },
                { "name": "sinusoidal", "weight": 1.0 }
              ],
              "affineParams": [
                { "a": 0.4, "b": 0.0, "c": -0.3, "d": 0.0, "e": 0.4, "f": -0.2 },
                { "a": 0.4, "b": 0.0, "c": 0.3, "d": 0.0, "e": 0.4, "f": 0.2 }
              ]
            }
            """);
    }

    public void Dispose()
    {
        Directory.Delete(_directory, recursive: true);
    }
}
