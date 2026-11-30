namespace Trollkarl.Models;

internal sealed record Mystery(string Title, string Description)
{
    public static Mystery Empty { get; } = new(string.Empty, string.Empty);
}
