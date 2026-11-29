using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.App;
using MoodCover.App.DependencyInjection;
using MoodCover.Core.Fractal_Flame.Palettes;
using MoodCover.Core.Fractal_Flame.Variations;

namespace MoodCover.Tests.Support;

public class TestServiceProvider : IDisposable
{
    public ServiceProvider Services { get; }

    public NamedRegistry<IVariation> Variations { get; }
    public NamedRegistry<IPalette> Palettes { get; }
    public NamedRegistry<RenderPreset> Presets { get; }

    public TestServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddMoodCover();

        Services = services.BuildServiceProvider();

        Variations = Services.GetRequiredService<NamedRegistry<IVariation>>();
        Palettes = Services.GetRequiredService<NamedRegistry<IPalette>>();
        Presets = Services.GetRequiredService<NamedRegistry<RenderPreset>>();
    }

    public void Dispose()
    {
        Services.Dispose();
    }
}
