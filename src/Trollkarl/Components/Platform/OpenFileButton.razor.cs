using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A button that lets the user pick a file. The file input itself is hidden; clicking the label opens it. When
/// confirmation is required, the user confirms first and the picker opens after that.
/// </summary>
public sealed partial class OpenFileButton(FilePickers filePickers, Busy busy)
{
    private InputFile _input = null!;
    private ConfirmationOverlay _confirmation = null!;

    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// The file types the picker offers, such as <c>.txt</c>, as in the <c>accept</c> attribute of a file input.
    /// </summary>
    [Parameter, EditorRequired]
    public string Accept { get; set; } = string.Empty;

    [Parameter]
    public bool IsConfirmationRequired { get; set; }

    [Parameter]
    public string ConfirmationTitle { get; set; } = string.Empty;

    [Parameter]
    public string ConfirmationMessage { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<OpenedFile> OnOpen { get; set; }

    private Task ConfirmOpening()
        => IsConfirmationRequired
            ? _confirmation.Open()
            : Task.CompletedTask;

    private Task ShowPicker()
        => filePickers.Show(_input.Element!.Value);

    private Task Open(InputFileChangeEventArgs change)
        => busy.Run(async () =>
        {
            await using var content = change.File.OpenReadStream();
            await OnOpen.InvokeAsync(new OpenedFile(change.File.Name, content));
        });
}
