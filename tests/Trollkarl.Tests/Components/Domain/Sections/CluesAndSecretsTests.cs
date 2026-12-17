using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;

namespace Trollkarl.Tests.Components.Domain.Sections;

internal sealed class CluesAndSecretsTests
{
    [Test]
    public void ClickingSecretLinkSelectsSecret()
    {
        using CluesAndSecretsFixture fixture = new();

        fixture.ClickSecretLink(0);

        Assert.That(fixture.SecretLink(0).GetAttribute("aria-pressed"), Is.EqualTo("true"));
    }

    [Test]
    public void ClickingSelectedLinkClearsSelection()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.SecretLink(0).GetAttribute("aria-pressed"), Is.EqualTo("false"));
    }

    [Test]
    public void ClickingOtherLinkOnSameSideMovesSelection()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickSecretLink(1);

        AssertPressed(fixture.SecretLink(0).GetAttribute("aria-pressed"), fixture.SecretLink(1).GetAttribute("aria-pressed"));
    }

    [Test]
    public void ClickingClueWhileSecretIsSelectedLinksThem()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.Value.IsLinked(fixture.ClueIdAt(3), fixture.SecretIdAt(0)), Is.True);
    }

    [Test]
    public void ClickingSecretWhileClueIsSelectedLinksThem()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Value.IsLinked(fixture.ClueIdAt(3), fixture.SecretIdAt(0)), Is.True);
    }

    [Test]
    public void ClickingLinkedClueUnlinksIt()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickClueLink(3);

        Assert.That(fixture.Value.IsLinked(fixture.ClueIdAt(3), fixture.SecretIdAt(0)), Is.False);
    }

    [Test]
    public void SelectionStaysAfterLinking()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.SecretLink(0).GetAttribute("aria-pressed"), Is.EqualTo("true"));
    }

    [Test]
    public void LinkedClueIsMarkedWhileSecretIsSelected()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.ClueLink(3).ClassList, Does.Contain("linked"));
    }

    [Test]
    public void LinkedClueIsNotMarkedWithoutSelection()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.ClueLink(3).ClassList, Does.Not.Contain("linked"));
    }

    [Test]
    public void LinkIsDrawnFromClueLinkToSecretLink()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        AssertConnects(fixture.Connections.Single(), fixture.ClueLink(3).Id, fixture.SecretLink(0).Id);
    }

    [Test]
    public void LinkIsDrawnFaintWithoutSelection()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Faint));
    }

    [Test]
    public void LinkOfSelectedSecretIsHighlighted()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Highlighted));
    }

    [Test]
    public void LinkOfSelectedClueIsHighlighted()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Highlighted));
    }

    [Test]
    public void LinkOfOtherSecretStaysFaint()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(1);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Faint));
    }

    [Test]
    public void LinkBetweenCentralClueAndCentralSecretIsBoldInsteadOfFaint()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.MarkClueCentral(3);
        fixture.MarkSecretCentral(0);
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Bold));
    }

    [Test]
    public void LinkToNonCentralClueIsNotBold()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.MarkSecretCentral(0);
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Faint));
    }

    [Test]
    public void HighlightedCentralLinkIsBold()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.MarkClueCentral(3);
        fixture.MarkSecretCentral(0);
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Highlighted.With(CssClass.Bold)));
    }

    [Test]
    public void ClickingOutsideLinkButtonsClearsSelection()
    {
        using CluesAndSecretsFixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickOutsideLinkButtons();

        Assert.That(fixture.SecretLink(0).GetAttribute("aria-pressed"), Is.EqualTo("false"));
    }

    [Test]
    public void ClicksOnLinkButtonsDoNotCountAsOutside()
    {
        using CluesAndSecretsFixture fixture = new();

        var excluded = fixture.ExcludedFromOutsideClicks;

        Assert.That(excluded, Is.EquivalentTo(AllLinkButtonLabels));
    }

    private static IEnumerable<string> AllLinkButtonLabels => Enumerable
        .Range(1, 10)
        .SelectMany(number => new[] { $"Link clue {number}", $"Link secret {number}" });

    private static void AssertConnects(Connection connection, string? from, string? to)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(connection.From.ToString(), Is.EqualTo(from), "from");
            Assert.That(connection.To.ToString(), Is.EqualTo(to), "to");
        }
    }

    private static void AssertPressed(string? first, string? second)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(first, Is.EqualTo("false"), "previous selection");
            Assert.That(second, Is.EqualTo("true"), "new selection");
        }
    }
}
