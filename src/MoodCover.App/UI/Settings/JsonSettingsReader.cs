using System.Text.Json;

namespace MoodCover.App.UI.Settings;

public class JsonSettingsReader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<RenderSettings> ReadAsync(string? path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        await using var stream = File.OpenRead(path);

        return await JsonSerializer.DeserializeAsync<RenderSettings>(
            stream,
            JsonOptions)
            ?? throw new JsonException(
                "Конфигурация должна содержать JSON-объект.");
    }
}
