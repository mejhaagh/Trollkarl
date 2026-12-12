using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A modal overlay that asks for a file name before saving. The extension is shown next to the name and added to it,
/// unless the user already typed it.
/// </summary>
public sealed partial class SavingOverlay(Overlays overlays)
{
    private ElementReference _overlay;
    private string _name = string.Empty;

    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Extension { get; set; } = string.Empty;

    /// <summary>
    /// Receives the chosen file name, including the extension.
    /// </summary>
    [Parameter]
    public EventCallback<string> OnSave { get; set; }

    private bool IsSaveDisabled => string.IsNullOrWhiteSpace(_name);

    private string FileName => $"{WithoutExtension(_name.Trim())}{Extension}";

    /// <summary>
    /// Shows the overlay with the name filled in, without the extension if it has one.
    /// </summary>
    public async Task Open(string name)
    {
        _name = WithoutExtension(name);
        StateHasChanged();
        await overlays.Show(_overlay);
    }

    private void SetName(string name)
        => _name = name;

    private async Task Save()
    {
        await overlays.Close(_overlay);
        await OnSave.InvokeAsync(FileName);
    }

    private Task Cancel()
        => overlays.Close(_overlay);

    private string WithoutExtension(string name)
        => name.EndsWith(Extension, StringComparison.OrdinalIgnoreCase)
            ? name[..^Extension.Length]
            : name;
}
