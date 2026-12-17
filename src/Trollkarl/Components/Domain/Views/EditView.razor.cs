using Microsoft.AspNetCore.Components;
using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Views;

/// <summary>
/// The view in which the working copy's document is edited.
/// </summary>
public sealed partial class EditView() : DocumentView("Editing")
{
    [Parameter, EditorRequired]
    public EventCallback OnOpenPlaceholder { get; set; }

    private string MysteryTitle => Document.Mystery.ShownTitle;

    private Document Document => WorkingCopy.Document;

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
        => Change(WorkingCopy with
        {
            Document = value,
            HasUnsavedChanges = true
        });
}
