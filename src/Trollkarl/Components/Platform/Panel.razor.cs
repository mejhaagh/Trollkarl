using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A box around a part of the page, with the part's title, if it has one, at its top left.
/// </summary>
public sealed partial class Panel
{
    private readonly string _titleId = $"panel-title-{Guid.NewGuid():N}";

    [Parameter]
    public string? Title { get; set; }

    [Parameter, EditorRequired]
    public RenderFragment? ChildContent { get; set; }

    private string? TitleId => Title is null
        ? null
        : _titleId;
}
