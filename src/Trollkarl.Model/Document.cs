namespace Trollkarl.Model;

public sealed record Document(Mystery Mystery, SecretsAndClues SecretsAndClues)
{
    public static Document Empty { get; } = new(Mystery.Empty, SecretsAndClues.Empty);
}
