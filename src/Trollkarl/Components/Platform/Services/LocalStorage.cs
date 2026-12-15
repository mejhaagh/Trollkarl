using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Keeps text in the browser's local storage, which survives reloads. Every project site of a GitHub Pages account
/// shares one local storage, so keys must be specific to the app.
/// </summary>
public sealed class LocalStorage(JsModuleFactory moduleFactory)
{
    private readonly JsModule _module = moduleFactory.Create("./js/local-storage.js");

    internal async Task<StoredText> Read(string key)
        => await _module.InvokeAsync<string?>("read", key) switch
        {
            { } text => new KnownStoredText(text),
            null => new NoStoredText(),
        };

    internal Task Write(string key, string value)
        => _module.InvokeVoidAsync("write", key, value);

    internal Task Remove(string key)
        => _module.InvokeVoidAsync("remove", key);
}
