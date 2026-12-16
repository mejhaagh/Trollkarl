using JetBrains.Annotations;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;

namespace Trollkarl.Pages;

[UsedImplicitly]
public sealed partial class Home(IDocumentSerializer serializer, IAutosave autosave)
{
    private WorkingCopy _workingCopy = WorkingCopy.Empty;

    private Document Document => _workingCopy.Document;

    private bool HasContent => Document != Document.Empty;

    private string TabTitle
        => string.IsNullOrWhiteSpace(Document.Mystery.Title)
            ? "Unnamed mystery"
            : Document.Mystery.Title;

    private string FileName => _workingCopy.FileName.NameOr(TabTitle);
    protected override async Task OnInitializedAsync()
        => _workingCopy = await autosave.Restore() switch
        {
            Restored restored => restored.WorkingCopy,
            RestoreFailed => WorkingCopy.Empty,
        };

    private Task StartNew()
        => SetWorkingCopy(WorkingCopy.Empty);

    private async Task Load(OpenedFile file)
    {
        switch (await serializer.Load(file.Content))
        {
            case Loaded loaded:
                await SetWorkingCopy(new WorkingCopy(loaded.Document, new KnownFileName(file.Name), false));
                break;
            case Failed:
                break;
        }
    }

    private Task Write(Stream target)
        => serializer.Save(Document, target);

    private Task MarkSaved(string fileName)
        => SetWorkingCopy(_workingCopy with
        {
            FileName = new KnownFileName(fileName),
            HasUnsavedChanges = false
        });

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
