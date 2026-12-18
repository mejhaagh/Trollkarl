using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class BusyIndicatorTests
{
    [Test]
    public void IdleIndicatorIsHidden()
    {
        using var fixture = new Fixture();

        fixture.AssertHidden();
    }

    [Test]
    public void StartingRunShowsIndicator()
    {
        using var fixture = new Fixture();

        _ = fixture.Run(() => new TaskCompletionSource().Task);

        fixture.AssertShown();
    }

    [Test]
    public void FinishingRunHidesIndicator()
    {
        using var fixture = new Fixture();
        TaskCompletionSource work = new();
        _ = fixture.Run(() => work.Task);
        fixture.AssertShown();

        work.SetResult();

        fixture.AssertHidden();
    }

    [Test]
    public void FailingRunHidesIndicator()
    {
        using var fixture = new Fixture();
        TaskCompletionSource work = new();
        _ = fixture.Run(() => work.Task);
        fixture.AssertShown();

        work.SetException(new InvalidOperationException());

        fixture.AssertHidden();
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly IRenderedComponent<BusyIndicator> _indicator;

        public Fixture()
        {
            _context.Services.AddPlatformServices();
            _indicator = _context.Render<BusyIndicator>();
        }

        public Task Run(Func<Task> work)
            => _context.Services.GetRequiredService<Busy>().Run(work);

        public void AssertShown()
            => _indicator.WaitForAssertion(() => Assert.That(IsShown(), Is.True));

        public void AssertHidden()
            => _indicator.WaitForAssertion(() => Assert.That(IsShown(), Is.False));

        public void Dispose()
            => _context.Dispose();

        private bool IsShown()
            => _indicator.Find("svg").ClassList.Contains("busy");
    }
}
