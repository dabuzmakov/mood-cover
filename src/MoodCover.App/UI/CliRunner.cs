using MoodCover.App.UI.Commands;
using MoodCover.App.App.Exceptions;
using MoodCover.App.Logging;
using System.CommandLine;

namespace MoodCover.App.CLI;

public class CliRunner
{
    private readonly RenderCommand _renderCommand;
    private readonly BenchmarkCommand _benchmarkCommand;
    private readonly ILogger _logger;

    public CliRunner(
        RenderCommand renderCommand,
        BenchmarkCommand benchmarkCommand,
        ILogger logger)
    {
        _renderCommand = renderCommand;
        _benchmarkCommand = benchmarkCommand;
        _logger = logger;
    }

    public async Task<int> RunAsync(string[] args)
    {
        try
        {
            var root = _renderCommand.Create();
            var benchmark = _benchmarkCommand.Create();

            root.Subcommands.Add(benchmark);

            return await root.Parse(args).InvokeAsync(
                new InvocationConfiguration
                {
                    EnableDefaultExceptionHandler = false,
                    Error = Console.Error
                });
        }
        catch (UserInputException exception)
        {
            _logger.LogError($"Ошибка ввода, {exception.Message}");
            return 1;
        }
        catch (OperationFailedException exception)
        {
            _logger.LogError($"Ошибка приложения, {exception.Message}");
            return 2;
        }
        catch (Exception exception)
        {
            _logger.LogError($"Непредвиденная ошибка, {exception}");
            return 3;
        }
    }
}
