namespace Trollkarl.Components.Platform.Types;

/// <summary>
/// The name of a CSS class from <c>app.css</c>, or several names separated by spaces.
/// </summary>
public readonly record struct CssClass(string Value)
{
    public static CssClass Bold { get; } = new("bold");

    public static CssClass Faint { get; } = new("faint");

    public static CssClass Highlighted { get; } = new("highlighted");

    public static CssClass Linked { get; } = new("linked");

    public CssClass With(CssClass other)
        => new($"{Value} {other.Value}");

    public override string ToString()
        => Value;
}
