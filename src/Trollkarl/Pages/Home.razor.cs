using JetBrains.Annotations;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;

namespace Trollkarl.Pages;

[UsedImplicitly]
public sealed partial class Home(IDocumentSerializer serializer, IAutosave autosave)
{
    private Document _document = Document.Empty;
    private string? _lastFileName;

    private string TabTitle
        => string.IsNullOrWhiteSpace(_document.Mystery.Title)
            ? "Unnamed mystery"
            : _document.Mystery.Title;

    private string FileName => _lastFileName ?? TabTitle;

    protected override async Task OnInitializedAsync()
        => _document = await autosave.Restore();

    private Task SetMystery(Mystery mystery)
        => Replace(_document with
        {
            Mystery = mystery
        });

    private Task SetCluesAndSecrets(CluesAndSecrets cluesAndSecrets)
        => Replace(_document with
        {
            CluesAndSecrets = cluesAndSecrets
        });

    private async Task Load(OpenedFile file)
    {
        switch (await serializer.Load(file.Content))
        {
            case Loaded loaded:
                _lastFileName = file.Name;
                await Replace(loaded.Document);
                break;
            case Failed:
                break;
        }
    }

    private Task Write(Stream target)
        => serializer.Save(_document, target);

    private void RememberFileName(string fileName)
        => _lastFileName = fileName;

    private Task Replace(Document document)
    {
        _document = document;
        return autosave.Store(document);
    }
}
