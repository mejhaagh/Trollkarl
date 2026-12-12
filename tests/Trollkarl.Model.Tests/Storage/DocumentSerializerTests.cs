using System.Text;
using System.Text.Json;
using Trollkarl.Model.Storage;

namespace Trollkarl.Model.Tests.Storage;

internal sealed class DocumentSerializerTests
{
    [Test]
    public async Task LoadingSavedDocumentRestoresIt()
    {
        var serializer = CreateSerializer();
        var document = new Document(
            new Mystery("The Drowned Mill", "A miller vanished.", "A letter from the mayor.", "Murder"),
            new CluesAndSecrets(
                [new Clue("Wet footprints", true), new Clue("A torn net", false)],
                [new Secret("The miller lives", true)],
                [new Link(new Id<Clue>(0), new Id<Secret>(0))]));
        using var file = new MemoryStream();

        await serializer.Save(document, file);
        file.Position = 0;
        var loaded = await serializer.Load(file);

        AssertDocument(loaded, document);
    }

    [Test]
    public async Task LoadingComponentMissingFromFileLeavesItEmpty()
    {
        var serializer = CreateSerializer();

        var loaded = await Load(serializer, """{ "Mystery": { "Title": "The Drowned Mill" } }""");

        Assert.That(loaded.CluesAndSecrets.Clues, Is.EqualTo(CluesAndSecrets.Empty.Clues));
    }

    [Test]
    public async Task LoadingDropsPropertiesUnknownToDocument()
    {
        var serializer = CreateSerializer();

        var loaded = await Load(serializer, """{ "Weather": "Rain", "Mystery": { "Title": "The Drowned Mill" } }""");

        Assert.That(loaded.Mystery, Is.EqualTo(Mystery.Empty with { Title = "The Drowned Mill" }));
    }

    [Test]
    public async Task LoadingListReplacesEmptyList()
    {
        var serializer = CreateSerializer();

        var loaded = await Load(serializer, """{ "CluesAndSecrets": { "Clues": [ { "Text": "Wet footprints", "IsCentral": true } ] } }""");

        Assert.That(loaded.CluesAndSecrets.Clues, Is.EqualTo([new Clue("Wet footprints", true)]));
    }

    [Test]
    public void LoadingTextThatIsNotJsonThrows()
    {
        var serializer = CreateSerializer();

        Assert.ThatAsync(() => Load(serializer, "not a mystery"), Throws.InstanceOf<JsonException>());
    }

    [Test]
    public void LoadingJsonThatIsNotObjectThrows()
    {
        var serializer = CreateSerializer();

        Assert.ThatAsync(() => Load(serializer, "[]"), Throws.InstanceOf<JsonException>());
    }

    private static DocumentSerializer CreateSerializer()
        => new();

    private static async Task<Document> Load(DocumentSerializer serializer, string json)
    {
        using var file = new MemoryStream(Encoding.UTF8.GetBytes(json));
        return await serializer.Load(file);
    }

    private static void AssertDocument(Document actual, Document expected)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(actual.Mystery, Is.EqualTo(expected.Mystery), "mystery");
            Assert.That(actual.CluesAndSecrets.Clues, Is.EqualTo(expected.CluesAndSecrets.Clues), "clues");
            Assert.That(actual.CluesAndSecrets.Secrets, Is.EqualTo(expected.CluesAndSecrets.Secrets), "secrets");
            Assert.That(actual.CluesAndSecrets.Links, Is.EquivalentTo(expected.CluesAndSecrets.Links), "links");
        }
    }
}
