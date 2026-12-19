using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Domain.Sections.Mystery;

/// <summary>
/// The mystery as it is printed: its title and every filled-in field.
/// </summary>
public sealed partial class Printout
{
    [Parameter, EditorRequired]
    public Model.Mystery Value { get; set; } = null!;

    private static bool IsFilled(string text)
        => !string.IsNullOrWhiteSpace(text);
}
