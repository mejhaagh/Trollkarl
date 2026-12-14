using System.Text.Json.Serialization;

namespace Trollkarl.Model.Storage;

[JsonSourceGenerationOptions(WriteIndented = true, Converters = [typeof(IdConverter<Clue>), typeof(IdConverter<Secret>)])]
[JsonSerializable(typeof(Document))]
internal sealed partial class StorageContext : JsonSerializerContext;
