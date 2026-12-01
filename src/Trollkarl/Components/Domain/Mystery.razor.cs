namespace Trollkarl.Components.Domain;

public partial class Mystery
{
    private Task SetTitle(string title)
        => Change(Value with
        {
            Title = title
        });

    private Task SetDescription(string description)
        => Change(Value with
        {
            Description = description
        });
}
