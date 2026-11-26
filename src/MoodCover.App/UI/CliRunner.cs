namespace MoodCover.App.CLI;

public class CliRunner
{
    private readonly MoodCoverApplication _app;

    public CliRunner(MoodCoverApplication app)
    {
        _app = app;
    }

    public async Task<int> RunAsync(string[] args)
    {

    }
}
