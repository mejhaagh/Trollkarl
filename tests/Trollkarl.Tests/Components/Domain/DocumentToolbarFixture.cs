using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Storage;
using Trollkarl.Tests.Storage;

namespace Trollkarl.Tests.Components.Domain;

internal sealed class DocumentToolbarFixture : IDisposable
{
    public const string Title = "The Drowned Mill";

    private readonly BunitContext _context = new();
    private readonly IRenderedComponent<DocumentToolbar> _toolbar;

    public DocumentToolbarFixture(WorkingCopy workingCopy)
    {
        Value = workingCopy;
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddPlatformServices();
        _context.Services.AddSingleton<IDocumentSerializer>(Serializer);
        _toolbar = _context.Render<DocumentToolbar>(parameters => parameters
            .Add(toolbar => toolbar.Title, Title)
            .Bind(toolbar => toolbar.Value, Value, changed => Value = changed));
    }

    public StubDocumentSerializer Serializer { get; } = new();

    public WorkingCopy Value { get; private set; }

    public string? OfferedFileName => _toolbar.Find("#file-name").GetAttribute("value");

    public bool IsSaveEnabled => !Button("Save").HasAttribute("disabled");

    public bool IsNewEnabled => !Button("New").HasAttribute("disabled");

    public bool IsLoadingConfirmationRequired => _toolbar.FindComponent<OpenFileButton>().Instance.IsConfirmationRequired;

    public bool IsNewConfirmationRequired => _toolbar
        .FindComponents<ConfirmingButton>()
        .Single(button => button.Instance.Label == "New")
        .Instance.IsConfirmationRequired;

    public void LoadFile(string fileName)
        => _toolbar.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", fileName));

    public void ClickSave()
        => Button("Save").Click();

    public void ClickNew()
        => Button("New").Click();

    public void TypeFileName(string fileName)
        => _toolbar.Find("#file-name").Input(fileName);

    public void ConfirmSaving()
        => _toolbar.Find("dialog[aria-label='Save mystery'] form").Submit();

    public void Dispose()
        => _context.Dispose();

    private IElement Button(string label)
        => _toolbar
            .FindAll("nav.toolbar > button")
            .Single(button => button.TextContent == label);
}
