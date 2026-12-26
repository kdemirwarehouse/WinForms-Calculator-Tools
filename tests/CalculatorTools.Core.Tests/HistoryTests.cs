using CalculatorTools.Core;

namespace CalculatorTools.Core.Tests;

public sealed class HistoryTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("calculator-tests-").FullName;

    private string FilePath => Path.Combine(_directory, "history.json");

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public void Add_PersistsNewestFirst()
    {
        var history = new CalculationHistory(new JsonHistoryStore(FilePath));
        history.Add(Entry("1"));
        history.Add(Entry("2"));

        var reloaded = new CalculationHistory(new JsonHistoryStore(FilePath));

        Assert.Equal(["2", "1"], reloaded.Entries.Select(e => e.Result));
    }

    [Fact]
    public void Add_BeyondCapacity_DropsOldest()
    {
        var history = new CalculationHistory(new JsonHistoryStore(FilePath));
        for (var i = 0; i <= CalculationHistory.Capacity; i++)
            history.Add(Entry($"{i}"));

        Assert.Equal(CalculationHistory.Capacity, history.Entries.Count);
        Assert.Equal("1", history.Entries[^1].Result);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("[null, {}]")]
    public void Load_DamagedFile_StartsEmpty(string content)
    {
        File.WriteAllText(FilePath, content);

        Assert.Empty(new JsonHistoryStore(FilePath).Load());
    }

    [Fact]
    public void Save_UnwritablePath_ReturnsFalse()
    {
        Directory.CreateDirectory(FilePath);

        Assert.False(new JsonHistoryStore(FilePath).Save([Entry("1")]));
    }

    private static HistoryEntry Entry(string result) => new("x", result, DateTimeOffset.UnixEpoch);
}
