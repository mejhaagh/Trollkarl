using Microsoft.AspNetCore.Components;
using Trollkarl.Model;

namespace Trollkarl.Components.Domain.Views;

/// <summary>
/// The view in which the working copy's document is shown as it will be printed.
/// </summary>
public sealed partial class PrintoutView() : DocumentView("Printout")
{
    [Parameter, EditorRequired]
    public EventCallback OnBack { get; set; }

    private Document Document => WorkingCopy.Document;
}
