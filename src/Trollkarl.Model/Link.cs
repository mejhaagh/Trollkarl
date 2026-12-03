namespace Trollkarl.Model;

public readonly record struct Link(Id<Secret> SecretId, Id<Clue> ClueId);
