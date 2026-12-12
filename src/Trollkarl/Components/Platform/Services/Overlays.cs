using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Shows and closes overlays: native <c>dialog</c> elements, which only the browser can show as modal.
/// </summary>
public sealed class Overlays(JsModuleFactory moduleFactory)
{
    private readonly JsModule _module = moduleFactory.Create("./js/overlays.js");

    internal Task Show(ElementReference overlay)
        => _module.InvokeAsync<object?>("show", overlay);

    internal Task Close(ElementReference overlay)
        => _module.InvokeAsync<object?>("close", overlay);
}
