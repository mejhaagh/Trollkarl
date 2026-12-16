using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A button that, when confirmation is required, lets the user confirm before the click takes effect.
/// </summary>
public sealed partial class ConfirmingButton
{
    private ConfirmationOverlay _confirmation = null!;

    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public bool IsConfirmationRequired { get; set; }

    [Parameter]
    public string ConfirmationTitle { get; set; } = string.Empty;

    [Parameter]
    public string ConfirmationMessage { get; set; } = string.Empty;

    [Parameter]
    public bool IsEnabled { get; set; } = true;

    [Parameter]
    public EventCallback OnClick { get; set; }

    private Task Click()
        => IsConfirmationRequired
            ? _confirmation.Open()
            : OnClick.InvokeAsync();
}
