using System.Text;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using Trollkarl.Model.Storage;

namespace Trollkarl.Storage;

/// <summary>
/// Autosaves the working copy in the browser's local storage: the document as JSON, and the file name.
/// </summary>
internal sealed class Autosave(IDocumentSerializer serializer, LocalStorage localStorage) : IAutosave
{
    private const string DocumentKey = "trollkarl/document";
    private const string FileNameKey = "trollkarl/file-name";

    public async Task<WorkingCopy> Restore()
        => new(await RestoreDocument(), await RestoreFileName());

    public async Task Store(WorkingCopy workingCopy)
    {
        await StoreDocument(workingCopy.Document);
        await StoreFileName(workingCopy.FileName);
    }

    private async Task<Document> RestoreDocument()
        => await localStorage.Read(DocumentKey) switch
        {
            KnownStoredText autosaved => await Load(autosaved.Text),
            NoStoredText => Document.Empty,
        };

    private async Task<FileName> RestoreFileName()
        => await localStorage.Read(FileNameKey) switch
        {
            KnownStoredText autosaved => new KnownFileName(autosaved.Text),
            NoStoredText => new NoFileName(),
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
            NoFileName => Task.CompletedTask,
        };

    private async Task<Document> Load(string autosaved)
        => await serializer.Load(new MemoryStream(Encoding.UTF8.GetBytes(autosaved))) switch
        {
            Loaded loaded => loaded.Document,
            Failed => Document.Empty,
        };
}
