using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Domain.Sections.Mystery;

/// <summary>
/// The mystery as it is printed: every filled-in field under its label, as in the editor.
/// </summary>
public sealed partial class Printout
{
    [Parameter, EditorRequired]
    public Model.Mystery Value { get; set; } = null!;

    private static bool IsFilled(string text)
        => !string.IsNullOrWhiteSpace(text);
}
