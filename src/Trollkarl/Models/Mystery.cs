namespace Trollkarl.Models;

internal sealed record Mystery(string Title, string Description, SecretsAndClues SecretsAndClues)
{
    public static Mystery Empty { get; } = new(string.Empty, string.Empty, SecretsAndClues.Empty);
}
