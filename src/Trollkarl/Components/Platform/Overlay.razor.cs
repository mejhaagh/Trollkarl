using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A modal overlay with a title: a card above the page, which is dimmed and inert while the overlay is shown.
/// </summary>
public sealed partial class Overlay(Overlays overlays)
{
    private readonly string _titleId = $"overlay-title-{Guid.NewGuid():N}";
    private ElementReference _dialog;

    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public RenderFragment? ChildContent { get; set; }

    public Task Show()
        => overlays.Show(_dialog);

    public Task Close()
        => overlays.Close(_dialog);
}
