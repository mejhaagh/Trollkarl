namespace Trollkarl.Models;

public sealed record Secret(string Text, bool IsCentral)
{
    public static Secret Empty { get; } = new(string.Empty, false);
}
