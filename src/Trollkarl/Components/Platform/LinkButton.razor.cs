using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform;

public partial class LinkButton
{
    [Parameter, EditorRequired]
    public AnchorId Id { get; set; }

    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public LinkState State { get; set; } = LinkState.Idle;

    [Parameter]
    public EventCallback OnClick { get; set; }

    private CssClass CssClass => State == LinkState.Linked
            ? CssClass.LinkButton.With(CssClass.Linked)
            : CssClass.LinkButton;

    private string AriaPressed => State == LinkState.Selected
            ? "true"
            : "false";
}

internal static class LinkButtonCssClasses
{
    extension(CssClass)
    {
        public static CssClass LinkButton => new("link-button");
    }
}
