using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Trollkarl.Model.Storage;

/// <summary>
/// Writes an <see cref="Id{T}"/> as a plain number, also when it is a dictionary key.
/// </summary>
internal sealed class IdConverter<T> : JsonConverter<Id<T>>
{
    public override Id<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => new(reader.GetInt32());

    public override void Write(Utf8JsonWriter writer, Id<T> id, JsonSerializerOptions options)
        => writer.WriteNumberValue(id.Value);

    public override void WriteAsPropertyName(Utf8JsonWriter writer, Id<T> id, JsonSerializerOptions options)
        => writer.WritePropertyName(id.Value.ToString(CultureInfo.InvariantCulture));
}
