using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Domain.Views;
using Trollkarl.Components.Platform;
using Trollkarl.Model;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;
using CluesAndSecretsPrintout = Trollkarl.Components.Domain.Sections.CluesAndSecrets.Printout;
using MysteryPrintout = Trollkarl.Components.Domain.Sections.Mystery.Printout;

namespace Trollkarl.Tests.Components.Domain.Views;

internal sealed class PrintoutViewTests
{
    private static readonly WorkingCopy Mill = WorkingCopy.Empty with
    {
        Document = Document.Empty with
        {
            Mystery = Mystery.Empty with { Title = "The Drowned Mill" },
            CluesAndSecrets = CluesAndSecrets.Empty.AddLink(new Id<Clue>(3), new Id<Secret>(0))
        }
    };

    [Test]
    public void TabIsTitledPrintoutOfMystery()
    {
        using Fixture fixture = new();

        Assert.That(fixture.TabTitle, Is.EqualTo("Printout: The Drowned Mill"));
    }

    [Test]
    public void ToolbarOffersExport()
    {
        using Fixture fixture = new();

        Assert.That(fixture.PrintButtonLabel, Is.EqualTo("Export"));
    }

    [Test]
    public void MysteryIsPrinted()
    {
        using Fixture fixture = new();

        Assert.That(fixture.PrintedMystery, Is.EqualTo(Mill.Document.Mystery));
    }

    [Test]
    public void CluesAndSecretsArePrinted()
    {
        using Fixture fixture = new();

        Assert.That(fixture.PrintedCluesAndSecrets, Is.EqualTo(Mill.Document.CluesAndSecrets));
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly Persistent<WorkingCopy> _activeDocument;
        private readonly IRenderedComponent<PrintoutView> _view;

        public Fixture()
        {
            _activeDocument = new Persistent<WorkingCopy>(new StubAutosave(new Restored<WorkingCopy>(Mill)), WorkingCopy.Empty);
            _activeDocument.Restore().Wait();
            _context.Services.AddSingleton(_activeDocument);
            _context.ComponentFactories.AddStub<PrintButton>();
            _context.ComponentFactories.AddStub<MysteryPrintout>();
            _context.ComponentFactories.AddStub<CluesAndSecretsPrintout>();
            _view = _context.Render<PrintoutView>();
        }

        public string TabTitle
        {
            get
            {
                var pageTitle = _view.FindComponent<PageTitle>().Instance;
                return _context.Render(pageTitle.ChildContent!).Markup;
            }
        }

        public string PrintButtonLabel => _view
            .FindComponent<Stub<PrintButton>>()
            .Instance.Parameters
            .Get(button => button.Label);

        public Mystery PrintedMystery => _view
            .FindComponent<Stub<MysteryPrintout>>()
            .Instance.Parameters
            .Get(printout => printout.Value);

        public CluesAndSecrets PrintedCluesAndSecrets => _view
            .FindComponent<Stub<CluesAndSecretsPrintout>>()
            .Instance.Parameters
            .Get(printout => printout.Value);

        public void Dispose()
        {
            _context.Dispose();
            _activeDocument.Dispose();
        }
    }
}
