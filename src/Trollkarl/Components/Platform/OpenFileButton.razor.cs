using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A button that lets the user pick a file. The file input itself is hidden; clicking the label opens it.
/// </summary>
public sealed partial class OpenFileButton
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

    private async Task Open(InputFileChangeEventArgs change)
    {
        await using var content = change.File.OpenReadStream();
        await OnOpen.InvokeAsync(new OpenedFile(change.File.Name, content));
    }
}
