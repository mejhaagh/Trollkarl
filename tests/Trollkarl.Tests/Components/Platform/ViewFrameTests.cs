using Trollkarl.Components.Platform;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class ViewFrameTests
{
    [Test]
    public void FrameShowsToolbarInHeader()
    {
        using BunitContext context = new();

        var frame = RenderFrame(context);

        Assert.That(frame.Find("header p").TextContent, Is.EqualTo("Toolbar"));
    }

    [Test]
    public void FrameShowsBodyInMain()
    {
        using BunitContext context = new();

        var frame = RenderFrame(context);

        Assert.That(frame.Find("main p").TextContent, Is.EqualTo("Body"));
    }

    private static IRenderedComponent<ViewFrame> RenderFrame(BunitContext context)
        => context.Render<ViewFrame>(parameters => parameters
            .Add(frame => frame.Toolbar, "<p>Toolbar</p>")
            .Add(frame => frame.Body, "<p>Body</p>"));
}
