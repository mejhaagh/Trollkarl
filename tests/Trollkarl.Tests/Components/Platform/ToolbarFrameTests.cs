using Trollkarl.Components.Platform;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class ToolbarFrameTests
{
    [Test]
    public void FrameShowsHeaderInHeader()
    {
        using BunitContext context = new();

        var frame = RenderFrame(context);

        Assert.That(frame.Find("header p").TextContent, Is.EqualTo("Header"));
    }

    [Test]
    public void FrameShowsContentInMain()
    {
        using BunitContext context = new();

        var frame = RenderFrame(context);

        Assert.That(frame.Find("main p").TextContent, Is.EqualTo("Content"));
    }

    private static IRenderedComponent<ToolbarFrame> RenderFrame(BunitContext context)
        => context.Render<ToolbarFrame>(parameters => parameters
            .Add(frame => frame.Header, "<p>Header</p>")
            .AddChildContent("<p>Content</p>"));
}
