namespace Trollkarl.Components.Platform.Types;

/// <summary>
/// A file the user picked: its name and its content, readable until the handler that receives it returns.
/// </summary>
public sealed record OpenedFile(string Name, Stream Content);
