using MoodCover.App.UI.Commands;
using MoodCover.App.Logging;
using System.CommandLine;
using MoodCover.App.Exceptions;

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

            var parseResult = root.Parse(args);

            if (parseResult.CommandResult.Command == benchmark && args[0] != benchmark.Name)
            {
                throw new UserInputException(
                    "Подкоманда benchmark должна идти сразу после mood-cover. " +
                    "Передавайте параметры после подкоманды.");
            }

            return await parseResult.InvokeAsync(
                new InvocationConfiguration
                {
                    EnableDefaultExceptionHandler = false,
                    Error = Console.Error
                });
        }
        catch (UserInputException exception)
        {
            _logger.LogError($"Ошибка ввода: {exception.Message}");
            return 1;
        }
        catch (OperationFailedException exception)
        {
            _logger.LogError($"Ошибка: {exception.Message}");
            return 2;
        }
        catch (Exception exception)
        {
            _logger.LogError($"Непредвиденная ошибка: {exception}");
            return 3;
        }
    }
}
