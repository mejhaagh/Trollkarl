namespace Trollkarl.Model.Tests;

internal sealed class CluesAndSecretsTests
{
    private static readonly Id<Clue> ClueId = new(5);
    private static readonly Id<Clue> OtherClueId = new(6);
    private static readonly Id<Secret> SecretId = new(2);

    [Test]
    public void AddingLinkLinksPair()
    {
        var cluesAndSecrets = CluesAndSecrets.Empty;

        var added = cluesAndSecrets.AddLink(ClueId, SecretId);

        Assert.That(added.IsLinked(ClueId, SecretId), Is.True);
    }

    [Test]
    public void RemovingLinkUnlinksPair()
    {
        var cluesAndSecrets = CluesAndSecrets.Empty.AddLink(ClueId, SecretId);

        var removed = cluesAndSecrets.RemoveLink(ClueId, SecretId);

        Assert.That(removed.IsLinked(ClueId, SecretId), Is.False);
    }

    [Test]
    public void RemovingLinkLeavesOtherLinksOfSecretIntact()
    {
        var cluesAndSecrets = CluesAndSecrets.Empty
            .AddLink(ClueId, SecretId)
            .AddLink(OtherClueId, SecretId);

        var removed = cluesAndSecrets.RemoveLink(OtherClueId, SecretId);

        Assert.That(removed.IsLinked(ClueId, SecretId), Is.True);
    }
}
