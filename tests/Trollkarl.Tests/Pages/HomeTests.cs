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
    public void OpeningPrintoutFromEditViewShowsIt()
    {
        using Fixture fixture = new();

        fixture.OpenPrintout();

        Assert.That(fixture.IsShowingPrintout, Is.True);
    }

    [Test]
    public void GoingBackShowsEditView()
    {
        using Fixture fixture = new();
        fixture.OpenPrintout();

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
            _context.ComponentFactories.AddStub<PrintoutView>();
            _home = _context.Render<Home>();
        }

        public bool IsEditing => _home.HasComponent<Stub<EditView>>();

        public bool IsShowingPrintout => _home.HasComponent<Stub<PrintoutView>>();

        public void OpenPrintout()
        {
            var open = _home
                .FindComponent<Stub<EditView>>()
                .Instance.Parameters
                .Get(view => view.OnOpenPrintout);
            _home.InvokeAsync(() => open.InvokeAsync()).Wait();
        }

        public void GoBack()
        {
            var goBack = _home
                .FindComponent<Stub<PrintoutView>>()
                .Instance.Parameters
                .Get(view => view.OnBack);
            _home.InvokeAsync(() => goBack.InvokeAsync()).Wait();
        }

        public void Dispose()
            => _context.Dispose();
    }
}
