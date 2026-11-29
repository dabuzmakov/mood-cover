using Microsoft.Extensions.DependencyInjection;
using MoodCover.App.CLI;
using MoodCover.App.DependencyInjection;
using System.Text;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var services = new ServiceCollection();
        services.AddMoodCover();

        using var provider = services.BuildServiceProvider();
        var ui = provider.GetRequiredService<CliRunner>();

        return await ui.RunAsync(args);
    }
}
