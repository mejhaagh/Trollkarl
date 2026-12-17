using Trollkarl.Components.Platform;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class NavigatorTests
{
    private const int Home = 0;
    private const int Child = 1;

    [Test]
    public void NavigatorShowsHomeFirst()
    {
        using BunitContext context = new();

        var navigator = RenderNavigator(context);

        Assert.That(navigator.Find("p").TextContent, Is.EqualTo("View 0"));
    }

    [Test]
    public void OpeningViewShowsIt()
    {
        using BunitContext context = new();
        var navigator = RenderNavigator(context);

        navigator.InvokeAsync(() => navigator.Instance.Open(Child)).Wait();

        Assert.That(navigator.Find("p").TextContent, Is.EqualTo("View 1"));
    }

    [Test]
    public void GoingBackShowsHome()
    {
        using BunitContext context = new();
        var navigator = RenderNavigator(context);
        navigator.InvokeAsync(() => navigator.Instance.Open(Child)).Wait();

        navigator.InvokeAsync(navigator.Instance.Back).Wait();

        Assert.That(navigator.Find("p").TextContent, Is.EqualTo("View 0"));
    }

    private static IRenderedComponent<Navigator<int>> RenderNavigator(BunitContext context)
        => context.Render<Navigator<int>>(parameters => parameters
            .Add(navigator => navigator.Home, Home)
            .Add(navigator => navigator.ChildContent, navigator => $"<p>View {navigator.View}</p>"));
}
