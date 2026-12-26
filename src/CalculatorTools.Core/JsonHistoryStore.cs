using System.Text.Json;

namespace CalculatorTools.Core;

/// <summary>Keeps history in a JSON file. A missing or damaged file never stops the app.</summary>
public sealed class JsonHistoryStore(string path) : IHistoryStore
{
    public static JsonHistoryStore ForApplication(string applicationKey) => new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CalculatorTools",
        $"{applicationKey}-history.json"));

    public IReadOnlyList<HistoryEntry> Load()
    {
        try
        {
            if (!File.Exists(path))
                return [];

            var entries = JsonSerializer.Deserialize<List<HistoryEntry?>>(File.ReadAllText(path)) ?? [];
            return [.. entries.OfType<HistoryEntry>().Where(e => e.Expression is not null && e.Result is not null)];
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return [];
        }
    }

    public bool Save(IReadOnlyList<HistoryEntry> entries)
    {
        try
        {
            var directory = Path.GetDirectoryName(Path.GetFullPath(path))!;
            Directory.CreateDirectory(directory);

            // Write to a temporary file first so an interrupted save keeps the old history.
            var temporary = path + ".tmp";
            File.WriteAllText(temporary, JsonSerializer.Serialize(entries));
            File.Move(temporary, path, overwrite: true);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
