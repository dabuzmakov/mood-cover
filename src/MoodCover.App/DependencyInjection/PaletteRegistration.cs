using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.App;
using MoodCover.Core.Fractal_Flame.Palettes;

namespace MoodCover.App.DependencyInjection;

public static class PaletteRegistration
{
    public static IServiceCollection AddPalettes(this IServiceCollection services)
    {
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
            new GradientPalette("aggressive",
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

        services.AddSingleton(sp => new NamedRegistry<IPalette>(
            sp.GetServices<IPalette>(),
            palette => palette.Name));

        return services;
    }
}
