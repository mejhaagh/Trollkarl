using Trollkarl.Components.Platform;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class ToolbarTests
{
    [Test]
    public void ToolbarWithoutBackLeavesBackSpotEmpty()
    {
        using BunitContext context = new();

        var toolbar = RenderToolbar(context);

        Assert.That(toolbar.Find(".back").Children, Is.Empty);
    }

    [Test]
    public void ToolbarWithBackShowsBackFirst()
    {
        using BunitContext context = new();

        var toolbar = RenderToolbar(context, () => { });

        Assert.That(toolbar.Find("nav button").TextContent, Is.EqualTo("Back"));
    }

    [Test]
    public void ClickingBackGoesBack()
    {
        using BunitContext context = new();
        var isBack = false;
        var toolbar = RenderToolbar(context, () => isBack = true);

        toolbar.Find(".back button").Click();

        Assert.That(isBack, Is.True);
    }

    private static IRenderedComponent<Toolbar> RenderToolbar(BunitContext context)
        => context.Render<Toolbar>(parameters => parameters
            .Add(toolbar => toolbar.Label, "Export")
            .AddChildContent("<button>Print</button>"));

    private static IRenderedComponent<Toolbar> RenderToolbar(BunitContext context, Action goBack)
        => context.Render<Toolbar>(parameters => parameters
            .Add(toolbar => toolbar.Label, "Export")
            .Add(toolbar => toolbar.OnBack, goBack)
            .AddChildContent("<button>Print</button>"));
}
