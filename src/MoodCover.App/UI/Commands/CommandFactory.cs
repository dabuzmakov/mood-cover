using System.CommandLine;

namespace MoodCover.App.UI.Commands;

public abstract class CommandFactory<TCommand>
    where TCommand : Command
{
    protected abstract TCommand CreateCommand();

    protected abstract IEnumerable<Option> CreateOptions();

    protected abstract Task<int> ExecuteAsync(
        ParseResult result,
        CancellationToken cancellationToken);

    public TCommand Create()
    {
        var command = CreateCommand();

        foreach (var option in CreateOptions())
        {
            command.Options.Add(option);
        }

        command.SetAction(ExecuteAsync);

        return command;
    }
}