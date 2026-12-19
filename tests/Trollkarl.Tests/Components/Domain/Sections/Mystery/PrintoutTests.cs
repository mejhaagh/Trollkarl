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
    public void FilledFieldsAreShownUnderTheirLabels()
    {
        using BunitContext context = new();

        var printout = RenderPrintout(context, Mill);

        Assert.That(FieldLabels(printout), Is.EqualTo(new[] { "Title", "Description", "Misdeed", "Invitation" }));
    }

    [Test]
    public void FieldShowsItsText()
    {
        using BunitContext context = new();

        var printout = RenderPrintout(context, Mill);

        Assert.That(printout.Find("h3 + p").TextContent, Is.EqualTo("The Drowned Mill"));
    }

    [Test]
    public void EmptyFieldsAreLeftOut()
    {
        using BunitContext context = new();

        var printout = RenderPrintout(context, Mill with { Title = string.Empty, Description = string.Empty, Invitation = " " });

        Assert.That(FieldLabels(printout), Is.EqualTo(new[] { "Misdeed" }));
    }

    private static IRenderedComponent<Printout> RenderPrintout(BunitContext context, Model.Mystery mystery)
        => context.Render<Printout>(parameters => parameters
            .Add(printout => printout.Value, mystery));

    private static IEnumerable<string> FieldLabels(IRenderedComponent<Printout> printout) => printout
        .FindAll("h3")
        .Select(heading => heading.TextContent);
}
