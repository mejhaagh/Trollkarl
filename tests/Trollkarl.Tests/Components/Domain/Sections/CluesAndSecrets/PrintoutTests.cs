using Bunit.TestDoubles;
using Trollkarl.Components.Domain.Sections.CluesAndSecrets;
using Trollkarl.Components.Platform;
using Trollkarl.Model;

namespace Trollkarl.Tests.Components.Domain.Sections.CluesAndSecrets;

internal sealed class PrintoutTests
{
    [Test]
    public void FilledClueIsPrintedUnderItsLabel()
    {
        using Fixture fixture = new(WithClue(new Clue("A wet footprint", false)));

        Assert.That(fixture.Entry.Label, Is.EqualTo("Clue 4"));
    }

    [Test]
    public void FilledSecretIsPrintedWithItsText()
    {
        using Fixture fixture = new(WithSecret(new Secret("The miller drowned", false)));

        Assert.That(fixture.Entry.Text, Is.EqualTo("The miller drowned"));
    }

    [Test]
    public void CentralEntryIsEmphasized()
    {
        using Fixture fixture = new(WithClue(new Clue("A wet footprint", true)));

        Assert.That(fixture.Entry.IsEmphasized, Is.True);
    }

    [Test]
    public void EmptyEntriesAreLeftOut()
    {
        using Fixture fixture = new(Model.CluesAndSecrets.Empty);

        Assert.That(fixture.Entries, Is.Empty);
    }

    [Test]
    public void BlankEntryIsLeftOut()
    {
        using Fixture fixture = new(WithClue(new Clue(" ", false)));

        Assert.That(fixture.Entries, Is.Empty);
    }

    [Test]
    public void NoLinkIsHighlighted()
    {
        using Fixture fixture = new(Model.CluesAndSecrets.Empty);

        Assert.That(fixture.HighlightedLinks, Is.Empty);
    }

    private static Model.CluesAndSecrets WithClue(Clue clue)
        => Model.CluesAndSecrets.Empty with
        {
            Clues = Model.CluesAndSecrets.Empty.Clues.SetItem(new Id<Clue>(3), clue)
        };

    private static Model.CluesAndSecrets WithSecret(Secret secret)
        => Model.CluesAndSecrets.Empty with
        {
            Secrets = Model.CluesAndSecrets.Empty.Secrets.SetItem(new Id<Secret>(0), secret)
        };

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly IRenderedComponent<Printout> _component;

        public Fixture(Model.CluesAndSecrets value)
        {
            _context.ComponentFactories.AddStub<ConnectorLane>();
            _component = _context.Render<Printout>(parameters => parameters
                .Add(printout => printout.Value, value));
        }

        public IReadOnlyList<PrintoutEntry> Entries => _component
            .FindComponents<PrintoutEntry>()
            .Select(entry => entry.Instance)
            .ToList();

        public PrintoutEntry Entry => Entries.Single();

        public IReadOnlySet<Link> HighlightedLinks => _component
            .FindComponent<Columns>()
            .Instance.HighlightedLinks;

        public void Dispose()
            => _context.Dispose();
    }
}
