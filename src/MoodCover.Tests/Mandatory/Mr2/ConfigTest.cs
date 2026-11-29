using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.Exceptions;
using MoodCover.App.UI;
using MoodCover.App.UI.Settings;
using MoodCover.Core.Options;
using MoodCover.Tests.Support;

namespace MoodCover.Tests.Mandatory.Mr2;

/// <summary>
/// Обязательные юнит-тесты MR2: чтение JSON-конфига, дефолты и приоритет
/// CLI над конфигом. Вызывают логику разбора конфига напрямую.
///
/// Валидация значений через настоящий CLI (ненулевой код возврата) лежит в
/// <c>MoodCover.IntegrationTests.Mandatory.Mr2.CliValidationTest</c>.
/// </summary>
public class ConfigTest : IClassFixture<TestServiceProvider>, IDisposable
{
    private readonly TestServiceProvider _serviceProvider;
    private readonly JsonSettingsReader _reader;
    private readonly SettingsResolver _resolver;
    private readonly string _directory = Directory.CreateTempSubdirectory("MoodCover.ConfigTest-").FullName;

    public ConfigTest(TestServiceProvider provider)
    {
        _serviceProvider = provider;
        _reader = provider.Services.GetRequiredService<JsonSettingsReader>();
        _resolver = provider.Services.GetRequiredService<SettingsResolver>();
    }

    [Theory(DisplayName = "Параметры читаются из JSON-конфига")]
    [InlineData(64, 48, 2)]
    [InlineData(128, 96, 4)]
    public async Task ParametersAreReadFromJson(int width, int height, int threads)
    {
        var path = await WriteConfigAsync($$"""
            {
              "width": {{width}},
              "height": {{height}},
              "iterations": 1025,
              "seed": 1,
              "threads": {{threads}},
              "gamma": 1.5,
              "output": "configured.png",
              "preset": "focus",
              "palette": "warm",
              "functions": [
                { "name": "linear", "weight": 1.0 },
                { "name": "sinusoidal", "weight": 0.5 }
              ],
              "affineParams": [
                { "a": 0.5, "b": 0.1, "c": -0.6, "d": -0.2, "e": 0.4, "f": 0.25 }
              ]
            }
            """);

        var settings = await _reader.ReadAsync(path);

        settings.Should().BeEquivalentTo(new RenderSettings
        {
            Width = width,
            Height = height,
            Iterations = 1025,
            Seed = 1,
            Threads = threads,
            Gamma = 1.5,
            Output = "configured.png",
            Preset = "focus",
            Palette = "warm",
            Functions = [new("linear", 1.0), new("sinusoidal", 0.5)],
            AffineParams = [new(0.5, 0.1, -0.6, -0.2, 0.4, 0.25)]
        }, options => options.WithStrictOrdering());
    }

    [Theory(DisplayName = "Невалидный JSON отклоняется")]
    [InlineData("{")]
    [InlineData("{\"width\": \"wide\"}")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("")]
    public async Task InvalidJsonIsRejected(string json)
    {
        var path = await WriteConfigAsync(json);

        var action = () => _reader.ReadAsync(path);

        await action.Should().ThrowAsync<UserInputException>();
    }

    [Theory(DisplayName = "Дефолты заполняют пропущенные поля конфига")]
    [InlineData("{}", null)]
    [InlineData("{\"width\": 64}", 64)]
    public async Task DefaultsFillTheGaps(string json, int? width)
    {
        var path = await WriteConfigAsync(json);
        var preset = _serviceProvider.Presets.Get("chill").Settings;

        var request = await _resolver.ResolveRenderAsync(path, null, new RenderSettings());

        request.Options.Width.Should().Be(width ?? preset.Width!.Value);
        request.Options.Height.Should().Be(preset.Height!.Value);
        request.Options.Iterations.Should().Be(preset.Iterations!.Value);
        request.Options.Threads.Should().Be(1);
        request.Options.Gamma.Should().Be(1.0);
        request.Options.Seed.Should().BeGreaterThanOrEqualTo(0);
        request.Options.Palette.Should().BeSameAs(_serviceProvider.Palettes.Get(preset.Palette!));
        request.Options.VariationSelectonRules.Should().Equal(
            preset.Functions!.Select(function =>
                (_serviceProvider.Variations.Get(function.Name), function.Weight)));
        request.Options.AffineParams.Should().Equal(preset.AffineParams!);
        request.Path.Should().Be(Path.GetFullPath("result.png"));
        request.BatchCount.Should().Be(1);
    }

    [Theory(DisplayName = "CLI-параметры имеют приоритет над JSON-конфигом")]
    [InlineData(2, 4)]
    [InlineData(4, 1)]
    public async Task CliOverridesJson(int jsonThreads, int cliThreads)
    {
        var path = await WriteConfigAsync($$"""
            {
              "width": 64,
              "height": 48,
              "iterations": 1025,
              "seed": 1,
              "threads": {{jsonThreads}},
              "gamma": 1.0,
              "output": "configured.png",
              "palette": "warm",
              "functions": [{ "name": "linear", "weight": 1.0 }],
              "affineParams": [
                { "a": 0.5, "b": 0.0, "c": -0.6, "d": 0.0, "e": 0.5, "f": -0.25 }
              ]
            }
            """);

        var settingsFromCli = new RenderSettings
        {
            Width = 128,
            Seed = 2,
            Threads = cliThreads,
            Gamma = 2.2,
            Output = "cli.png",
            Palette = "cold",
            Functions = [new("sinusoidal", 0.5)],
            AffineParams = [new(0.4, 0.1, 0.2, -0.1, 0.3, -0.2)]
        };

        var request = await _resolver.ResolveRenderAsync(path, null, settingsFromCli);

        request.Options.Width.Should().Be(128);
        request.Options.Height.Should().Be(48);
        request.Options.Iterations.Should().Be(1025);
        request.Options.Seed.Should().Be(2);
        request.Options.Threads.Should().Be(cliThreads);
        request.Options.Gamma.Should().Be(2.2);
        request.Options.Palette.Should().BeSameAs(_serviceProvider.Palettes.Get("cold"));
        request.Options.VariationSelectonRules.Should().Equal(
            (_serviceProvider.Variations.Get("sinusoidal"), 0.5));
        request.Options.AffineParams.Should().Equal(
            new AffineParameters(0.4, 0.1, 0.2, -0.1, 0.3, -0.2));
        request.Path.Should().Be(Path.GetFullPath("cli.png"));
    }

    private async Task<string> WriteConfigAsync(string json)
    {
        var path = Path.Combine(_directory, "config.json");
        await File.WriteAllTextAsync(path, json);
        return path;
    }

    public void Dispose()
    {
        Directory.Delete(_directory, recursive: true);
    }
}
