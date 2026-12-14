namespace Trollkarl.Model.Storage;

/// <summary>
/// The outcome of loading a document: the document, or the reason it could not be loaded.
/// </summary>
public readonly union LoadResult(Loaded, Failed);

public sealed record Loaded(Document Document);

public sealed record Failed(string Reason);
