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
        _context.ComponentFactories.AddStub<PlaceholderView>();
        _home = _context.Render<Home>();
    }

    public StubAutosave Autosave { get; }

    public string ViewTitle => View.Parameters.Get(view => view.Title);

    public WorkingCopy ViewValue => View.Parameters.Get(view => view.Value);

    public bool IsEditing => _home.HasComponent<Stub<EditView>>();

    public bool IsShowingPlaceholder => _home.HasComponent<Stub<PlaceholderView>>();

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

    public void OpenPlaceholder()
    {
        var open = View.Parameters.Get(view => view.OnOpenPlaceholder);
        _home.InvokeAsync(() => open.InvokeAsync()).Wait();
    }

    public void GoBack()
    {
        var goBack = _home
            .FindComponent<Stub<PlaceholderView>>()
            .Instance.Parameters
            .Get(view => view.OnBack);
        _home.InvokeAsync(() => goBack.InvokeAsync()).Wait();
    }

    public void Dispose()
        => _context.Dispose();
}
