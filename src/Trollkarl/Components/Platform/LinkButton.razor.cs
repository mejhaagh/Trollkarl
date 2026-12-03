using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

public partial class LinkButton
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public LinkState State { get; set; } = LinkState.Idle;

    [Parameter]
    public EventCallback OnClick { get; set; }

    private string CssClass => State == LinkState.Linked
            ? "link-button linked"
            : "link-button";

    private string AriaPressed => State == LinkState.Selected
            ? "true"
            : "false";
}
