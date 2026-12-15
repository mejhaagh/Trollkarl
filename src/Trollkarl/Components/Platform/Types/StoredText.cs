namespace Trollkarl.Components.Platform.Types;

/// <summary>
/// The text kept under a key in the browser's local storage, or none when nothing is kept there.
/// </summary>
public readonly union StoredText(NoStoredText, KnownStoredText);
public sealed record NoStoredText;
public sealed record KnownStoredText(string Text);
