using Microsoft.Reactive.Testing;
using Trollkarl.Storage;
using Trollkarl.Storage.Autosaves;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage.Autosaves;

internal sealed class ThrottledFixture
{
    private readonly TestScheduler _scheduler = new();

    public ThrottledFixture()
        => Autosave = new Throttled(Inner, TimeSpan.FromMilliseconds(500), _scheduler);

    public StubAutosave Inner { get; } = new(new Restored(WorkingCopy.Empty));

    public Throttled Autosave { get; }

    public void WaitUntilQuiet()
        => _scheduler.Start();
}
