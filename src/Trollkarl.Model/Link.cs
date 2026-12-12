namespace Trollkarl.Model;

public readonly record struct Link(Id<Clue> ClueId, Id<Secret> SecretId) : IFillable<Link>
{
    public static Link Empty => default;
}
