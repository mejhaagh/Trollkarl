namespace Trollkarl.Model.Tests;

internal sealed class SecretsAndCluesTests
{
    [Test]
    public void AddingLinkLinksPair()
    {
        var secretsAndClues = SecretsAndClues.Empty;

        var added = secretsAndClues.AddLink(2, 5);

        Assert.That(added.IsLinked(2, 5), Is.True);
    }

    [Test]
    public void RemovingLinkUnlinksPair()
    {
        var secretsAndClues = SecretsAndClues.Empty.AddLink(2, 5);

        var removed = secretsAndClues.RemoveLink(2, 5);

        Assert.That(removed.IsLinked(2, 5), Is.False);
    }

    [Test]
    public void RemovingLinkLeavesOtherLinksOfSecretIntact()
    {
        var secretsAndClues = SecretsAndClues.Empty
            .AddLink(2, 5)
            .AddLink(2, 6);

        var removed = secretsAndClues.RemoveLink(2, 6);

        Assert.That(removed.IsLinked(2, 5), Is.True);
    }
}
