using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A small spinning circle, visible while the app runs work the user has to wait for. It keeps its place while
/// hidden, so nothing next to it moves when it appears.
/// </summary>
public sealed partial class BusyIndicator(Busy busy) : IDisposable
{
    private IDisposable _subscription = Disposable.Empty;
    private bool _isBusy;

    private CssClass CssClass => _isBusy
        ? CssClass.BusyIndicator.With(CssClass.Busy)
        : CssClass.BusyIndicator;

    public void Dispose()
        => _subscription.Dispose();

    protected override void OnInitialized()
        => _subscription = busy.Runs
            .SelectMany(Busyness)
            .Subscribe(isBusy => _ = InvokeAsync(() => Display(isBusy)));

    // Materialize turns a failure into a notification, so a failed run ends like a finished one
    private static IObservable<bool> Busyness(IObservable<Unit> run)
        => run
            .Materialize()
            .LastAsync()
            .Select(_ => false)
            .StartWith(true);

    private void Display(bool isBusy)
    {
        _isBusy = isBusy;
        StateHasChanged();
    }
}

internal static class BusyIndicatorCssClasses
{
    extension(CssClass)
    {
        public static CssClass BusyIndicator => new("busy-indicator");

        public static CssClass Busy => new("busy");
    }
}
