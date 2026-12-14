using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform;

/// <summary>
/// An entry of text with a check box, and a link button on one side to connect it to entries elsewhere.
/// </summary>
public sealed partial class LinkableEntry
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string CheckLabel { get; set; } = string.Empty;

    [Parameter]
    public string Text { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<string> TextChanged { get; set; }

    [Parameter]
    public bool IsChecked { get; set; }

    [Parameter]
    public EventCallback<bool> IsCheckedChanged { get; set; }

    [Parameter, EditorRequired]
    public AnchorId LinkId { get; set; }

    [Parameter, EditorRequired]
    public string LinkLabel { get; set; } = string.Empty;

    [Parameter]
    public LinkState LinkState { get; set; } = LinkState.Idle;

    [Parameter]
    public EventCallback OnLinkClick { get; set; }

    [Parameter, EditorRequired]
    public LinkSide LinkSide { get; set; }

    private bool IsLinkAtStart => LinkSide == LinkSide.Start;

    private bool IsLinkAtEnd => LinkSide == LinkSide.End;
}
