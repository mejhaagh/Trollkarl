using System.Text.Json;
using System.Text.Json.Nodes;
using static Trollkarl.Model.Storage.Reader;

namespace Trollkarl.Model.Storage;

/// <summary>
/// Saves documents as JSON and loads them leniently, starting from the empty document: components the JSON lacks
/// stay empty, and properties the document doesn't have are dropped.
/// </summary>
public sealed class DocumentSerializer : IDocumentSerializer
{
    private const string InvalidFile = "The file is not a valid mystery.";

    private readonly StorageContext _storageContext = StorageContext.Default;

    public Task Save(Document document, Stream target)
        => JsonSerializer.SerializeAsync(target, document, _storageContext.Document);

    public async Task<LoadResult> Load(Stream source)
    {
        try
        {
            return await JsonNode.ParseAsync(source) switch
            {
                JsonObject loaded => new Loaded(loaded.Aggregate(Document.Empty, ReadDocument)),
                _ => new Failed(InvalidFile),
            };
        }
        catch (JsonException)
        {
            return new Failed(InvalidFile);
        }
    }

    private Document ReadDocument(Document document, KeyValuePair<string, JsonNode?> property)
        => property switch
        {
            (nameof(Document.Mystery), var mystery) => document with
            {
                Mystery = ReadItem(mystery, _storageContext.Mystery)
            },
            (nameof(Document.CluesAndSecrets), JsonObject cluesAndSecrets) => document with
            {
                CluesAndSecrets = cluesAndSecrets
                    .Aggregate(document.CluesAndSecrets, ReadCluesAndSecrets)
                    .WhereLinksValid()
            },
            (nameof(Document.CluesAndSecrets), _) => throw new JsonException("Clues and secrets must be an object."),
            _ => document,
        };

    private CluesAndSecrets ReadCluesAndSecrets(CluesAndSecrets cluesAndSecrets, KeyValuePair<string, JsonNode?> property)
        => property switch
        {
            (nameof(CluesAndSecrets.Clues), var clues) => cluesAndSecrets with
            {
                Clues = ReadEntries(clues, _storageContext.Clue)
            },
            (nameof(CluesAndSecrets.Secrets), var secrets) => cluesAndSecrets with
            {
                Secrets = ReadEntries(secrets, _storageContext.Secret)
            },
            (nameof(CluesAndSecrets.Links), var links) => cluesAndSecrets with
            {
                Links = [.. ReadItems(links, _storageContext.Link)]
            },
            _ => cluesAndSecrets,
        };
}
