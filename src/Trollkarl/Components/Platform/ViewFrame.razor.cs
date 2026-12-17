using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// The shape of every view: a toolbar that stays at the top of the page while its body scrolls underneath.
/// </summary>
public sealed partial class ViewFrame
{
    [Parameter, EditorRequired]
    public RenderFragment? Toolbar { get; set; }

    [Parameter, EditorRequired]
    public RenderFragment? Body { get; set; }
}
