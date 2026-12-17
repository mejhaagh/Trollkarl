using Bunit.TestDoubles;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Domain.Sections;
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
        _context.ComponentFactories.AddStub<FileActions>();
        _context.ComponentFactories.AddStub<CluesAndSecrets>();
        _view = _context.Render<EditView>(parameters => parameters
            .Add(view => view.Title, Title)
            .Bind(view => view.Value, Value, changed => Value = changed));
    }

    public WorkingCopy Value { get; private set; }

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
        => _context.Dispose();
}
