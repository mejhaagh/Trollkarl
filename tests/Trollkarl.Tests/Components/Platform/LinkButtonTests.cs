using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Types;
using static Trollkarl.Components.Platform.Types.LinkState;

namespace Trollkarl.Tests.Components.Platform;

internal sealed class LinkButtonTests
{
    [Test]
    public void ClickingInvokesCallback()
    {
        using BunitContext context = new();
        var clicked = false;
        var button = RenderLinkButton(context, Idle, () => clicked = true);

        button.Find("button").Click();

        Assert.That(clicked, Is.True);
    }

    [Test]
    public void LabelIsAccessibleName()
    {
        using BunitContext context = new();

        var button = RenderLinkButton(context, Idle);

        Assert.That(button.Find("button").GetAttribute("aria-label"), Is.EqualTo("Link entry"));
    }

    [Test]
    public void SelectedButtonIsPressed()
    {
        using BunitContext context = new();

        var button = RenderLinkButton(context, Selected);

        Assert.That(button.Find("button").GetAttribute("aria-pressed"), Is.EqualTo("true"));
    }

    [Test]
    public void IdleButtonIsNotPressed()
    {
        using BunitContext context = new();

        var button = RenderLinkButton(context, Idle);

        Assert.That(button.Find("button").GetAttribute("aria-pressed"), Is.EqualTo("false"));
    }

    [Test]
    public void LinkedButtonIsMarkedLinked()
    {
        using BunitContext context = new();

        var button = RenderLinkButton(context, Linked);

        Assert.That(button.Find("button").ClassList, Does.Contain("linked"));
    }

    [Test]
    public void IdleButtonIsNotMarkedLinked()
    {
        using BunitContext context = new();

        var button = RenderLinkButton(context, Idle);

        Assert.That(button.Find("button").ClassList, Does.Not.Contain("linked"));
    }

    private static IRenderedComponent<LinkButton> RenderLinkButton(BunitContext context, LinkState state)
        => RenderLinkButton(context, state, () => { });

    private static IRenderedComponent<LinkButton> RenderLinkButton(BunitContext context, LinkState state, Action onClick)
        => context.Render<LinkButton>(parameters => parameters
            .Add(button => button.Id, new AnchorId("entry-link"))
            .Add(button => button.Label, "Link entry")
            .Add(button => button.State, state)
            .Add(button => button.OnClick, onClick));
}
