using Microsoft.AspNetCore.Components;
using System.Reactive.Disposables;
using Trollkarl.Storage;

namespace Trollkarl.Components.Domain.Views;

/// <summary>
/// A view that works on the active document. Views that don't need the document don't inherit it.
/// </summary>
public abstract class DocumentView : ComponentBase, IDisposable
{
    private IDisposable _subscription = Disposable.Empty;

    [Inject]
    private ActiveDocument ActiveDocument { get; set; } = null!;

    protected WorkingCopy WorkingCopy { get; private set; } = WorkingCopy.Empty;

    public void Dispose()
        => _subscription.Dispose();

    protected override void OnInitialized()
        => _subscription = ActiveDocument.WorkingCopies.Subscribe(Show);

    protected Task Change(WorkingCopy value)
        => ActiveDocument.Change(value);

    private void Show(WorkingCopy workingCopy)
    {
        WorkingCopy = workingCopy;
        StateHasChanged();
    }
}
