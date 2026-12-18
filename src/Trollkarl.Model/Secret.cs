namespace Trollkarl.Model;

public sealed record Secret(string Text, bool IsCentral) : IClueOrSecret, IFillable<Secret>
{
    public static Secret Empty { get; } = new(string.Empty, false);
}
