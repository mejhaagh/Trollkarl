using Microsoft.Reactive.Testing;
using Trollkarl.Storage;
using Trollkarl.Tests.Pages;

namespace Trollkarl.Tests.Storage;

internal sealed class ThrottledAutosaveFixture
{
    private readonly TestScheduler _scheduler = new();

    public ThrottledAutosaveFixture()
        => Autosave = new Throttled(Inner, TimeSpan.FromMilliseconds(500), _scheduler);

    public StubAutosave Inner { get; } = new(WorkingCopy.Empty);

    public Throttled Autosave { get; }

    public void WaitUntilQuiet()
        => _scheduler.Start();
}
