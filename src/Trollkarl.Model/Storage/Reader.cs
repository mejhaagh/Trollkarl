using System.Collections.Immutable;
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

    private static JsonNode? Merge(JsonNode? empty, JsonNode? loaded)
        => (empty, loaded) switch
        {
            (_, null) => empty?.DeepClone(),
            (JsonObject emptyObject, JsonObject loadedObject) => new JsonObject(emptyObject.Select(property
                => KeyValuePair.Create(property.Key, Merge(property.Value, loadedObject[property.Key])))),
            _ => loaded.DeepClone(),
        };
}
