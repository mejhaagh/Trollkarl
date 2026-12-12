namespace Trollkarl.Model;

public sealed record Mystery(string Title, string Description, string Invitation, string Misdeed)
{
    public static Mystery Empty { get; } = new(string.Empty, string.Empty, string.Empty, string.Empty);
}
