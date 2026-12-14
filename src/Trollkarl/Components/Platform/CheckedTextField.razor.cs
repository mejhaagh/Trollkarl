using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

public sealed partial class CheckedTextField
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

    private Task OnTextInput(string? text)
        => TextChanged.InvokeAsync(text ?? string.Empty);

    private Task OnCheckChange(bool isChecked)
        => IsCheckedChanged.InvokeAsync(isChecked);
}
