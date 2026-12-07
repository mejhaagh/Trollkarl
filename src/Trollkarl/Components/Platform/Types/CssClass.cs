namespace Trollkarl.Components.Platform.Types;

/// <summary>
/// The name of a CSS class from <c>app.css</c>.
/// </summary>
public readonly record struct CssClass(string Value)
{
    public static CssClass Faint { get; } = new("faint");

    public override string ToString()
        => Value;
}
