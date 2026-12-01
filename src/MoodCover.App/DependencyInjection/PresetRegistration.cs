using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.App;
using MoodCover.App.UI;

namespace MoodCover.App.DependencyInjection;

public static class PresetRegistration
{
    public static IServiceCollection AddPresets(this IServiceCollection services)
    {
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
                Palette = "aggressive",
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

        services.AddSingleton(sp => new NamedRegistry<RenderPreset>(
            sp.GetServices<RenderPreset>(),
            preset => preset.Name));

        return services;
    }
}
