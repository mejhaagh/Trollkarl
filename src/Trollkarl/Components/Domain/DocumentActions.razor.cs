using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;

namespace Trollkarl.Components.Domain;

/// <summary>
/// The actions that replace, load or save the working copy as a whole.
/// </summary>
public sealed partial class DocumentActions(IDocumentSerializer serializer)
{
    /// <summary>
    /// The mystery's title as shown to the user, offered as the file name when the working copy has none.
    /// </summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    private bool HasContent => Value.Document != Document.Empty;

    private string FileName => Value.FileName.NameOr(Title);

    private Task StartNew()
        => Change(WorkingCopy.Empty);

    private async Task Load(OpenedFile file)
    {
        switch (await serializer.Load(file.Content))
        {
            case Loaded loaded:
                await Change(new WorkingCopy(loaded.Document, new KnownFileName(file.Name), false));
                break;
            case Failed:
                break;
        }
    }

    private Task Write(Stream target)
        => serializer.Save(Value.Document, target);

    private Task MarkSaved(string fileName)
        => Change(Value with
        {
            FileName = new KnownFileName(fileName),
            HasUnsavedChanges = false
        });
}
