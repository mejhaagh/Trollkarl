using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A button that triggers an action, such as one in a toolbar.
/// </summary>
public abstract class ActionButton : ComponentBase
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public bool IsEnabled { get; set; } = true;
}
