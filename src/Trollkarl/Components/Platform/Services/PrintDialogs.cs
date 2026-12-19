namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Opens the browser's print dialog for the page, which can also save it as a PDF.
/// </summary>
public sealed class PrintDialogs(JsModuleFactory moduleFactory)
{
    private readonly JsModule _module = moduleFactory.Create("./js/print-dialogs.js");

    internal Task Show()
        => _module.InvokeVoidAsync("show");
}
