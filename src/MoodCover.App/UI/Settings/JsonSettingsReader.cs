using System.Text.Json;
using MoodCover.App.Exceptions;

namespace MoodCover.App.UI.Settings;

public class JsonSettingsReader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<RenderSettings> ReadAsync(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new UserInputException("Укажите путь к файлу конфигурации --config.");
        }

        string fullPath;

        try
        {
            fullPath = Path.GetFullPath(path);
        }
        catch (Exception exception) when (
            exception is ArgumentException or
            NotSupportedException or
            PathTooLongException)
        {
            throw new UserInputException(
                $"Некорректный путь к файлу конфигурации {path}.", exception);
        }

        try
        {
            await using var stream = File.OpenRead(fullPath);

            return await JsonSerializer.DeserializeAsync<RenderSettings>(
                stream,
                JsonOptions)
                ?? throw new UserInputException(
                    $"Файл конфигурации {fullPath} должен содержать JSON-объект.");
        }
        catch (JsonException exception)
        {
            var line = exception.LineNumber is long lineNumber
                ? $" Строка: {lineNumber + 1}."
                : string.Empty;
            var field = string.IsNullOrEmpty(exception.Path)
                ? string.Empty
                : $" Поле: {exception.Path}.";

            throw new UserInputException(
                $"Некорректный JSON в файле конфигурации {fullPath}.{line}{field}",
                exception);
        }
        catch (FileNotFoundException exception)
        {
            throw new OperationFailedException(
                $"Файл конфигурации {fullPath} не найден.", exception);
        }
        catch (DirectoryNotFoundException exception)
        {
            throw new OperationFailedException(
                $"Каталог файла конфигурации {fullPath} не найден.", exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new OperationFailedException(
                $"Нет доступа к файлу конфигурации {fullPath}. " +
                "Проверьте права доступа и убедитесь, что путь указывает на файл.", exception);
        }
        catch (IOException exception)
        {
            throw new OperationFailedException(
                $"Не удалось прочитать файл конфигурации {fullPath}. " +
                "Проверьте путь к файлу и убедитесь, что он доступен для чтения и не занят другим процессом.", exception);
        }
    }
}
