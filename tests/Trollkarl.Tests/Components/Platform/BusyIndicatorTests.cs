namespace Trollkarl.Tests.Components.Platform;

internal sealed class BusyIndicatorTests
{
    [Test]
    public void IdleIndicatorIsHidden()
    {
        using var fixture = new BusyIndicatorFixture();

        fixture.AssertHidden();
    }

    [Test]
    public void StartingRunShowsIndicator()
    {
        using var fixture = new BusyIndicatorFixture();

        _ = fixture.Run(() => new TaskCompletionSource().Task);

        fixture.AssertShown();
    }

    [Test]
    public void FinishingRunHidesIndicator()
    {
        using var fixture = new BusyIndicatorFixture();
        TaskCompletionSource work = new();
        _ = fixture.Run(() => work.Task);
        fixture.AssertShown();

        work.SetResult();

        fixture.AssertHidden();
    }

    [Test]
    public void FailingRunHidesIndicator()
    {
        using var fixture = new BusyIndicatorFixture();
        TaskCompletionSource work = new();
        _ = fixture.Run(() => work.Task);
        fixture.AssertShown();

        work.SetException(new InvalidOperationException());

        fixture.AssertHidden();
    }
}
