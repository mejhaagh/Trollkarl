using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A modal overlay that asks for a file name before saving.
/// </summary>
public sealed partial class SavingOverlay(Overlays overlays)
{
    private ElementReference _overlay;
    private string _name = string.Empty;

    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<string> OnSave { get; set; }

    private bool IsSaveDisabled => string.IsNullOrWhiteSpace(_name);

    public async Task Open(string name)
    {
        _name = name;
        StateHasChanged();
        await overlays.Show(_overlay);
    }

    private void SetName(string name)
        => _name = name;

    private async Task Save()
    {
        await overlays.Close(_overlay);
        await OnSave.InvokeAsync(_name.Trim());
    }

    private Task Cancel()
        => overlays.Close(_overlay);
}
