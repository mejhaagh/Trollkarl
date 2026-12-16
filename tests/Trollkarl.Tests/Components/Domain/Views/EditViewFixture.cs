using Bunit.TestDoubles;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Domain.Views;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Components.Domain.Views;

internal sealed class EditViewFixture : IDisposable
{
    public const string Title = "The Drowned Mill";

    private readonly BunitContext _context = new();
    private readonly IRenderedComponent<EditView> _view;

    public EditViewFixture(WorkingCopy workingCopy)
    {
        Value = workingCopy;
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddPlatformServices();
        _context.ComponentFactories.AddStub<DocumentToolbar>();
        _context.ComponentFactories.AddStub<CluesAndSecrets>();
        _view = _context.Render<EditView>(parameters => parameters
            .Add(view => view.Title, Title)
            .Bind(view => view.Value, Value, changed => Value = changed));
    }

    public WorkingCopy Value { get; private set; }

    public string ToolbarTitle => Toolbar.Parameters.Get(toolbar => toolbar.Title);

    public WorkingCopy ToolbarValue => Toolbar.Parameters.Get(toolbar => toolbar.Value);

    private Stub<DocumentToolbar> Toolbar => _view.FindComponent<Stub<DocumentToolbar>>().Instance;

    private Stub<CluesAndSecrets> CluesAndSecrets => _view.FindComponent<Stub<CluesAndSecrets>>().Instance;

    public void TypeTitle(string title)
        => _view.Find("#title").Input(title);

    public void ChangeFromToolbar(WorkingCopy workingCopy)
    {
        var valueChanged = Toolbar.Parameters.Get(toolbar => toolbar.ValueChanged);
        _view.InvokeAsync(() => valueChanged.InvokeAsync(workingCopy)).Wait();
    }

    public void ChangeCluesAndSecrets(Model.CluesAndSecrets cluesAndSecrets)
    {
        var valueChanged = CluesAndSecrets.Parameters.Get(component => component.ValueChanged);
        _view.InvokeAsync(() => valueChanged.InvokeAsync(cluesAndSecrets)).Wait();
    }

    public void Dispose()
        => _context.Dispose();
}
