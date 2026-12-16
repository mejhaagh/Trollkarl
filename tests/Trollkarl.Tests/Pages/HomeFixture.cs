using Bunit.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Platform.Services;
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
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddPlatformServices();
        _context.Services.AddSingleton<IAutosave>(Autosave);
        _context.ComponentFactories.AddStub<DocumentToolbar>();
        _context.ComponentFactories.AddStub<CluesAndSecrets>();
        _home = _context.Render<Home>();
    }

    public StubAutosave Autosave { get; }

    public string? Title => _home.Find("#title").GetAttribute("value");

    public string ToolbarTitle => Toolbar.Parameters.Get(toolbar => toolbar.Title);

    public WorkingCopy ToolbarValue => Toolbar.Parameters.Get(toolbar => toolbar.Value);

    private Stub<DocumentToolbar> Toolbar => _home.FindComponent<Stub<DocumentToolbar>>().Instance;

    public static HomeFixture WithoutAutosave()
        => new(new Restored(WorkingCopy.Empty));

    public static HomeFixture WithAutosave(WorkingCopy autosaved)
        => new(new Restored(autosaved));

    public static HomeFixture WithUnreadableAutosave()
        => new(new RestoreFailed());

    public void TypeTitle(string title)
        => _home.Find("#title").Input(title);

    public void ChangeFromToolbar(WorkingCopy workingCopy)
    {
        var valueChanged = Toolbar.Parameters.Get(toolbar => toolbar.ValueChanged);
        _home.InvokeAsync(() => valueChanged.InvokeAsync(workingCopy)).Wait();
    }

    public void Dispose()
        => _context.Dispose();
}
