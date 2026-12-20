namespace Trollkarl.Preferences;

/// <summary>
/// How the user wants the mystery printed, the same for every mystery.
/// </summary>
public sealed record PrintoutOptions(bool IncludesEmptyFields, bool HasColoredBackgrounds)
{
    public static PrintoutOptions Default { get; } = new(false, false);
}
