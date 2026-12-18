using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Connectors;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A labelled piece of text as it is exported for print, that connections can be attached to.
/// </summary>
public sealed partial class ExportEntry
{
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public string Text { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public AnchorId AnchorId { get; set; }

    [Parameter]
    public bool IsEmphasized { get; set; }
}
