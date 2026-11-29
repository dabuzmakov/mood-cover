using FluentAssertions;
using MoodCover.IntegrationTests.Support;

namespace MoodCover.IntegrationTests.Mandatory.Mr2;

/// <summary>
/// Интеграционные тесты MR2: запускают собранный исполняемый файл и проверяют
/// валидацию аргументов — невалидный ввод даёт ненулевой код возврата и понятное
/// сообщение об ошибке.
///
/// Разбор JSON-конфига, дефолты и приоритет проверяются юнит-тестами в
/// <c>MoodCover.Tests.Mandatory.Mr2.ConfigTest</c>.
/// </summary>
public class CliValidationTest : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("MoodCover.CliValidationTest-").FullName;

    [Theory(DisplayName = "width/height/iterations/threads <= 0 -> ненулевой код возврата")]
    [InlineData("--width", "0")]
    [InlineData("--width", "-1")]
    [InlineData("--height", "0")]
    [InlineData("--height", "-5")]
    [InlineData("--iterations", "0")]
    [InlineData("--iterations", "-1")]
    [InlineData("--threads", "0")]
    [InlineData("--threads", "-1")]
    public void NonPositiveNumbersAreRejected(string option, string value)
    {
        WriteConfig();

        var result = CliRunner.Run(_directory, null, "--config", "config.json", option, value);

        result.ExitCode.Should().NotBe(0);
    }

    [Fact(DisplayName = "Пустой список трансформаций -> ненулевой код возврата")]
    public void EmptyFunctionListIsRejected()
    {
        File.WriteAllText(Path.Combine(_directory, "config.json"), """
            { "functions": [] }
            """);

        var result = CliRunner.Run(_directory, null, "--config", "config.json");

        result.ExitCode.Should().NotBe(0);
    }

    [Theory(DisplayName = "Неизвестная трансформация -> ненулевой код возврата и сообщение")]
    [InlineData("fdg5sge")]
    [InlineData("us5gs5g")]
    public void UnknownFunctionIsRejected(string name)
    {
        WriteConfig();

        var result = CliRunner.Run(_directory, null,
            "--config", "config.json", "--functions", $"{name}:1.0");

        result.ExitCode.Should().NotBe(0);

        result.Stderr.Should().Contain("Ошибка ввода:")
            .And.Contain("Неизвестная трансформация")
            .And.Contain(name);
    }

    [Theory(DisplayName = "Output без расширения .png -> ненулевой код возврата")]
    [InlineData("result")]
    [InlineData("result.jpg")]
    [InlineData("result.md")]
    public void OutputWithoutPngExtensionIsRejected(string output)
    {
        WriteConfig();

        var result = CliRunner.Run(_directory, null,
            "--config", "config.json", "--output", output);

        result.ExitCode.Should().NotBe(0);
    }

    [Theory(DisplayName = "CLI --threads имеет приоритет над JSON-конфигом")]
    [InlineData(2, 4)]
    [InlineData(4, 1)]
    [InlineData(0, 2)]
    public void CliOverridesJson(int jsonThreads, int cliThreads)
    {
        WriteConfig(jsonThreads);

        var result = CliRunner.Run(_directory, null,
            "--config", "config.json", "--threads", cliThreads.ToString(), "--output", "actual.png");

        WriteConfig(cliThreads);

        var expectedResult = CliRunner.Run(_directory, null,
            "--config", "config.json", "--output", "expected.png");

        var actualBytes = File.ReadAllBytes(Path.Combine(_directory, "actual.png"));
        var expectedBytes = File.ReadAllBytes(Path.Combine(_directory, "expected.png"));

        actualBytes.Should().NotBeEmpty();
        actualBytes.Should().Equal(expectedBytes);
    }

    private void WriteConfig(int threads = 1)
    {
        File.WriteAllText(Path.Combine(_directory, "config.json"), $$"""
            {
              "width": 64,
              "height": 64,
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
