using Bunit.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Domain.Views;
using Trollkarl.Pages;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Pages;

internal sealed class HomeFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly IRenderedComponent<Home> _home;

    private HomeFixture(RestoreResult autosaved)
    {
        Autosave = new StubAutosave(autosaved);
        _context.Services.AddSingleton<IAutosave>(Autosave);
        _context.ComponentFactories.AddStub<EditView>();
        _home = _context.Render<Home>();
    }

    public StubAutosave Autosave { get; }

    public string ViewTitle => View.Parameters.Get(view => view.Title);

    public WorkingCopy ViewValue => View.Parameters.Get(view => view.Value);

    private Stub<EditView> View => _home.FindComponent<Stub<EditView>>().Instance;

    public static HomeFixture WithoutAutosave()
        => new(new Restored(WorkingCopy.Empty));

    public static HomeFixture WithAutosave(WorkingCopy autosaved)
        => new(new Restored(autosaved));

    public static HomeFixture WithUnreadableAutosave()
        => new(new RestoreFailed());

    public void ChangeFromView(WorkingCopy workingCopy)
    {
        var valueChanged = View.Parameters.Get(view => view.ValueChanged);
        _home.InvokeAsync(() => valueChanged.InvokeAsync(workingCopy)).Wait();
    }

    public void Dispose()
        => _context.Dispose();
}
