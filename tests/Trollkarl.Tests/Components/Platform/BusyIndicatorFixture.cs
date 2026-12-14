using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class BusyIndicatorFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly IRenderedComponent<BusyIndicator> _indicator;

    public BusyIndicatorFixture()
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
