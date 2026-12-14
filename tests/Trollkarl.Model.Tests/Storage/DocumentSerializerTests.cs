using System.Collections.Immutable;
using System.Text;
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
                ImmutableDictionary<Id<Clue>, Clue>.Empty
                    .Add(new Id<Clue>(0), new Clue("Wet footprints", true))
                    .Add(new Id<Clue>(1), new Clue("A torn net", false)),
                ImmutableDictionary<Id<Secret>, Secret>.Empty
                    .Add(new Id<Secret>(0), new Secret("The miller lives", true)),
                [new Link(new Id<Clue>(0), new Id<Secret>(0))]));
        using var file = new MemoryStream();

        await serializer.Save(document, file);
        file.Position = 0;
        var loaded = DocumentOf(await serializer.Load(file));

        AssertDocument(loaded, document);
    }

    [Test]
    public async Task LoadingComponentMissingFromFileLeavesItEmpty()
    {
        var serializer = CreateSerializer();

        var loaded = DocumentOf(await Load(serializer, """{ "Mystery": { "Title": "The Drowned Mill" } }"""));

        Assert.That(loaded.CluesAndSecrets.Clues, Is.EqualTo(CluesAndSecrets.Empty.Clues));
    }

    [Test]
    public async Task LoadingDropsPropertiesUnknownToDocument()
    {
        var serializer = CreateSerializer();

        var loaded = DocumentOf(await Load(serializer, """{ "Weather": "Rain", "Mystery": { "Title": "The Drowned Mill" } }"""));

        Assert.That(loaded.Mystery, Is.EqualTo(Mystery.Empty with { Title = "The Drowned Mill" }));
    }

    [Test]
    public async Task LoadingEntriesReplacesEmptyEntries()
    {
        var serializer = CreateSerializer();

        var loaded = DocumentOf(await Load(serializer, """{ "CluesAndSecrets": { "Clues": { "4": { "Text": "Wet footprints", "IsCentral": true } } } }"""));

        Assert.That(loaded.CluesAndSecrets.Clues, Is.EqualTo(new Dictionary<Id<Clue>, Clue>
        {
            [new Id<Clue>(4)] = new Clue("Wet footprints", true),
        }));
    }

    [Test]
    public async Task LoadingDropsLinksToEntriesMissingFromFile()
    {
        var serializer = CreateSerializer();
        const string json = """
            {
                "CluesAndSecrets": {
                    "Links": [ { "ClueId": 1, "SecretId": 0 } ],
                    "Clues": { "0": { "Text": "Wet footprints" } }
                }
            }
            """;

        var loaded = DocumentOf(await Load(serializer, json));

        Assert.That(loaded.CluesAndSecrets.Links, Is.Empty);
    }

    [Test]
    public async Task LoadingTextThatIsNotJsonFails()
    {
        var serializer = CreateSerializer();

        var result = await Load(serializer, "not a mystery");

        Assert.That(IsFailed(result), Is.True);
    }

    [Test]
    public async Task LoadingJsonThatIsNotObjectFails()
    {
        var serializer = CreateSerializer();

        var result = await Load(serializer, "[]");

        Assert.That(IsFailed(result), Is.True);
    }

    [Test]
    public async Task LoadingComponentWithWrongShapeFails()
    {
        var serializer = CreateSerializer();

        var result = await Load(serializer, """{ "Mystery": "The Drowned Mill" }""");

        Assert.That(IsFailed(result), Is.True);
    }

    [Test]
    public async Task LoadingEntriesThatAreNotObjectFails()
    {
        var serializer = CreateSerializer();

        var result = await Load(serializer, """{ "CluesAndSecrets": { "Clues": [ { "Text": "Wet footprints" } ] } }""");

        Assert.That(IsFailed(result), Is.True);
    }

    [Test]
    public async Task LoadingFieldWithWrongShapeFails()
    {
        var serializer = CreateSerializer();

        var result = await Load(serializer, """{ "Mystery": { "Title": 5 } }""");

        Assert.That(IsFailed(result), Is.True);
    }

    private static DocumentSerializer CreateSerializer()
        => new();

    private static async Task<LoadResult> Load(DocumentSerializer serializer, string json)
    {
        using var file = new MemoryStream(Encoding.UTF8.GetBytes(json));
        return await serializer.Load(file);
    }

    private static Document DocumentOf(LoadResult result)
        => result switch
        {
            Loaded loaded => loaded.Document,
            Failed failed => throw new AssertionException(failed.Reason),
        };

    private static bool IsFailed(LoadResult result)
        => result is Failed;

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
