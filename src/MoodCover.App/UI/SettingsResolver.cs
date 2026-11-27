using MoodCover.App.App;

namespace MoodCover.App.UI;

public class SettingsResolver
{
    public async Task<RenderRequest> ResolveRenderAsync(
        string? configPath,
        RenderSettings settingsFromCli)
    {
        throw new NotImplementedException();
    }

    public async Task<BenchmarkRequest> ResolveBenchmarkAsync(
        string? configPath,
        RenderSettings settingsFromCli,
        int[] threadCounts,
        string reportPath)
    {
        throw new NotImplementedException();
    }
}
