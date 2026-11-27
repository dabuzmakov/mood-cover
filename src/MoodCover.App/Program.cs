using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.App;
using MoodCover.App.CLI;
using MoodCover.Benchmark;
using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Fractal_Flame.Palettes;
using MoodCover.Core.Fractal_Flame.Variations;
using MoodCover.Core.Registry;
using MoodCover.Core.Render;
using MoodCover.Core.Variations;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        var services = new ServiceCollection();

        //Вариации
        services.AddSingleton<IVariation, LinearVariation>();
        services.AddSingleton<IVariation, SinusoidalVariation>();
        services.AddSingleton<IVariation, SphericalVariation>();
        services.AddSingleton<IVariation, SwirlVariation>();
        services.AddSingleton<IVariation, HorseshoeVariation>();
        services.AddSingleton<IVariation, PolarVariation>();
        services.AddSingleton<IVariation, HeartVariation>();
        services.AddSingleton<IVariation, DiskVariation>();

        //Палитры
        services.AddSingleton<IPalette>(
            new GradientPalette("warm",
                new Color(190, 35, 20),
                new Color(255, 120, 25),
                new Color(255, 225, 130)));

        services.AddSingleton<IPalette>(
            new GradientPalette("cold",
                new Color(20, 35, 110),
                new Color(100, 225, 255)));

        services.AddSingleton<IPalette>(
            new GradientPalette("neon",
                new Color(255, 0, 160),
                new Color(90, 30, 255),
                new Color(0, 245, 255),
                new Color(170, 255, 0)));

        services.AddSingleton<IPalette>(
            new GradientPalette("pastel",
                new Color(255, 182, 193),
                new Color(210, 190, 255),
                new Color(170, 230, 210)));

        services.AddSingleton<IPalette>(
            new GradientPalette("mono",
                new Color(60, 60, 60),
                new Color(255, 255, 255)));

        services.AddSingleton<IPalette>(
            new GradientPalette("rainbow",
                new Color(255, 0, 0),
                new Color(255, 127, 0),
                new Color(255, 255, 0),
                new Color(0, 200, 0),
                new Color(0, 170, 255),
                new Color(45, 45, 255),
                new Color(148, 0, 211)));

        //Реестры
        services.AddSingleton(sp => new NamedRegistry<IVariation>(
            sp.GetServices<IVariation>(),
            v => v.Name));

        services.AddSingleton(sp => new NamedRegistry<IPalette>(
            sp.GetServices<IPalette>(),
            p => p.Name));

        services.AddSingleton<FractalFlameRenderer>();
        services.AddSingleton<PngImageSaver>();

        services.AddSingleton<BenchmarkRunner>();
        services.AddSingleton<MarkdownReportBuilder>();

        services.AddSingleton<MoodCoverApplication>();
        services.AddSingleton<CliRunner>();

        using var provider = services.BuildServiceProvider();
        var ui = provider.GetRequiredService<CliRunner>();

        return await ui.RunAsync(args);
    }
}