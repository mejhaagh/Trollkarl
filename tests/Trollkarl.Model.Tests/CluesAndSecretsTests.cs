namespace Trollkarl.Model.Tests;

internal sealed class CluesAndSecretsTests
{
    private static readonly Id<Clue> ClueId = new(5);
    private static readonly Id<Clue> OtherClueId = new(6);
    private static readonly Id<Secret> SecretId = new(2);

    [Test]
    public void SeparatelyBuiltEqualContentsAreEqual()
    {
        var cluesAndSecrets = WithClue("Wet footprints").AddLink(ClueId, SecretId);

        var other = WithClue("Wet footprints").AddLink(ClueId, SecretId);

        Assert.That(cluesAndSecrets, Is.EqualTo(other));
    }

    [Test]
    public void SeparatelyBuiltEqualContentsHaveEqualHashCodes()
    {
        var cluesAndSecrets = WithClue("Wet footprints").AddLink(ClueId, SecretId);

        var other = WithClue("Wet footprints").AddLink(ClueId, SecretId);

        Assert.That(cluesAndSecrets.GetHashCode(), Is.EqualTo(other.GetHashCode()));
    }

    [Test]
    public void DifferentCluesAreNotEqual()
    {
        var cluesAndSecrets = WithClue("Wet footprints");

        var other = WithClue("A torn letter");

        Assert.That(cluesAndSecrets, Is.Not.EqualTo(other));
    }

    [Test]
    public void DifferentSecretsAreNotEqual()
    {
        var cluesAndSecrets = WithSecret("The miller drowned his brother");

        var other = WithSecret("The mill wheel is cursed");

        Assert.That(cluesAndSecrets, Is.Not.EqualTo(other));
    }

    [Test]
    public void DifferentLinksAreNotEqual()
    {
        var cluesAndSecrets = CluesAndSecrets.Empty.AddLink(ClueId, SecretId);

        var other = CluesAndSecrets.Empty.AddLink(OtherClueId, SecretId);

        Assert.That(cluesAndSecrets, Is.Not.EqualTo(other));
    }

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

    [Test]
    public void FilteringValidLinksKeepsLinksBetweenExistingEntries()
    {
        var cluesAndSecrets = CluesAndSecrets.Empty.AddLink(ClueId, SecretId);

        var filtered = cluesAndSecrets.WhereLinksValid();

        Assert.That(filtered.IsLinked(ClueId, SecretId), Is.True);
    }

    [Test]
    public void FilteringValidLinksDropsLinkToMissingClue()
    {
        var missingClueId = new Id<Clue>(CluesAndSecrets.Empty.Clues.Count);
        var cluesAndSecrets = CluesAndSecrets.Empty.AddLink(missingClueId, SecretId);

        var filtered = cluesAndSecrets.WhereLinksValid();

        Assert.That(filtered.IsLinked(missingClueId, SecretId), Is.False);
    }

    [Test]
    public void FilteringValidLinksDropsLinkToMissingSecret()
    {
        var missingSecretId = new Id<Secret>(-1);
        var cluesAndSecrets = CluesAndSecrets.Empty.AddLink(ClueId, missingSecretId);

        var filtered = cluesAndSecrets.WhereLinksValid();

        Assert.That(filtered.IsLinked(ClueId, missingSecretId), Is.False);
    }

    private static CluesAndSecrets WithClue(string text)
        => CluesAndSecrets.Empty with
        {
            Clues = CluesAndSecrets.Empty.Clues.SetItem(ClueId, Clue.Empty with { Text = text })
        };

    private static CluesAndSecrets WithSecret(string text)
        => CluesAndSecrets.Empty with
        {
            Secrets = CluesAndSecrets.Empty.Secrets.SetItem(SecretId, Secret.Empty with { Text = text })
        };
}
