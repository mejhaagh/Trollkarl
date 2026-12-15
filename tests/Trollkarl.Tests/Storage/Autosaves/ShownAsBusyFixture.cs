using Trollkarl.Components.Platform.Services;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class ShownAsBusyFixture : IDisposable
{
    private readonly IDisposable _runs;

    public ShownAsBusyFixture(WorkingCopy autosaved)
    {
        Inner = new StubAutosave(new Restored(autosaved));
        Busy busy = new();
        Autosave = new ShownAsBusy(Inner, busy);
        _runs = busy.Runs.Subscribe(_ => IsBusy = true);
    }

    public StubAutosave Inner { get; }

    public ShownAsBusy Autosave { get; }

    public bool IsBusy { get; private set; }

    public void Dispose()
        => _runs.Dispose();
}
