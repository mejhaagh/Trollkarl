using System.Collections.Immutable;

namespace Trollkarl.Models;

internal sealed record Mystery(string Title, string Description, ImmutableList<Secret> Secrets)
{
    public static Mystery Empty { get; } = new(
        string.Empty,
        string.Empty,
        [.. Enumerable.Repeat(Secret.Empty, 10)]);
}
