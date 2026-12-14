using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

public sealed partial class TextField
{
    [Parameter, EditorRequired]
    public string Id { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public int? Rows { get; set; }

    private Task OnInput(string? value)
        => Change(value ?? string.Empty);
}
