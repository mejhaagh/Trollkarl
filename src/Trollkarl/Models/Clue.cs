namespace Trollkarl.Models;

internal sealed record Clue(string Text, bool IsCentral)
{
    public static Clue Empty { get; } = new(string.Empty, false);
}
