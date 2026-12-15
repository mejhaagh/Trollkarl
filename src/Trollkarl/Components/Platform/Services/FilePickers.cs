using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Opens the browser's file picker of a file input, as if the user clicked it. Only allowed while handling a user
/// action, such as a click.
/// </summary>
public sealed class FilePickers(JsModuleFactory moduleFactory)
{
    private readonly JsModule _module = moduleFactory.Create("./js/file-pickers.js");

    internal Task Show(ElementReference input)
        => _module.InvokeVoidAsync("show", input);
}
