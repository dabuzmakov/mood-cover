using FluentAssertions;
using MoodCover.IntegrationTests.Support;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace MoodCover.IntegrationTests.Mandatory.Mr1;

/// <summary>
/// Интеграционные тесты MR1: запускают собранный исполняемый файл отдельным
/// процессом и проверяют создание PNG-файла по конфигу.
///
/// Формулы аффинного преобразования и трансформаций проверяются юнит-тестами
/// в <c>MoodCover.Tests.Mandatory.Mr1.RendererTest</c>.
/// </summary>
public class CliRenderTest : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("MoodCover.CliRenderTest-").FullName;

    [Theory(DisplayName = "PNG создан, не пуст и имеет размер из конфига")]
    [InlineData(64, 48, 1)]
    [InlineData(48, 64, 4)]
    [InlineData(96, 96, 2)]
    public void PngIsCreatedWithConfiguredSize(int width, int height, int threads)
    {
        WriteConfig(width, height, threads);

        var result = CliRunner.Run(_directory, null, "--config", "config.json");

        var path = Path.Combine(_directory, "result.png");
        File.Exists(path).Should().BeTrue();

        var bytes = File.ReadAllBytes(path);
        bytes.Should().NotBeEmpty();

        using var image = Image.Load<Rgb24>(path);

        image.Width.Should().Be(width);
        image.Height.Should().Be(height);
    }

    [Theory(DisplayName = "Одинаковые входные параметры дают одинаковый PNG-файл")]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(4, 3)]
    public void SameInputsProduceSamePng(int threads, int seed)
    {
        WriteConfig(64, 64, threads);

        var firstResult = CliRunner.Run(_directory, null,
            "--config", "config.json", "--seed", seed.ToString(), "--output", "first.png");
        var secondResult = CliRunner.Run(_directory, null,
            "--config", "config.json", "--seed", seed.ToString(), "--output", "second.png");

        var firstBytes = File.ReadAllBytes(Path.Combine(_directory, "first.png"));
        var secondBytes = File.ReadAllBytes(Path.Combine(_directory, "second.png"));

        firstBytes.Should().NotBeEmpty();
        firstBytes.Should().Equal(secondBytes);
    }

    [Theory(DisplayName = "Разный seed даёт разный PNG-файл")]
    [InlineData(1, 1, 2)]
    [InlineData(2, 3, 4)]
    [InlineData(4, 5, 6)]
    public void DifferentSeedProducesDifferentPng(int threads, int firstSeed, int secondSeed)
    {
        WriteConfig(64, 64, threads);

        var firstResult = CliRunner.Run(_directory, null,
            "--config", "config.json", "--seed", firstSeed.ToString(), "--output", "first.png");
        var secondResult = CliRunner.Run(_directory, null,
            "--config", "config.json", "--seed", secondSeed.ToString(), "--output", "second.png");

        var firstBytes = File.ReadAllBytes(Path.Combine(_directory, "first.png"));
        var secondBytes = File.ReadAllBytes(Path.Combine(_directory, "second.png"));

        firstBytes.Should().NotBeEmpty();
        secondBytes.Should().NotBeEmpty();
        firstBytes.Should().NotEqual(secondBytes);
    }

    private void WriteConfig(int width, int height, int threads)
    {
        File.WriteAllText(Path.Combine(_directory, "config.json"), $$"""
            {
              "width": {{width}},
              "height": {{height}},
              "iterations": 1025,
              "seed": 1,
              "threads": {{threads}},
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
