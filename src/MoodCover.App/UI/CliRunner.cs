using MoodCover.App.UI;

namespace MoodCover.App.CLI;

public class CliRunner
{
    private readonly MoodCoverApplication _app;
    private readonly OptionsResolver _resolver;

    public CliRunner(MoodCoverApplication app, OptionsResolver resolver)
    {
        _app = app;
        _resolver = resolver;
    }

    public async Task<int> RunAsync(string[] args)
    {

    }
}
