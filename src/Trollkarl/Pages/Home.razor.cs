using JetBrains.Annotations;

namespace Trollkarl.Pages;

[UsedImplicitly]
public sealed partial class Home
{
    private union View(Editing, Placeholder);
    private sealed record Editing;
    private sealed record Placeholder;
}
