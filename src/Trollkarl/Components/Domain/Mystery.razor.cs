using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Domain;

public partial class Mystery
{
    [Parameter, EditorRequired]
    public Models.Mystery Value { get; set; } = Models.Mystery.Empty;

    [Parameter]
    public EventCallback<Models.Mystery> ValueChanged { get; set; }

    private Task SetTitle(string title)
        => ValueChanged.InvokeAsync(Value with
        {
            Title = title
        });

    private Task SetDescription(string description)
        => ValueChanged.InvokeAsync(Value with
        {
            Description = description
        });
}
