using System.Text.Json;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Preferences;

namespace Trollkarl.Storage.Autosaves;

/// <summary>
/// Autosaves the printout options in the browser's local storage, apart from the working copy, so they carry over to
/// every mystery.
/// </summary>
internal sealed class SavePrintoutOptions(LocalStorage localStorage)
    : IAutosave<PrintoutOptions>
{
    private const string Key = "trollkarl/printout-options";

    public async Task<RestoreResult<PrintoutOptions>> Restore()
        => await localStorage.Read(Key) switch
        {
            KnownStoredText autosaved => Read(autosaved.Text),
            NoStoredText => new Restored<PrintoutOptions>(PrintoutOptions.Default),
        };

    public Task Store(PrintoutOptions value)
        => localStorage.Write(Key, JsonSerializer.Serialize(value, PreferencesContext.Default.PrintoutOptions));

    private static RestoreResult<PrintoutOptions> Read(string text)
    {
        try
        {
            return JsonSerializer.Deserialize(text, PreferencesContext.Default.PrintoutOptions) is { } options
                ? new Restored<PrintoutOptions>(options)
                : new RestoreFailed();
        }
        catch (JsonException)
        {
            return new RestoreFailed();
        }
    }
}
