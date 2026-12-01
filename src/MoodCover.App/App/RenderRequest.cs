using MoodCover.Core.Options;

namespace MoodCover.App.App;

public record RenderRequest(FractalFlameOptions Options, string Path, int BatchCount);
