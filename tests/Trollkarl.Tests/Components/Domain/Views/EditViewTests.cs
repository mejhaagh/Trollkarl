using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using System.Reactive.Linq;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Domain.Views;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Model;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;
using CluesAndSecretsEditor = Trollkarl.Components.Domain.Sections.CluesAndSecrets.Editor;

namespace Trollkarl.Tests.Components.Domain.Views;

internal sealed class EditViewTests
{
    private static readonly WorkingCopy Mill = WorkingCopy.Empty with
    {
        Document = Document.Empty with
        {
            Mystery = Mystery.Empty with { Title = "The Drowned Mill" }
        },
        FileName = new KnownFileName("mill.vson")
    };

    [Test]
    public void TabIsTitledEditingMystery()
    {
        using Fixture fixture = new(Mill);

        Assert.That(fixture.TabTitle, Is.EqualTo("Editing: The Drowned Mill"));
    }

    [Test]
    public void TabOfUntitledMysteryIsTitledEditingUnnamed()
    {
        using Fixture fixture = new(WorkingCopy.Empty);

        Assert.That(fixture.TabTitle, Is.EqualTo("Editing: Unnamed mystery"));
    }

    [Test]
    public void EditingMysteryChangesDocument()
    {
        using Fixture fixture = new(WorkingCopy.Empty);

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.ActiveWorkingCopy.Document.Mystery.Title, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void EditingCluesAndSecretsChangesDocument()
    {
        using Fixture fixture = new(WorkingCopy.Empty);
        var empty = Model.CluesAndSecrets.Empty;
        var cluesAndSecrets = empty.AddLink(empty.Clues.Keys.First(), empty.Secrets.Keys.First());

        fixture.ChangeCluesAndSecrets(cluesAndSecrets);

        Assert.That(fixture.ActiveWorkingCopy.Document.CluesAndSecrets, Is.EqualTo(cluesAndSecrets));
    }

    [Test]
    public void EditingMarksUnsavedChanges()
    {
        using Fixture fixture = new(WorkingCopy.Empty);

        fixture.TypeTitle("The Drowned Mill");

        Assert.That(fixture.ActiveWorkingCopy.HasUnsavedChanges, Is.True);
    }

    [Test]
    public void ActionsGetMysteryTitle()
    {
        using Fixture fixture = new(Mill);

        Assert.That(fixture.ActionsTitle, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void ActionsGetWorkingCopy()
    {
        using Fixture fixture = new(Mill);

        Assert.That(fixture.ActionsValue, Is.EqualTo(Mill));
    }

    [Test]
    public void ChangingFromActionsGivesTheirWorkingCopy()
    {
        using Fixture fixture = new(WorkingCopy.Empty);

        fixture.ChangeFromActions(Mill);

        Assert.That(fixture.ActiveWorkingCopy, Is.EqualTo(Mill));
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly Persistent<WorkingCopy> _activeDocument;
        private readonly IRenderedComponent<EditView> _view;

        public Fixture(WorkingCopy active)
        {
            _activeDocument = new Persistent<WorkingCopy>(new StubAutosave(new Restored<WorkingCopy>(active)), WorkingCopy.Empty);
            _activeDocument.Restore().Wait();
            _context.JSInterop.Mode = JSRuntimeMode.Loose;
            _context.Services.AddPlatformServices();
            _context.Services.AddSingleton(_activeDocument);
            _context.ComponentFactories.AddStub<FileActions>();
            _context.ComponentFactories.AddStub<CluesAndSecretsEditor>();
            _view = _context.Render<EditView>();
        }

        public WorkingCopy ActiveWorkingCopy => _activeDocument.Values.FirstAsync().Wait();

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

        private Stub<CluesAndSecretsEditor> CluesAndSecrets => _view.FindComponent<Stub<CluesAndSecretsEditor>>().Instance;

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
}
