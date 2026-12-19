using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Domain.Sections.CluesAndSecrets;

/// <summary>
/// The printed entry of a clue or secret, left out when it has no text.
/// </summary>
public sealed partial class ClueOrSecretPrintout<T>
{
    [Parameter, EditorRequired]
    public Entry<T> Entry { get; set; } = null!;

    private bool IsFilled => !string.IsNullOrWhiteSpace(Entry.Value.Text);
}
