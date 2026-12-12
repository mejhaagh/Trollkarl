using Microsoft.JSInterop;

namespace Trollkarl.Components.Platform.Services;

/// <summary>
/// Lets the browser download content as a file, into the user's download folder.
/// </summary>
public sealed class Downloads(JsModuleFactory moduleFactory)
{
    private readonly JsModule _module = moduleFactory.Create("./js/downloads.js");

    internal async Task Download(string fileName, Stream content)
    {
        using var reference = new DotNetStreamReference(content, leaveOpen: true);
        await _module.InvokeAsync<object?>("download", fileName, reference);
    }
}
