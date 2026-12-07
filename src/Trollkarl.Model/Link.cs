namespace Trollkarl.Model;

public readonly record struct Link(Id<Clue> ClueId, Id<Secret> SecretId);
