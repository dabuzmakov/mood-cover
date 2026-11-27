using MoodCover.App.UI.Commands;

namespace MoodCover.App.CLI;

public class CliRunner
{
    private readonly RenderCommand _renderCommand;
    private readonly BenchmarkCommand _benchmarkCommand;

    public CliRunner(RenderCommand renderCommand, BenchmarkCommand benchmarkCommand)
    {
        _renderCommand = renderCommand;
        _benchmarkCommand = benchmarkCommand;
    }

    public Task<int> RunAsync(string[] args)
    {
        var root = _renderCommand.Create();
        var benchmark = _benchmarkCommand.Create();

        root.Subcommands.Add(benchmark);
        return root.Parse(args).InvokeAsync();
    }
}
