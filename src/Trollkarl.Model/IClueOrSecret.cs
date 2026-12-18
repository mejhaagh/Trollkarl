namespace Trollkarl.Model;

/// <summary>
/// A clue or a secret: a piece of text that the game master can mark as central to the mystery.
/// </summary>
public interface IClueOrSecret
{
    string Text { get; }

    bool IsCentral { get; }
}
