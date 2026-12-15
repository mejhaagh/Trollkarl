using System.Text;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using Trollkarl.Model.Storage;

namespace Trollkarl.Storage;

/// <summary>
/// Autosaves the document as JSON in the browser's local storage.
/// </summary>
internal sealed class Autosave(IDocumentSerializer serializer, LocalStorage localStorage) : IAutosave
{
    private const string DocumentKey = "trollkarl/document";

    public async Task<WorkingCopy> Restore()
        => WorkingCopy.Empty with
        {
            Document = await localStorage.Read(DocumentKey) switch
            {
                KnownStoredText autosaved => await Load(autosaved.Text),
                NoStoredText => Document.Empty,
            }
        };

    public async Task Store(WorkingCopy workingCopy)
    {
        using var autosaved = new MemoryStream();
        await serializer.Save(workingCopy.Document, autosaved);
        await localStorage.Write(DocumentKey, Encoding.UTF8.GetString(autosaved.ToArray()));
    }

    private async Task<Document> Load(string autosaved)
        => await serializer.Load(new MemoryStream(Encoding.UTF8.GetBytes(autosaved))) switch
        {
            Loaded loaded => loaded.Document,
            Failed => Document.Empty,
        };
}
