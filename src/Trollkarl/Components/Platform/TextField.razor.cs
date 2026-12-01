using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

public partial class TextField
{
    [Parameter, EditorRequired]
    public string Id { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public int? Rows { get; set; }

    [Parameter]
    public string Value { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<string> ValueChanged { get; set; }

    private Task OnInput(string? value)
        => ValueChanged.InvokeAsync(value ?? string.Empty);
}
