using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.App;
using MoodCover.App.CLI;
using MoodCover.App.UI;
using MoodCover.App.UI.Commands;
using MoodCover.App.UI.Settings;
using MoodCover.Benchmark;
using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Fractal_Flame.Palettes;
using MoodCover.Core.Fractal_Flame.Variations;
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

        // Пресеты
        services.AddSingleton(new RenderPreset(
            Name: "chill",
            Settings: new RenderSettings
            {
                Width = 1920,
                Height = 1080,
                Iterations = 100000,
                Palette = "warm",
                Functions =
                [
                    new("swirl", 1.0),
                    new("horseshoe", 0.8),
                    new("spherical", 0.6),
                    new("sinusoidal", 0.4)
                ],
                AffineParams =
                [
                    new(0.5, 0, 0, 0, 0.5, 0),
                    new(-0.4, 0.3, 0.2, 0.3, 0.4, -0.1),
                    new(0.3, -0.5, -0.2, 0.5, 0.3, 0.1)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "energy",
            Settings: new RenderSettings
            {
                Width = 1920,
                Height = 1080,
                Iterations = 1_000_000,
                Palette = "warm",
                Functions =
                [
                    new("swirl", 2.0),
                    new("horseshoe", 1.0),
                    new("heart", 0.5)
                ],
                AffineParams =
                [
                    new(0.55, -0.35, -0.55,  0.35, 0.55, -0.20),
                    new(0.55,  0.35,  0.55, -0.35, 0.55,  0.20),
                    new(0.45, -0.20,  0.00,  0.20, 0.45,  0.60)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "focus",
            Settings: new RenderSettings
            {
                Width = 1600,
                Height = 900,
                Iterations = 500_000,
                Palette = "cold",
                Functions =
                [
                    new("linear", 3.0),
                    new("sinusoidal", 1.0)
                ],
                AffineParams =
                [
                    new(0.52,  0.00, -0.60,  0.00, 0.52, -0.30),
                    new(0.52,  0.00,  0.60,  0.00, 0.52, -0.30),
                    new(0.48, -0.12,  0.00,  0.12, 0.48,  0.55)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "party",
            Settings: new RenderSettings
            {
                Width = 1920,
                Height = 1080,
                Iterations = 2_000_000,
                Palette = "neon",
                Functions =
                [
                    new("disk", 2.0),
                    new("swirl", 1.5),
                    new("heart", 1.0),
                    new("linear", 0.3)
                ],
                AffineParams =
                [
                    new(0.60, -0.25, -0.85,  0.25, 0.60, -0.30),
                    new(0.60,  0.25,  0.85, -0.25, 0.60,  0.30),
                    new(0.50, -0.30,  0.00,  0.30, 0.50,  0.65),
                    new(0.45,  0.20,  0.00, -0.20, 0.45, -0.65)
                ]
            }));

        //Реестры
        services.AddSingleton(sp => new NamedRegistry<IVariation>(
            sp.GetServices<IVariation>(),
            variation => variation.Name));

        services.AddSingleton(sp => new NamedRegistry<IPalette>(
            sp.GetServices<IPalette>(),
            palette => palette.Name));

        services.AddSingleton(sp => new NamedRegistry<RenderPreset>(
            sp.GetServices<RenderPreset>(),
            preset => preset.Name));

        services.AddSingleton<FractalFlameRenderer>();
        services.AddSingleton<PngImageSaver>();

        services.AddSingleton<BenchmarkRunner>();
        services.AddSingleton<MarkdownReportBuilder>();

        services.AddSingleton<MoodCoverApplication>();

        services.AddSingleton<JsonSettingsReader>();
        services.AddSingleton<SettingsValidator>();

        services.AddSingleton<SettingsResolver>();

        services.AddSingleton<RenderCommand>();
        services.AddSingleton<BenchmarkCommand>();

        services.AddSingleton<CliRunner>();

        using var provider = services.BuildServiceProvider();
        var ui = provider.GetRequiredService<CliRunner>();

        return await ui.RunAsync(args);
    }
}