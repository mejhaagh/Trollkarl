using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Types;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class LinkableEntryTests
{
    [Test]
    public void LinkAtStartComesBeforeText()
    {
        using BunitContext context = new();

        var entry = RenderLinkableEntry(context, LinkSide.Start);

        Assert.That(entry.Find(".linkable-entry").FirstElementChild?.TagName, Is.EqualTo("BUTTON"));
    }

    [Test]
    public void LinkAtEndComesAfterText()
    {
        using BunitContext context = new();

        var entry = RenderLinkableEntry(context, LinkSide.End);

        Assert.That(entry.Find(".linkable-entry").LastElementChild?.TagName, Is.EqualTo("BUTTON"));
    }

    private static IRenderedComponent<LinkableEntry> RenderLinkableEntry(BunitContext context, LinkSide side)
        => context.Render<LinkableEntry>(parameters => parameters
            .Add(entry => entry.Label, "Clue 1")
            .Add(entry => entry.CheckLabel, "Central")
            .Add(entry => entry.LinkId, new AnchorId("clue-link-0"))
            .Add(entry => entry.LinkLabel, "Link clue 1")
            .Add(entry => entry.LinkSide, side));
}
