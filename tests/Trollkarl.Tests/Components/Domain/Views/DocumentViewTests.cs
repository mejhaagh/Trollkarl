using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using System.Reactive.Linq;
using Trollkarl.Components.Domain.Views;
using Trollkarl.Model;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Components.Domain.Views;

internal sealed class DocumentViewTests
{
    private static readonly WorkingCopy Mill = Titled("The Drowned Mill");
    private static readonly WorkingCopy Church = Titled("The Hollow Church");

    [Test]
    public void ViewShowsActiveWorkingCopy()
    {
        using Fixture fixture = new(Mill);

        Assert.That(fixture.ShownTitle, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void ChangingActiveDocumentShowsNewWorkingCopy()
    {
        using Fixture fixture = new(Mill);

        fixture.ChangeActiveDocument(Church);

        Assert.That(fixture.ShownTitle, Is.EqualTo("The Hollow Church"));
    }

    [Test]
    public void ChangingFromViewChangesActiveDocument()
    {
        using Fixture fixture = new(Mill);

        fixture.ChangeFromView(Church);

        Assert.That(fixture.ActiveWorkingCopy, Is.EqualTo(Church));
    }

    private static WorkingCopy Titled(string title)
        => WorkingCopy.Empty with
        {
            Document = Document.Empty with
            {
                Mystery = Mystery.Empty with { Title = title }
            }
        };

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly Persistent<WorkingCopy> _activeDocument;
        private readonly IRenderedComponent<TitleView> _view;

        public Fixture(WorkingCopy active)
        {
            _activeDocument = new Persistent<WorkingCopy>(new StubAutosave(new Restored<WorkingCopy>(active)), WorkingCopy.Empty);
            _activeDocument.Restore().Wait();
            _context.Services.AddSingleton(_activeDocument);
            _view = _context.Render<TitleView>();
        }

        public string ShownTitle => _view.Find("p").TextContent;

        public WorkingCopy ActiveWorkingCopy => _activeDocument.Values.FirstAsync().Wait();

        public void ChangeActiveDocument(WorkingCopy workingCopy)
            => _view.InvokeAsync(() => _activeDocument.Change(workingCopy)).Wait();

        public void ChangeFromView(WorkingCopy workingCopy)
            => _view.InvokeAsync(() => _view.Instance.ChangeTo(workingCopy)).Wait();

        public void Dispose()
        {
            _context.Dispose();
            _activeDocument.Dispose();
        }

        private sealed class TitleView() : DocumentView("Viewing")
        {
            public Task ChangeTo(WorkingCopy value)
                => Change(value);

            protected override void BuildRenderTree(RenderTreeBuilder builder)
            {
                builder.OpenElement(0, "p");
                builder.AddContent(1, WorkingCopy.Document.Mystery.Title);
                builder.CloseElement();
            }
        }
    }
}
