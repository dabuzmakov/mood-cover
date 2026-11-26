using MoodCover.Core.Fractal_Flame;
using MoodCover.Core.Fractal_Flame.Palettes;
using MoodCover.Core.Fractal_Flame.Variations;
using MoodCover.Core.Registry;
using MoodCover.Core.Render;

namespace MoodCover.App;

public class MoodCoverApplication
{
    public NamedRegistry<IVariation> Variations { get; }
    public NamedRegistry<IPalette> Palettes { get; }
    public FractalFlameRenderer Renderer { get; }
    public PngImageSaver Saver { get; }

    public MoodCoverApplication(
        NamedRegistry<IVariation> variations,
        NamedRegistry<IPalette> palettes,
        FractalFlameRenderer renderer,
        PngImageSaver saver)
    {
        Variations = variations;
        Palettes = palettes;
        Renderer = renderer;
        Saver = saver;
    }
}
