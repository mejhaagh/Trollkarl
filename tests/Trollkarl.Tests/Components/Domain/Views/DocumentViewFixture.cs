using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using System.Reactive.Linq;
using Trollkarl.Components.Domain.Views;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Components.Domain.Views;

internal sealed class DocumentViewFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly ActiveDocument _activeDocument;
    private readonly IRenderedComponent<TitleView> _view;

    public DocumentViewFixture(WorkingCopy active)
    {
        _activeDocument = new ActiveDocument(new StubAutosave(new Restored(active)));
        _activeDocument.Restore().Wait();
        _context.Services.AddSingleton(_activeDocument);
        _view = _context.Render<TitleView>();
    }

    public string ShownTitle => _view.Find("p").TextContent;

    public WorkingCopy ActiveWorkingCopy => _activeDocument.WorkingCopies.FirstAsync().Wait();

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
