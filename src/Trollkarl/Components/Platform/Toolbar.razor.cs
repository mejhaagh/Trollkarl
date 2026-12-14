using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A group of actions, such as buttons.
/// </summary>
public sealed partial class Toolbar
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public RenderFragment? ChildContent { get; set; }
}
