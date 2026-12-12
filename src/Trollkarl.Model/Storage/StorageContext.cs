using System.Text.Json.Serialization;

namespace Trollkarl.Model.Storage;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(Document))]
internal sealed partial class StorageContext : JsonSerializerContext;
