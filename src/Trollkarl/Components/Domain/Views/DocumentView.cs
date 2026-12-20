using Microsoft.AspNetCore.Components;
using System.Reactive.Disposables;
using Trollkarl.Model;
using Trollkarl.Storage;

namespace Trollkarl.Components.Domain.Views;

/// <summary>
/// A view that works on the active document. Views that don't need the document don't inherit it.
/// </summary>
/// <param name="activity">What the user does in the view, such as "Editing".</param>
public abstract class DocumentView(string activity) : ComponentBase, IDisposable
{
    private IDisposable _subscription = Disposable.Empty;

    [Inject]
    private Persistent<WorkingCopy> ActiveDocument { get; set; } = null!;

    protected WorkingCopy WorkingCopy { get; private set; } = WorkingCopy.Empty;

    /// <summary>
    /// The browser tab's title: the view's activity followed by the mystery's title.
    /// </summary>
    protected string TabTitle => $"{activity}: {WorkingCopy.Document.Mystery.ShownTitle}";

    public void Dispose()
        => _subscription.Dispose();

    protected override void OnInitialized()
        => _subscription = ActiveDocument.Values.Subscribe(Show);

    protected Task Change(WorkingCopy value)
        => ActiveDocument.Change(value);

    private void Show(WorkingCopy workingCopy)
    {
        WorkingCopy = workingCopy;
        StateHasChanged();
    }
}
