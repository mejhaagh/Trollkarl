using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class PrintoutEntryTests
{
    [Test]
    public void EntryShowsItsLabel()
    {
        using BunitContext context = new();

        var entry = RenderPrintoutEntry(context, isEmphasized: false);

        Assert.That(entry.Find(".label").TextContent, Is.EqualTo("Clue 1"));
    }

    [Test]
    public void EntryShowsItsText()
    {
        using BunitContext context = new();

        var entry = RenderPrintoutEntry(context, isEmphasized: false);

        Assert.That(entry.Find(".text").TextContent, Is.EqualTo("A wet footprint"));
    }

    [Test]
    public void EntryCanBeFoundByItsAnchorId()
    {
        using BunitContext context = new();

        var entry = RenderPrintoutEntry(context, isEmphasized: false);

        Assert.That(entry.FindAll("#clue-link-0"), Has.Count.EqualTo(1));
    }

    [Test]
    public void EmphasizedEntryHasStrongLabel()
    {
        using BunitContext context = new();

        var entry = RenderPrintoutEntry(context, isEmphasized: true);

        Assert.That(entry.Find("strong").TextContent, Is.EqualTo("Clue 1"));
    }

    [Test]
    public void PlainEntryHasNoStrongLabel()
    {
        using BunitContext context = new();

        var entry = RenderPrintoutEntry(context, isEmphasized: false);

        Assert.That(entry.FindAll("strong"), Is.Empty);
    }

    private static IRenderedComponent<PrintoutEntry> RenderPrintoutEntry(BunitContext context, bool isEmphasized)
        => context.Render<PrintoutEntry>(parameters => parameters
            .Add(entry => entry.Label, "Clue 1")
            .Add(entry => entry.Text, "A wet footprint")
            .Add(entry => entry.AnchorId, new AnchorId("clue-link-0"))
            .Add(entry => entry.IsEmphasized, isEmphasized));
}
