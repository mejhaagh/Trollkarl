using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Components.Platform;

/// <summary>
/// A button that opens the browser's print dialog for the page.
/// </summary>
public sealed partial class PrintButton(PrintDialogs printDialogs)
{
    private Task Print()
        => printDialogs.Show();
}
