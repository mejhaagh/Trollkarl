using Trollkarl.Components.Platform;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class PanelTests
{
    [Test]
    public void TitleNamesPanel()
    {
        using BunitContext context = new();

        var panel = RenderPanel(context);

        var titleId = panel.Find("section").GetAttribute("aria-labelledby");
        Assert.That(panel.Find($"#{titleId}").TextContent, Is.EqualTo("Mystery"));
    }

    [Test]
    public void PanelShowsItsContent()
    {
        using BunitContext context = new();

        var panel = RenderPanel(context);

        Assert.That(panel.Find("section p").TextContent, Is.EqualTo("Content"));
    }

    private static IRenderedComponent<Panel> RenderPanel(BunitContext context)
        => context.Render<Panel>(parameters => parameters
            .Add(panel => panel.Title, "Mystery")
            .AddChildContent("<p>Content</p>"));
}
