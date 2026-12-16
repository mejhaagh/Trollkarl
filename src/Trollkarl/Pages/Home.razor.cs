using JetBrains.Annotations;
using Trollkarl.Storage;

namespace Trollkarl.Pages;

[UsedImplicitly]
public sealed partial class Home(IAutosave autosave)
{
    private WorkingCopy _workingCopy = WorkingCopy.Empty;
    private View _view = View.Editing;

    // The view the page shows; every view other than editing returns to editing.
    private enum View
    {
        Editing,
        Placeholder,
    }

    private string TabTitle
        => string.IsNullOrWhiteSpace(_workingCopy.Document.Mystery.Title)
            ? "Unnamed mystery"
            : _workingCopy.Document.Mystery.Title;

    protected override async Task OnInitializedAsync()
        => _workingCopy = await autosave.Restore() switch
        {
            Restored restored => restored.WorkingCopy,
            RestoreFailed => WorkingCopy.Empty,
        };

    private Task SetWorkingCopy(WorkingCopy value)
    {
        _workingCopy = value;
        return autosave.Store(value);
    }

    private void OpenPlaceholder()
        => _view = View.Placeholder;

    private void ReturnToEditing()
        => _view = View.Editing;
}
