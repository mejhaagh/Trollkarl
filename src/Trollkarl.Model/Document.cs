namespace Trollkarl.Model;

public sealed record Document(Mystery Mystery, CluesAndSecrets CluesAndSecrets)
{
    public static Document Empty { get; } = new(Mystery.Empty, CluesAndSecrets.Empty);
}
