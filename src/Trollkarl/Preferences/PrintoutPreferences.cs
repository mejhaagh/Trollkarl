using Microsoft.JSInterop;
using System.Reactive.Subjects;
using System.Text.Json;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Preferences;

/// <summary>
/// The printout options, shared by the views that need them and kept in the browser's local storage, so they carry
/// over to every mystery and every session. When the storage fails, the options still work but aren't kept.
/// </summary>
public sealed class PrintoutPreferences(LocalStorage localStorage) : IDisposable
{
    private const string Key = "trollkarl/printout-options";

    private readonly BehaviorSubject<PrintoutOptions> _options = new(PrintoutOptions.Default);

    /// <summary>
    /// The options, starting with the current ones when subscribing.
    /// </summary>
    public IObservable<PrintoutOptions> Options => _options;

    /// <summary>
    /// Replaces the options with the stored ones, or with the defaults when none are stored or they can't be read.
    /// </summary>
    public async Task Restore()
        => _options.OnNext(await Read());

    public async Task Change(PrintoutOptions value)
    {
        _options.OnNext(value);
        await Write(value);
    }

    public void Dispose()
        => _options.Dispose();

    private async Task<PrintoutOptions> Read()
    {
        try
        {
            return await localStorage.Read(Key) switch
            {
                KnownStoredText stored => JsonSerializer.Deserialize(stored.Text, PreferencesContext.Default.PrintoutOptions)
                    ?? PrintoutOptions.Default,
                NoStoredText => PrintoutOptions.Default,
            };
        }
        catch (Exception exception) when (exception is JSException or JsonException)
        {
            return PrintoutOptions.Default;
        }
    }

    private async Task Write(PrintoutOptions options)
    {
        try
        {
            await localStorage.Write(Key, JsonSerializer.Serialize(options, PreferencesContext.Default.PrintoutOptions));
        }
        catch (JSException)
        {
            // the failed call is already logged
        }
    }
}
