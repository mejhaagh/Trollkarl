using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Domain.Views;

/// <summary>
/// A view that stands in for views still to come, until the first of them replaces it.
/// </summary>
public sealed partial class PlaceholderView() : DocumentView("Placeholder")
{
    [Parameter, EditorRequired]
    public EventCallback OnBack { get; set; }
}
