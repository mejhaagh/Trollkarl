namespace Trollkarl.Model;

/// <summary>
/// A structure that starts out empty and is filled in later.
/// </summary>
public interface IFillable<T>
    where T : IFillable<T>
{
    static abstract T Empty { get; }
}
