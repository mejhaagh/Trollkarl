namespace Trollkarl.Model;

public sealed record Clue(string Text, bool IsCentral) : IClueOrSecret, IFillable<Clue>
{
    public static Clue Empty { get; } = new(string.Empty, false);
}
