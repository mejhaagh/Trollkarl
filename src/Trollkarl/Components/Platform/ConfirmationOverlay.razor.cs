using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A modal overlay that asks the user to confirm before something happens, or to cancel it.
/// </summary>
public sealed partial class ConfirmationOverlay
{
    private Overlay _overlay = null!;

    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Message { get; set; } = string.Empty;

    [Parameter]
    public EventCallback OnConfirm { get; set; }

    public Task Open()
        => _overlay.Show();

    private async Task Confirm()
    {
        await _overlay.Close();
        await OnConfirm.InvokeAsync();
    }

    private Task Cancel()
        => _overlay.Close();
}
