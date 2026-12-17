using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using System.Reactive.Linq;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Domain.Sections;
using Trollkarl.Components.Domain.Views;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Components.Domain.Views;

internal sealed class EditViewFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly ActiveDocument _activeDocument;
    private readonly IRenderedComponent<EditView> _view;

    public EditViewFixture(WorkingCopy active)
    {
        _activeDocument = new ActiveDocument(new StubAutosave(new Restored(active)));
        _activeDocument.Restore().Wait();
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddPlatformServices();
        _context.Services.AddSingleton(_activeDocument);
        _context.ComponentFactories.AddStub<FileActions>();
        _context.ComponentFactories.AddStub<CluesAndSecrets>();
        _view = _context.Render<EditView>();
    }

    public WorkingCopy ActiveWorkingCopy => _activeDocument.WorkingCopies.FirstAsync().Wait();

    public string TabTitle
    {
        get
        {
            var pageTitle = _view.FindComponent<PageTitle>().Instance;
            return _context.Render(pageTitle.ChildContent!).Markup;
        }
    }

    public string ActionsTitle => Actions.Parameters.Get(actions => actions.Title);

    public WorkingCopy ActionsValue => Actions.Parameters.Get(actions => actions.Value);

    private Stub<FileActions> Actions => _view.FindComponent<Stub<FileActions>>().Instance;

    private Stub<CluesAndSecrets> CluesAndSecrets => _view.FindComponent<Stub<CluesAndSecrets>>().Instance;

    public void TypeTitle(string title)
        => _view.Find("#title").Input(title);

    public void ChangeFromActions(WorkingCopy workingCopy)
    {
        var valueChanged = Actions.Parameters.Get(actions => actions.ValueChanged);
        _view.InvokeAsync(() => valueChanged.InvokeAsync(workingCopy)).Wait();
    }

    public void ChangeCluesAndSecrets(Model.CluesAndSecrets cluesAndSecrets)
    {
        var valueChanged = CluesAndSecrets.Parameters.Get(component => component.ValueChanged);
        _view.InvokeAsync(() => valueChanged.InvokeAsync(cluesAndSecrets)).Wait();
    }

    public void Dispose()
    {
        _context.Dispose();
        _activeDocument.Dispose();
    }
}
