using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A button that asks for a file name, then lets the browser download the written content under that name.
/// </summary>
public sealed partial class SaveFileButton(Downloads downloads, Busy busy)
{
    private SavingOverlay _savingOverlay = null!;

    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// The title of the overlay that asks for the file name.
    /// </summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Extension { get; set; } = string.Empty;

    /// <summary>
    /// The file name offered when the overlay opens.
    /// </summary>
    [Parameter, EditorRequired]
    public string FileName { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public Func<Stream, Task> Write { get; set; } = null!;

    [Parameter]
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Receives the name the file was saved under, including the extension.
    /// </summary>
    [Parameter]
    public EventCallback<string> OnSaved { get; set; }

    private bool IsDisabled => !IsEnabled;

    private Task OpenSaving()
        => _savingOverlay.Open(FileName);

    private Task Save(string fileName)
        => busy.Run(async () =>
        {
            using var file = new MemoryStream();
            await Write(file);
            file.Position = 0;
            await downloads.Download(fileName, file);
            await OnSaved.InvokeAsync(fileName);
        });
}
