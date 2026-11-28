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

        services.AddSingleton<IPalette>(
            new GradientPalette("agressive",
                new Color(28, 0, 8),
                new Color(110, 0, 20),
                new Color(235, 15, 30),
                new Color(255, 85, 10),
                new Color(255, 205, 75),
                new Color(255, 245, 225)));

        services.AddSingleton<IPalette>(
            new GradientPalette("aurora",
                new Color(18, 16, 66),
                new Color(72, 40, 180),
                new Color(0, 170, 180),
                new Color(120, 255, 196),
                new Color(230, 255, 230)));

        services.AddSingleton<IPalette>(
            new GradientPalette("ember",
                new Color(45, 10, 45),
                new Color(130, 25, 85),
                new Color(230, 65, 55),
                new Color(255, 170, 75),
                new Color(255, 235, 170)));

        services.AddSingleton<IPalette>(
            new GradientPalette("glacier",
                new Color(10, 30, 75),
                new Color(20, 100, 165),
                new Color(25, 210, 220),
                new Color(170, 245, 250),
                new Color(245, 255, 255)));

        services.AddSingleton<IPalette>(
            new GradientPalette("orchid",
                new Color(35, 10, 65),
                new Color(110, 30, 145),
                new Color(220, 80, 190),
                new Color(255, 160, 205),
                new Color(255, 235, 240)));

        services.AddSingleton<IPalette>(
            new GradientPalette("biolume",
                new Color(3, 25, 30),
                new Color(0, 100, 115),
                new Color(0, 205, 145),
                new Color(155, 245, 70),
                new Color(245, 255, 190)));

        services.AddSingleton<IPalette>(
            new GradientPalette("solar",
                new Color(60, 20, 5),
                new Color(175, 75, 10),
                new Color(245, 170, 35),
                new Color(255, 230, 115),
                new Color(255, 250, 215)));

        // Пресеты
        services.AddSingleton(new RenderPreset(
            Name: "chill",
            Settings: new RenderSettings
            {
                Width = 1920,
                Height = 1080,
                Iterations = 1_000_000,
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
                Iterations = 1_000_000,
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
                Iterations = 1_000_000,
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