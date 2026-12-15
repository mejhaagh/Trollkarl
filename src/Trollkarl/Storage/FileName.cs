namespace Trollkarl.Storage;

/// <summary>
/// The name of the file a working copy was last loaded from or saved to, or none when it never was.
/// </summary>
public readonly union FileName(NoFileName, KnownFileName);
public sealed record NoFileName;
public sealed record KnownFileName(string Name);

public static class FileNameExtensions
{
    extension(FileName fileName)
    {
        public string NameOr(string fallback)
            => fileName switch
            {
                KnownFileName known => known.Name,
                NoFileName => fallback,
            };
    }
}
