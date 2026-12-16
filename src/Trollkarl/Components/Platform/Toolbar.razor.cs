using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A group of actions, such as buttons, with a spot at its start reserved for going back.
/// </summary>
public sealed partial class Toolbar
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Goes back to where the toolbar's view was entered from; without it, the back spot stays empty.
    /// </summary>
    [Parameter]
    public EventCallback OnBack { get; set; }

    private bool CanGoBack => OnBack.HasDelegate;
}
