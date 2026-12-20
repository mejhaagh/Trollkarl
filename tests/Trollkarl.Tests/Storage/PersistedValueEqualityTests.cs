using System.Collections.Immutable;
using Trollkarl.Model;
using Trollkarl.Preferences;
using Trollkarl.Storage;

namespace Trollkarl.Tests.Storage;

/// <summary>
/// Guards that every value kept in a <see cref="Persistent{T}"/> compares by value, so its check for an unchanged value
/// works.
/// </summary>
internal sealed class PersistedValueEqualityTests
{
    [Test]
    public void WorkingCopiesWithSameContentAreEqual()
        => Assert.That(CreateWorkingCopy(),
            Is.EqualTo(CreateWorkingCopy()));

    [Test]
    public void PrintoutOptionsWithSameContentAreEqual()
        => Assert.That(new PrintoutOptions(true, true),
            Is.EqualTo(new PrintoutOptions(true, true)));

    private static WorkingCopy CreateWorkingCopy()
        => new(
            new Document(
                new Mystery("The Drowned Mill", "A mill by the river.", "A letter from the miller.", "A drowning."),
                new CluesAndSecrets(
                    ImmutableDictionary<Id<Clue>, Clue>.Empty.Add(new Id<Clue>(1), new Clue("Wet footprints", true)),
                    ImmutableDictionary<Id<Secret>, Secret>.Empty.Add(new Id<Secret>(1), new Secret("The miller lied", false)),
                    [new Link(new Id<Clue>(1), new Id<Secret>(1))])),
            new KnownFileName("mill.vson"),
            true);
}
