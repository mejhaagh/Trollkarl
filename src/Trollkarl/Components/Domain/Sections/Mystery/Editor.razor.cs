namespace Trollkarl.Components.Domain.Sections.Mystery;

public sealed partial class Editor
{
    private Task SetTitle(string value)
        => Change(Value with
        {
            Title = value
        });

    private Task SetDescription(string value)
        => Change(Value with
        {
            Description = value
        });

    private Task SetMisdeed(string value)
        => Change(Value with
        {
            Misdeed = value
        });

    private Task SetInvitation(string value)
        => Change(Value with
        {
            Invitation = value
        });
}
