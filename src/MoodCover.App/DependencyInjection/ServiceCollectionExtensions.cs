using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.App;
using MoodCover.App.CLI;
using MoodCover.App.Logging;
using MoodCover.App.UI;
using MoodCover.App.UI.Commands;
using MoodCover.App.UI.Settings;
using MoodCover.Benchmark;
using MoodCover.Benchmark.Reports;
using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Fractal_Flame.Variations;
using MoodCover.Core.Render;
using MoodCover.Core.Variations;

namespace MoodCover.App.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMoodCover(this IServiceCollection services)
    {
        services.AddPalettes();
        services.AddPresets();
        services.AddVariations();

        services.AddSingleton<ILogger, ConsoleLogger>();

        services.AddSingleton<FractalFlameRenderer>();
        services.AddSingleton<PngImageSaver>();

        services.AddSingleton<BenchmarkRunner>();
        services.AddSingleton<IReportBuilder, MarkdownReportBuilder>();
        services.AddSingleton<IReportBuilder, HtmlReportBuilder>();
        services.AddSingleton(sp => new NamedRegistry<IReportBuilder>(
            sp.GetServices<IReportBuilder>(),
            builder => builder.Extension));

        services.AddSingleton<MoodCoverApplication>();

        services.AddSingleton<JsonSettingsReader>();
        services.AddSingleton<SettingsValidator>();

        services.AddSingleton<SettingsResolver>();

        services.AddSingleton<RenderCommand>();
        services.AddSingleton<BenchmarkCommand>();

        services.AddSingleton<CliRunner>();

        return services;
    }

    private static IServiceCollection AddVariations(this IServiceCollection services)
    {
        services.AddSingleton<IVariation, LinearVariation>();
        services.AddSingleton<IVariation, SinusoidalVariation>();
        services.AddSingleton<IVariation, SphericalVariation>();
        services.AddSingleton<IVariation, SwirlVariation>();
        services.AddSingleton<IVariation, HorseshoeVariation>();
        services.AddSingleton<IVariation, PolarVariation>();
        services.AddSingleton<IVariation, HeartVariation>();
        services.AddSingleton<IVariation, DiskVariation>();

        services.AddSingleton(sp => new NamedRegistry<IVariation>(
            sp.GetServices<IVariation>(),
            variation => variation.Name));

        return services;
    }
}