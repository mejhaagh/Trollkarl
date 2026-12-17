using Microsoft.AspNetCore.Components;

namespace Trollkarl.Components.Platform;

/// <summary>
/// Shows one view at a time: the home view, or a view opened from it that leads back to it.
/// </summary>
public sealed partial class Navigator<TView>
{
    /// <summary>
    /// The view shown first, and again on going back.
    /// </summary>
    [Parameter, EditorRequired]
    public TView Home { get; set; } = default!;

    [Parameter, EditorRequired]
    public RenderFragment<Navigator<TView>> ChildContent { get; set; } = null!;

    public TView View { get; private set; } = default!;

    public void Open(TView view)
        => Show(view);

    public void Back()
        => Show(Home);

    protected override void OnInitialized()
        => View = Home;

    private void Show(TView view)
    {
        View = view;
        StateHasChanged();
    }
}
