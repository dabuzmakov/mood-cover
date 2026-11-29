using MoodCover.App.UI.Commands;
using MoodCover.App.App.Exceptions;
using System.CommandLine;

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
            Console.Error.WriteLine($"Ошибка ввода, {exception.Message}");
            return 1;
        }
        catch (OperationFailedException exception)
        {
            Console.Error.WriteLine($"Ошибка приложения, {exception.Message}");
            return 2;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Непредвиденная ошибка, {exception}");
            return 3;
        }
    }
}
