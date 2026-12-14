using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A button that lets the user pick a file. The file input itself is hidden; clicking the label opens it.
/// </summary>
public sealed partial class OpenFileButton(Busy busy)
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// The file types the picker offers, such as <c>.txt</c>, as in the <c>accept</c> attribute of a file input.
    /// </summary>
    [Parameter, EditorRequired]
    public string Accept { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<OpenedFile> OnOpen { get; set; }

    private Task Open(InputFileChangeEventArgs change)
        => busy.Run(async () =>
        {
            await using var content = change.File.OpenReadStream();
            await OnOpen.InvokeAsync(new OpenedFile(change.File.Name, content));
        });
}
