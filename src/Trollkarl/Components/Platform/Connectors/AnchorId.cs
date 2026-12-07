using System.Text.Json;
using System.Text.Json.Serialization;

namespace Trollkarl.Components.Platform.Connectors;

/// <summary>
/// The HTML id of an element that a connection is attached to.
/// </summary>
[JsonConverter(typeof(AnchorIdConverter))]
public readonly record struct AnchorId(string Value)
{
    public override string ToString()
        => Value;
}

/// <summary>
/// Writes an <see cref="AnchorId"/> as a plain string, also when it is a dictionary key, so the browser sees element ids.
/// </summary>
internal sealed class AnchorIdConverter : JsonConverter<AnchorId>
{
    public override AnchorId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => new(reader.GetString()!);

    public override void Write(Utf8JsonWriter writer, AnchorId value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.Value);

    public override AnchorId ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => new(reader.GetString()!);

    public override void WriteAsPropertyName(Utf8JsonWriter writer, AnchorId value, JsonSerializerOptions options)
        => writer.WritePropertyName(value.Value);
}
