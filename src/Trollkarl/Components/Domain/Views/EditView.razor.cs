using Microsoft.AspNetCore.Components;
using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Views;

/// <summary>
/// The view in which the working copy's document is edited.
/// </summary>
public sealed partial class EditView
{
    /// <summary>
    /// The mystery's title as shown to the user.
    /// </summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public EventCallback OnOpenPlaceholder { get; set; }

    private Document Document => Value.Document;

    private Task SetMystery(Model.Mystery value)
        => SetDocument(Document with
        {
            Mystery = value
        });

    private Task SetCluesAndSecrets(Model.CluesAndSecrets value)
        => SetDocument(Document with
        {
            CluesAndSecrets = value
        });

    private Task SetDocument(Document value)
        => Change(Value with
        {
            Document = value,
            HasUnsavedChanges = true
        });
}
