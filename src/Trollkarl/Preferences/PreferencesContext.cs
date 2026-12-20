using System.Text.Json.Serialization;

namespace Trollkarl.Preferences;

[JsonSerializable(typeof(PrintoutOptions))]
internal sealed partial class PreferencesContext : JsonSerializerContext;
