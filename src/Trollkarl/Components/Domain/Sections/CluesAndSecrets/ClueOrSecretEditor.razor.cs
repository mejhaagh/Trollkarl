using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Platform.Types;
using static Trollkarl.Components.Platform.Types.LinkState;

namespace Trollkarl.Components.Domain.Sections.CluesAndSecrets;

/// <summary>
/// The editable entry of a clue or secret, with its central check box and link button.
/// </summary>
public sealed partial class ClueOrSecretEditor<T>
{
    [Parameter, EditorRequired]
    public Entry<T> Entry { get; set; } = null!;

    [Parameter]
    public EventCallback<string> TextChanged { get; set; }

    [Parameter]
    public EventCallback<bool> IsCentralChanged { get; set; }

    [Parameter]
    public LinkState LinkState { get; set; } = Idle;

    [Parameter]
    public EventCallback OnLinkClick { get; set; }

    [Parameter, EditorRequired]
    public LinkSide LinkSide { get; set; }

    private string LinkLabel => $"Link {Entry.Label.ToLowerInvariant()}";
}
