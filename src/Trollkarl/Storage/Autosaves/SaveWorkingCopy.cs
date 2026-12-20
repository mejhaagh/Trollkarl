using System.Text;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using Trollkarl.Model.Storage;

namespace Trollkarl.Storage.Autosaves;

/// <summary>
/// Autosaves the working copy in the browser's local storage.
/// </summary>
internal sealed class SaveWorkingCopy(IDocumentSerializer serializer, LocalStorage localStorage)
    : IAutosave<WorkingCopy>
{
    private const string DocumentKey = "trollkarl/document";
    private const string FileNameKey = "trollkarl/file-name";
    private const string SaveStateKey = "trollkarl/unsaved-changes-flag";

    public async Task<RestoreResult<WorkingCopy>> Restore()
        => await RestoreDocument() switch
        {
            Loaded loaded => new Restored<WorkingCopy>(new WorkingCopy(
                loaded.Document,
                await RestoreFileName(),
                await RestoreSavedState())),
            Failed => new RestoreFailed(),
        };

    public async Task Store(WorkingCopy workingCopy)
    {
        await StoreDocument(workingCopy.Document);
        await StoreFileName(workingCopy.FileName);
        await localStorage.Write(SaveStateKey, workingCopy.HasUnsavedChanges.ToString());
    }

    private async Task<LoadResult> RestoreDocument()
        => await localStorage.Read(DocumentKey) switch
        {
            KnownStoredText autosaved => await serializer.Load(
                new MemoryStream(Encoding.UTF8.GetBytes(autosaved.Text))),
            NoStoredText => new Loaded(Document.Empty),
        };

    private async Task<FileName> RestoreFileName()
        => await localStorage.Read(FileNameKey) switch
        {
            KnownStoredText autosaved => new KnownFileName(autosaved.Text),
            NoStoredText => new NoFileName(),
        };

    private async Task<bool> RestoreSavedState()
        => await localStorage.Read(SaveStateKey) switch
        {
            KnownStoredText autosaved => autosaved.Text == bool.TrueString,
            NoStoredText => false,
        };

    private async Task StoreDocument(Document document)
    {
        using var dataStream = new MemoryStream();
        await serializer.Save(document, dataStream);
        await localStorage.Write(DocumentKey, Encoding.UTF8.GetString(dataStream.ToArray()));
    }

    private Task StoreFileName(FileName fileName)
        => fileName switch
        {
            KnownFileName known => localStorage.Write(FileNameKey, known.Name),
            NoFileName => localStorage.Remove(FileNameKey),
        };
}
