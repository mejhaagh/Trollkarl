using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Linking;

/// <summary>
/// The link buttons of clues and secrets are the anchors that connections are drawn between.
/// </summary>
internal static class Anchors
{
    extension(Id<Clue> clueId)
    {
        public AnchorId ToAnchorId()
            => new($"clue-link-{clueId.Value}");
    }

    extension(Id<Secret> secretId)
    {
        public AnchorId ToAnchorId()
            => new($"secret-link-{secretId.Value}");
    }

    extension(Link link)
    {
        public Connection Connection(CssClass cssClass) => new(
                link.ClueId.ToAnchorId(),
                link.SecretId.ToAnchorId(),
                cssClass);
    }
}
