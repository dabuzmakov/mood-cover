using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.App;
using MoodCover.App.CLI;
using MoodCover.App.Logging;
using MoodCover.App.UI;
using MoodCover.App.UI.Commands;
using MoodCover.App.UI.Settings;
using MoodCover.Benchmark;
using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Fractal_Flame.Palettes;
using MoodCover.Core.Fractal_Flame.Variations;
using MoodCover.Core.Render;
using MoodCover.Core.Variations;
using System.Text;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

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
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "rainbow",
                Functions =
                [
                    new("sinusoidal", 2.5),
                    new("swirl", 1.0),
                    new("linear", 0.5)
                ],
                AffineParams =
                [
                    new(0.68, -0.22, -0.55, 0.22, 0.68, -0.20),
                    new(0.68, 0.22, 0.55, -0.22, 0.68, 0.20),
                    new(0.58, -0.12, 0.00, 0.12, 0.58, 0.60)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "energy",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "solar",
                Functions =
                [
                    new("swirl", 1.0)
                ],
                AffineParams =
                [
                    new(0.74, -0.34, -0.36, 0.28, 0.67, 0.19),
                    new(-0.42, 0.51, 0.47, -0.60, -0.24, -0.21),
                    new(0.33, 0.13, -0.12, -0.18, 0.69, -0.55)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "focus",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "neon",
                Functions =
                [
                    new("disk", 4.0),
                    new("swirl", 1.0),
                    new("linear", 0.2)
                ],
                AffineParams =
                [
                    new(0.60, -0.25, -0.85, 0.25, 0.60, -0.30),
                    new(0.60, 0.25, 0.85, -0.25, 0.60, 0.30),
                    new(0.56, 0.00, 0.00, 0.00, 0.56, 0.58)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "ice",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "cold",
                Functions =
                [
                    new("linear", 1.0)
                ],
                AffineParams =
                [
                    new(0.40, -0.55, -0.35, 0.55, 0.40, -0.15),
                    new(-0.50, 0.27, 0.42, 0.15, 0.50, 0.40),
                    new(0.30, 0.15, 0.08, -0.10, -0.40, -0.58)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "life",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "biolume",
                Functions =
                [
                    new("linear", 3.0),
                    new("sinusoidal", 0.15),
                    new("horseshoe", 0.1)
                ],
                AffineParams =
                [
                    new(0.08, 0.00, 0.00, 0.00, 0.45, -0.45),
                    new(0.43, -0.25, -0.28, 0.30, 0.60, 0.25),
                    new(0.43, 0.25, 0.28, -0.30, 0.60, 0.25)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "party",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "rainbow",
                Functions =
                [
                    new("swirl", 1.0)
                ],
                AffineParams =
                [
                    new(
                        0.1626019297363147,
                        -0.49972436231158046,
                        -0.5824181856851008,
                        0.49972436231158046,
                        0.1626019297363147,
                        0.1193588078693103),
                    new(
                        0.4899635629035239,
                        0.060726462522697144,
                        0.43118893411576,
                        -0.060726462522697144,
                        0.4899635629035239,
                        0.07446542949285317),
                    new(
                        0.29265556758358857,
                        -0.41329798660182526,
                        -0.5212738343664456,
                        0.41329798660182526,
                        0.29265556758358857,
                        -0.09705113771822693),
                    new(
                        0.6132261352051713,
                        -0.18723000857069802,
                        0.6645028966649278,
                        0.18723000857069802,
                        0.6132261352051713,
                        0.41516103767562995)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "rampage",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "agressive",
                Functions =
                [
                    new("heart", 3.0),
                    new("swirl", 0.5),
                    new("sinusoidal", 0.2)
                ],
                AffineParams =
                [
                    new(0.54, -0.30, -0.55, 0.30, 0.54, -0.25),
                    new(0.54, 0.30, 0.55, -0.30, 0.54, -0.25),
                    new(0.45, -0.15, 0.00, 0.15, 0.45, 0.65)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "reverie",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "orchid",
                Functions =
                [
                    new("heart", 2.0),
                    new("disk", 1.0),
                    new("sinusoidal", 0.3)
                ],
                AffineParams =
                [
                    new(0.50, -0.30, -0.60, 0.30, 0.50, -0.20),
                    new(0.50, 0.30, 0.60, -0.30, 0.50, -0.20),
                    new(0.50, 0.00, 0.00, 0.00, 0.50, 0.65),
                    new(0.45, -0.12, 0.00, 0.12, 0.45, -0.65)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "wraith",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "mono",
                Functions =
                [
                    new("polar", 5.0),
                    new("linear", 0.3)
                ],
                AffineParams =
                [
                    new(0.55, -0.10, -0.67, 0.42, 0.60, -0.23),
                    new(-0.30, -0.63, 0.38, 0.64, -0.20, 0.33),
                    new(0.65, 0.28, 0.03, -0.22, 0.40, -0.61)
                ]
            }));

        services.AddSingleton(new RenderPreset(
            Name: "crystal",
            Settings: new RenderSettings
            {
                Width = 1000,
                Height = 1000,
                Iterations = 100_000_000,
                Palette = "glacier",
                Functions =
                [
                    new("linear", 1.0),
                    new("swirl", 0.04)
                ],
                AffineParams =
                [
                    new(
                        0.367051813989846,
                        -0.09835123713895788,
                        0.56,
                        0.09835123713895788,
                        0.367051813989846,
                        0.0),
                    new(
                        0.367051813989846,
                        0.09835123713895788,
                        0.2800000000000001,
                        -0.09835123713895788,
                        0.367051813989846,
                        0.48497422611928565),
                    new(
                        0.367051813989846,
                        -0.09835123713895788,
                        -0.2799999999999999,
                        0.09835123713895788,
                        0.367051813989846,
                        0.4849742261192857),
                    new(
                        0.367051813989846,
                        0.09835123713895788,
                        -0.56,
                        -0.09835123713895788,
                        0.367051813989846,
                        6.858022075225179e-17),
                    new(
                        0.367051813989846,
                        -0.09835123713895788,
                        -0.28000000000000025,
                        0.09835123713895788,
                        0.367051813989846,
                        -0.4849742261192856),
                    new(
                        0.367051813989846,
                        0.09835123713895788,
                        0.2800000000000001,
                        -0.09835123713895788,
                        0.367051813989846,
                        -0.48497422611928565)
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

        services.AddSingleton<ILogger, ConsoleLogger>();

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