using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A modal overlay with the loading animation, shown while the app runs work the user has to wait for.
/// </summary>
public sealed partial class BusyOverlay(Busy busy, Overlays overlays) : IDisposable
{
    private ElementReference _dialog;
    private IDisposable _subscription = Disposable.Empty;

    public void Dispose()
        => _subscription.Dispose();

    protected override void OnInitialized()
        => _subscription = busy.Runs.Subscribe(run => _ = Display(run));

    private async Task Display(IObservable<Unit> run)
    {
        var showing = overlays.Show(_dialog);
        // Materialize turns a failure into a notification, so a failed run ends like a finished one
        await run.Materialize();
        await showing;
        await overlays.Close(_dialog);
    }
}
