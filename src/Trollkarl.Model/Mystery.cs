namespace Trollkarl.Model;

public sealed record Mystery(string Title, string Description, string Invitation, string Misdeed) : IFillable<Mystery>
{
    public static Mystery Empty { get; } = new(string.Empty, string.Empty, string.Empty, string.Empty);
}

public static class MysteryExtensions
{
    extension(Mystery mystery)
    {
        /// <summary>
        /// The title as shown to the user, which names an untitled mystery too.
        /// </summary>
        public string ShownTitle
            => string.IsNullOrWhiteSpace(mystery.Title)
                ? "Unnamed mystery"
                : mystery.Title;
    }
}
