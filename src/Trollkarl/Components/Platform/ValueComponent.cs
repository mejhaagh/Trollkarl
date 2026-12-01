using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

public abstract class ValueComponent<T> : ComponentBase
{
    [Parameter, EditorRequired]
    public T Value { get; set; } = default!;

    [Parameter]
    public EventCallback<T> ValueChanged { get; set; }

    protected Task Change(T value)
        => ValueChanged.InvokeAsync(value);
}
