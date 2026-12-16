using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model.Storage;
using Trollkarl.Pages;
using Trollkarl.Storage;
using DomainComponents = Trollkarl.Components.Domain;

namespace Trollkarl.Tests.Pages;

internal sealed class HomeFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly IRenderedComponent<Home> _home;

    private HomeFixture(RestoreResult autosaved)
    {
        Autosave = new StubAutosave(autosaved);
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddPlatformServices();
        _context.Services.AddSingleton<IDocumentSerializer>(Serializer);
        _context.Services.AddSingleton<IAutosave>(Autosave);
        _context.ComponentFactories.AddStub<DomainComponents.CluesAndSecrets>();
        _home = _context.Render<Home>();
    }

    public StubDocumentSerializer Serializer { get; } = new();

    public StubAutosave Autosave { get; }

    public string? OfferedFileName => _home.Find("#file-name").GetAttribute("value");

    public string? Title => _home.Find("#title").GetAttribute("value");

    public bool IsLoadingConfirmationRequired => _home.FindComponent<OpenFileButton>().Instance.IsConfirmationRequired;

    public bool IsSaveEnabled => !ToolbarButton("Save").HasAttribute("disabled");

    public bool IsNewEnabled => !ToolbarButton("New").HasAttribute("disabled");

    public bool IsNewConfirmationRequired => _home
        .FindComponents<ConfirmingButton>()
        .Single(button => button.Instance.Label == "New")
        .Instance.IsConfirmationRequired;

    public static HomeFixture WithoutAutosave()
        => new(new Restored(WorkingCopy.Empty));

    public static HomeFixture WithAutosave(WorkingCopy autosaved)
        => new(new Restored(autosaved));

    public static HomeFixture WithUnreadableAutosave()
        => new(new RestoreFailed());

    public void LoadFile(string fileName)
        => _home.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("{}", fileName));

    public void TypeTitle(string title)
        => _home.Find("#title").Input(title);

    public void TypeFileName(string fileName)
        => _home.Find("#file-name").Input(fileName);

    public void ClickSave()
        => ClickToolbarButton("Save");

    public void ClickNew()
        => ClickToolbarButton("New");

    public void ConfirmSaving()
        => _home.Find("dialog[aria-label='Save mystery'] form").Submit();

    public void Dispose()
        => _context.Dispose();

    private void ClickToolbarButton(string label)
        => ToolbarButton(label).Click();

    private IElement ToolbarButton(string label)
        => _home
            .FindAll("nav.toolbar > button")
            .Single(button => button.TextContent == label);
}
