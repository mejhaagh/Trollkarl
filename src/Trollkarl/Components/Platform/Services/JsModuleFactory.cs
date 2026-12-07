using Microsoft.JSInterop;

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Imports the app's JavaScript modules.
/// </summary>
public sealed class JsModuleFactory(IJSRuntime jsRuntime, ILogger<JsModuleFactory> logger)
{
    /// <summary>
    /// Starts importing the module at a path relative to the app's base URL.
    /// </summary>
    internal JsModule Create(string modulePath)
        => new(modulePath, Import(modulePath), logger);

#pragma warning disable BL0016 // guarded by the try/catch in JsModule.InvokeAsync, which awaits the import
    private Task<IJSObjectReference> Import(string modulePath)
        => jsRuntime
            .InvokeAsync<IJSObjectReference>("import", modulePath)
            .AsTask();
#pragma warning restore BL0016
}
