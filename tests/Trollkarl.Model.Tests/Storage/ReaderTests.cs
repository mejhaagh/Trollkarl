using System.Text.Json;
using System.Text.Json.Nodes;
using Trollkarl.Model.Storage;

namespace Trollkarl.Model.Tests.Storage;

internal sealed class ReaderTests
{
    [Test]
    public void ReadingKeepsEmptyValueOfMissingProperty()
    {
        var read = Read("""{ "Title": "The Drowned Mill" }""");

        Assert.That(read, Is.EqualTo(Mystery.Empty with { Title = "The Drowned Mill" }));
    }

    [Test]
    public void ReadingKeepsEmptyValueOfNullProperty()
    {
        var read = Read("""{ "Title": null }""");

        Assert.That(read, Is.EqualTo(Mystery.Empty));
    }

    [Test]
    public void ReadingDropsUnknownProperties()
    {
        var read = Read("""{ "Title": "The Drowned Mill", "Mood": "Grim" }""");

        Assert.That(read, Is.EqualTo(Mystery.Empty with { Title = "The Drowned Mill" }));
    }

    [Test]
    public void ReadingItemsReadsEachItemOntoEmptyValue()
    {
        var items = JsonNode.Parse("""[ { "IsCentral": true }, { "Text": "A torn net" } ]""")!.AsArray();

        var read = Reader.ReadItems(items, StorageContext.Default.Clue);

        Assert.That(read, Is.EqualTo([Clue.Empty with { IsCentral = true }, Clue.Empty with { Text = "A torn net" }]));
    }

    [Test]
    public void ReadingItemsFromNonListThrows()
    {
        var items = JsonNode.Parse("""{ "Text": "A torn net" }""");

        Assert.That(() => Reader.ReadItems(items, StorageContext.Default.Clue), Throws.InstanceOf<JsonException>());
    }

    [Test]
    public void ReadingEntriesReadsEachEntryOntoEmptyValueUnderItsId()
    {
        var entries = JsonNode.Parse("""{ "3": { "IsCentral": true }, "7": { "Text": "A torn net" } }""");

        var read = Reader.ReadEntries(entries, StorageContext.Default.Clue);

        Assert.That(read, Is.EqualTo(new Dictionary<Id<Clue>, Clue>
        {
            [new Id<Clue>(3)] = Clue.Empty with { IsCentral = true },
            [new Id<Clue>(7)] = Clue.Empty with { Text = "A torn net" },
        }));
    }

    [Test]
    public void ReadingEntriesFromNonObjectThrows()
    {
        var entries = JsonNode.Parse("""[ { "Text": "A torn net" } ]""");

        Assert.That(() => Reader.ReadEntries(entries, StorageContext.Default.Clue), Throws.InstanceOf<JsonException>());
    }

    [Test]
    public void ReadingEntryUnderKeyThatIsNotIdThrows()
    {
        var entries = JsonNode.Parse("""{ "first": { "Text": "A torn net" } }""");

        Assert.That(() => Reader.ReadEntries(entries, StorageContext.Default.Clue), Throws.InstanceOf<JsonException>());
    }

    private static Mystery Read(string json)
        => Reader.ReadItem(JsonNode.Parse(json), StorageContext.Default.Mystery);
}
