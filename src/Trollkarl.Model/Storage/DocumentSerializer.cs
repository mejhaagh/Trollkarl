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
    private readonly StorageContext _storageContext = StorageContext.Default;

    public Task Save(Document document, Stream target)
        => JsonSerializer.SerializeAsync(target, document, _storageContext.Document);

    public async Task<Document> Load(Stream source)
        => await JsonNode.ParseAsync(source) switch
        {
            JsonObject loaded => loaded.Aggregate(Document.Empty, ReadDocument),
            _ => throw new JsonException("A document must be a JSON object."),
        };

    private Document ReadDocument(Document document, KeyValuePair<string, JsonNode?> property)
        => property switch
        {
            (nameof(Document.Mystery), JsonObject mystery) => document with
            {
                Mystery = ReadItem(mystery, _storageContext.Mystery)
            },
            (nameof(Document.CluesAndSecrets), JsonObject cluesAndSecrets) => document with
            {
                CluesAndSecrets = cluesAndSecrets.Aggregate(document.CluesAndSecrets, ReadCluesAndSecrets)
            },
            _ => document,
        };

    private CluesAndSecrets ReadCluesAndSecrets(CluesAndSecrets cluesAndSecrets, KeyValuePair<string, JsonNode?> property)
        => property switch
        {
            (nameof(CluesAndSecrets.Clues), JsonArray clues) => cluesAndSecrets with
            {
                Clues = ReadItems(clues, _storageContext.Clue)
            },
            (nameof(CluesAndSecrets.Secrets), JsonArray secrets) => cluesAndSecrets with
            {
                Secrets = ReadItems(secrets, _storageContext.Secret)
            },
            (nameof(CluesAndSecrets.Links), JsonArray links) => cluesAndSecrets with
            {
                Links = [.. ReadItems(links, _storageContext.Link)]
            },
            _ => cluesAndSecrets,
        };
}
