using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace Trollkarl.Model.Storage;

/// <summary>
/// Reads JSON onto an empty value: values the JSON lacks or sets to null keep their empty value, and properties the
/// type doesn't have are dropped.
/// </summary>
internal static class Reader
{
    public static T ReadItem<T>(JsonNode? loaded, JsonTypeInfo<T> typeInfo)
        where T : IFillable<T>
        => Merge(JsonSerializer.SerializeToNode(T.Empty, typeInfo), loaded)
            .Deserialize(typeInfo)!;

    /// <exception cref="JsonException">The items are not a JSON list.</exception>
    public static ImmutableList<T> ReadItems<T>(JsonNode? items, JsonTypeInfo<T> typeInfo)
        where T : IFillable<T>
        => items switch
        {
            JsonArray list => [.. list.Select(item => ReadItem(item, typeInfo))],
            _ => throw new JsonException("Items must be a JSON list."),
        };

    /// <exception cref="JsonException">The entries are not a JSON object keyed by id.</exception>
    public static ImmutableDictionary<Id<T>, T> ReadEntries<T>(JsonNode? entries, JsonTypeInfo<T> typeInfo)
        where T : IFillable<T>
        => entries switch
        {
            JsonObject entriesById => entriesById.ToImmutableDictionary(
                entry => ReadId<T>(entry.Key),
                entry => ReadItem(entry.Value, typeInfo)),
            _ => throw new JsonException("Entries must be a JSON object."),
        };

    private static JsonNode? Merge(JsonNode? empty, JsonNode? loaded)
        => (empty, loaded) switch
        {
            (_, null) => empty?.DeepClone(),
            (JsonObject emptyObject, JsonObject loadedObject) => new JsonObject(emptyObject.Select(property
                => KeyValuePair.Create(property.Key, Merge(property.Value, loadedObject[property.Key])))),
            _ => loaded.DeepClone(),
        };

    private static Id<T> ReadId<T>(string key)
        => int.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out var value)
            ? new Id<T>(value)
            : throw new JsonException($"'{key}' is not an id.");
}
