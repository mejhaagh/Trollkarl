using JetBrains.Annotations;
using Trollkarl.Model;
using Trollkarl.Storage;

namespace Trollkarl.Pages;

[UsedImplicitly]
public sealed partial class Home(IAutosave autosave)
{
    private WorkingCopy _workingCopy = WorkingCopy.Empty;

    private Document Document => _workingCopy.Document;

    private string TabTitle
        => string.IsNullOrWhiteSpace(Document.Mystery.Title)
            ? "Unnamed mystery"
            : Document.Mystery.Title;

    protected override async Task OnInitializedAsync()
        => _workingCopy = await autosave.Restore() switch
        {
            Restored restored => restored.WorkingCopy,
            RestoreFailed => WorkingCopy.Empty,
        };

    private Task SetMystery(Mystery value)
        => SetDocument(Document with
        {
            Mystery = value
        });

    private Task SetCluesAndSecrets(CluesAndSecrets value)
        => SetDocument(Document with
        {
            CluesAndSecrets = value
        });

    private Task SetDocument(Document value)
        => SetWorkingCopy(_workingCopy with
        {
            Document = value,
            HasUnsavedChanges = true
        });

    private Task SetWorkingCopy(WorkingCopy value)
    {
        _workingCopy = value;
        return autosave.Store(value);
    }
}
