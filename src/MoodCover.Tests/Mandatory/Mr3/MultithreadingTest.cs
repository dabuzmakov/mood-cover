using FluentAssertions;
using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Options;
using MoodCover.Tests.Support;

namespace MoodCover.Tests.Mandatory.Mr3;

/// <summary>
/// Обязательные юнит-тесты MR3: многопоточный рендер «в памяти» — без гонок
/// и с воспроизводимым результатом для фиксированного числа потоков.
///
/// Проверка benchmark-отчёта через настоящий CLI лежит в
/// <c>MoodCover.IntegrationTests.Mandatory.Mr3.CliBenchmarkTest</c>.
/// </summary>
public class MultithreadingTest : IClassFixture<TestServiceProvider>
{
    private readonly FractalFlameOptions _testOptions;

    public MultithreadingTest(TestServiceProvider provider)
    {
        _testOptions = new FractalFlameOptions(
            VariationSelectonRules:
            [
                (provider.Variations.Get("linear"), 1.0),
                (provider.Variations.Get("sinusoidal"), 1.0)
            ],
            AffineParams:
            [
                new(0.4, 0, -0.3, 0, 0.4, -0.2),
                new(0.4, 0, 0.3, 0, 0.4, 0.2)
            ],
            Palette: provider.Palettes.Get("warm"),
            Gamma: 1,
            Iterations: 10025,
            Threads: 1,
            Height: 64,
            Width: 64,
            Seed: 1);
    }

    [Theory(DisplayName = "Рендер на 2 и 4 потоках даёт ненулевой буфер пикселей")]
    [InlineData(2, 1025)]
    [InlineData(4, 1025)]
    [InlineData(8, 1025)]
    [InlineData(4, 3)]
    public async Task MultithreadedRenderProducesNonEmptyBuffer(int threads, int iterations)
    {
        var renderer = new FractalFlameRenderer();
        var options = _testOptions with { Threads = threads, Iterations = iterations };

        var result = await renderer.AccumulateHitsAsync(options);

        result.Cast<PixelAccumulator>().Should().Contain(pixel => pixel.Hits > 0);

        result.Cast<PixelAccumulator>().Sum(pixel => pixel.Hits).Should().Be(iterations);
    }

    [Theory(DisplayName = "Одинаковый конфиг + seed + число потоков дают одинаковый результат")]
    [InlineData(2, 1)]
    [InlineData(4, 1)]
    [InlineData(8, 42)]
    public async Task ResultIsReproducibleForFixedThreadCount(int threads, int seed)
    {
        var renderer = new FractalFlameRenderer();
        var options = _testOptions with { Threads = threads, Seed = seed };

        var firstResult = await renderer.AccumulateHitsAsync(options);
        var secondResult = await renderer.AccumulateHitsAsync(options);

        firstResult.Cast<PixelAccumulator>()
            .Should().Equal(secondResult.Cast<PixelAccumulator>());
    }

    [Theory(DisplayName = "При многопоточном рендере нет исключений конкурентного доступа")]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    public async Task NoConcurrentAccessExceptions(int threads)
    {
        var renderer = new FractalFlameRenderer();
        var options = _testOptions with { Threads = threads };

        var action = async () => await renderer.AccumulateHitsAsync(options);

        await action.Should().NotThrowAsync();
    }
}
