using Bunit.TestDoubles;
using Trollkarl.Components.Domain.Views;
using Trollkarl.Pages;

namespace Trollkarl.Tests.Pages;

internal sealed class HomeTests
{
    [Test]
    public void StartingShowsEditView()
    {
        using Fixture fixture = new();

        Assert.That(fixture.IsEditing, Is.True);
    }

    [Test]
    public void OpeningViewFromEditViewShowsIt()
    {
        using Fixture fixture = new();

        fixture.OpenPlaceholder();

        Assert.That(fixture.IsShowingPlaceholder, Is.True);
    }

    [Test]
    public void GoingBackShowsEditView()
    {
        using Fixture fixture = new();
        fixture.OpenPlaceholder();

        fixture.GoBack();

        Assert.That(fixture.IsEditing, Is.True);
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly IRenderedComponent<Home> _home;

        public Fixture()
        {
            _context.ComponentFactories.AddStub<EditView>();
            _context.ComponentFactories.AddStub<PlaceholderView>();
            _home = _context.Render<Home>();
        }

        public bool IsEditing => _home.HasComponent<Stub<EditView>>();

        public bool IsShowingPlaceholder => _home.HasComponent<Stub<PlaceholderView>>();

        public void OpenPlaceholder()
        {
            var open = _home
                .FindComponent<Stub<EditView>>()
                .Instance.Parameters
                .Get(view => view.OnOpenPlaceholder);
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
}
