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

internal sealed class DocumentActionsFixture : IDisposable
{
    public const string Title = "The Drowned Mill";

    private readonly BunitContext _context = new();
    private readonly IRenderedComponent<DocumentActions> _actions;

    public DocumentActionsFixture(WorkingCopy workingCopy)
    {
        Value = workingCopy;
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddPlatformServices();
        _context.Services.AddSingleton<IDocumentSerializer>(Serializer);
        _actions = _context.Render<DocumentActions>(parameters => parameters
            .Add(actions => actions.Title, Title)
            .Bind(actions => actions.Value, Value, changed => Value = changed));
    }

    public StubDocumentSerializer Serializer { get; } = new();

    public WorkingCopy Value { get; private set; }

    public string? OfferedFileName => _actions.Find("#file-name").GetAttribute("value");

    public bool IsSaveEnabled => !SaveButton.HasAttribute("disabled");

    public bool IsNewEnabled => !NewButton.Find("button").HasAttribute("disabled");

    public bool IsLoadingConfirmationRequired => _actions.FindComponent<OpenFileButton>().Instance.IsConfirmationRequired;

    public bool IsNewConfirmationRequired => NewButton.Instance.IsConfirmationRequired;

    private IRenderedComponent<ConfirmingButton> NewButton => _actions
        .FindComponents<ConfirmingButton>()
        .Single(button => button.Instance.Label == "New");

    private IElement SaveButton => _actions.FindComponent<SaveFileButton>().Find("button");

    public void LoadFile(string fileName)
        => _actions.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", fileName));

    public void ClickSave()
        => SaveButton.Click();

    public void ClickNew()
        => NewButton.Find("button").Click();

    public void TypeFileName(string fileName)
        => _actions.Find("#file-name").Input(fileName);

    public void ConfirmSaving()
        => _actions.Find("dialog[aria-label='Save mystery'] form").Submit();

    public void Dispose()
        => _context.Dispose();
}
