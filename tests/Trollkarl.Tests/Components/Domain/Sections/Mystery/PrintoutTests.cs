using Trollkarl.Components.Domain.Sections.Mystery;

namespace Trollkarl.Tests.Components.Domain.Sections.Mystery;

internal sealed class PrintoutTests
{
    private static readonly Model.Mystery Mill = new(
        "The Drowned Mill",
        "A miller vanished.",
        "A letter from the widow.",
        "The brother pushed him.");

    [Test]
    public void TitleIsMainHeading()
    {
        using BunitContext context = new();

        var printout = RenderPrintout(context, Mill);

        Assert.That(printout.Find("h1").TextContent, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void UntitledMysteryHasNoMainHeading()
    {
        using BunitContext context = new();

        var printout = RenderPrintout(context, Mill with { Title = string.Empty });

        Assert.That(printout.FindAll("h1"), Is.Empty);
    }

    [Test]
    public void FilledFieldsAreShownUnderTheirLabels()
    {
        using BunitContext context = new();

        var printout = RenderPrintout(context, Mill);

        Assert.That(FieldLabels(printout), Is.EqualTo(new[] { "Description", "Invitation", "Misdeed" }));
    }

    [Test]
    public void FieldShowsItsText()
    {
        using BunitContext context = new();

        var printout = RenderPrintout(context, Mill);

        Assert.That(printout.Find("h2 + p").TextContent, Is.EqualTo("A miller vanished."));
    }

    [Test]
    public void EmptyFieldsAreLeftOut()
    {
        using BunitContext context = new();

        var printout = RenderPrintout(context, Mill with { Description = string.Empty, Invitation = " " });

        Assert.That(FieldLabels(printout), Is.EqualTo(new[] { "Misdeed" }));
    }

    private static IRenderedComponent<Printout> RenderPrintout(BunitContext context, Model.Mystery mystery)
        => context.Render<Printout>(parameters => parameters
            .Add(printout => printout.Value, mystery));

    private static IEnumerable<string> FieldLabels(IRenderedComponent<Printout> printout) => printout
        .FindAll("h2")
        .Select(heading => heading.TextContent);
}
