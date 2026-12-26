namespace CalculatorTools.Core;

public sealed record HistoryEntry(string Expression, string Result, DateTimeOffset Timestamp);

public interface IHistoryStore
{
    IReadOnlyList<HistoryEntry> Load();

    /// <returns><see langword="false"/> when the entries could not be saved.</returns>
    bool Save(IReadOnlyList<HistoryEntry> entries);
}

/// <summary>The most recent calculations, newest first.</summary>
public sealed class CalculationHistory
{
    public const int Capacity = 50;

    private readonly IHistoryStore _store;
    private readonly List<HistoryEntry> _entries;

    public CalculationHistory(IHistoryStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _store = store;
        _entries = [.. store.Load().Take(Capacity)];
    }

    public IReadOnlyList<HistoryEntry> Entries => _entries;

    public bool Add(HistoryEntry entry)
    {
        _entries.Insert(0, entry);
        if (_entries.Count > Capacity)
            _entries.RemoveAt(Capacity);

        return _store.Save(_entries);
    }

    public bool Clear()
    {
        _entries.Clear();
        return _store.Save(_entries);
    }
}
