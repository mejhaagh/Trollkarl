namespace Trollkarl.Model.Tests;

internal sealed class SecretsAndCluesTests
{
    private static readonly Id<Secret> SecretId = new(2);
    private static readonly Id<Clue> ClueId = new(5);
    private static readonly Id<Clue> OtherClueId = new(6);

    [Test]
    public void AddingLinkLinksPair()
    {
        var secretsAndClues = SecretsAndClues.Empty;

        var added = secretsAndClues.AddLink(SecretId, ClueId);

        Assert.That(added.IsLinked(SecretId, ClueId), Is.True);
    }

    [Test]
    public void RemovingLinkUnlinksPair()
    {
        var secretsAndClues = SecretsAndClues.Empty.AddLink(SecretId, ClueId);

        var removed = secretsAndClues.RemoveLink(SecretId, ClueId);

        Assert.That(removed.IsLinked(SecretId, ClueId), Is.False);
    }

    [Test]
    public void RemovingLinkLeavesOtherLinksOfSecretIntact()
    {
        var secretsAndClues = SecretsAndClues.Empty
            .AddLink(SecretId, ClueId)
            .AddLink(SecretId, OtherClueId);

        var removed = secretsAndClues.RemoveLink(SecretId, OtherClueId);

        Assert.That(removed.IsLinked(SecretId, ClueId), Is.True);
    }
}
