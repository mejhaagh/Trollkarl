using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// Content stacked under a toolbar that stays at the top of the page while scrolling.
/// </summary>
public sealed partial class ToolbarFrame
{
    [Parameter, EditorRequired]
    public RenderFragment? Header { get; set; }

    [Parameter, EditorRequired]
    public RenderFragment? ChildContent { get; set; }
}
