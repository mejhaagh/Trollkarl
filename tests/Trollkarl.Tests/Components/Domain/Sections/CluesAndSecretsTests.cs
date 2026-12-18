using AngleSharp.Dom;
using Bunit.TestDoubles;
using Trollkarl.Components.Domain.Sections;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using CluesAndSecrets = Trollkarl.Components.Domain.Sections.CluesAndSecrets;

namespace Trollkarl.Tests.Components.Domain.Sections;

internal sealed class CluesAndSecretsTests
{
    [Test]
    public void ClickingSecretLinkSelectsSecret()
    {
        using Fixture fixture = new();

        fixture.ClickSecretLink(0);

        Assert.That(fixture.SecretLink(0).GetAttribute("aria-pressed"), Is.EqualTo("true"));
    }

    [Test]
    public void ClickingSelectedLinkClearsSelection()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.SecretLink(0).GetAttribute("aria-pressed"), Is.EqualTo("false"));
    }

    [Test]
    public void ClickingOtherLinkOnSameSideMovesSelection()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickSecretLink(1);

        AssertPressed(fixture.SecretLink(0).GetAttribute("aria-pressed"), fixture.SecretLink(1).GetAttribute("aria-pressed"));
    }

    [Test]
    public void ClickingClueWhileSecretIsSelectedLinksThem()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.Value.IsLinked(fixture.ClueIdAt(3), fixture.SecretIdAt(0)), Is.True);
    }

    [Test]
    public void ClickingSecretWhileClueIsSelectedLinksThem()
    {
        using Fixture fixture = new();
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Value.IsLinked(fixture.ClueIdAt(3), fixture.SecretIdAt(0)), Is.True);
    }

    [Test]
    public void ClickingLinkedClueUnlinksIt()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickClueLink(3);

        Assert.That(fixture.Value.IsLinked(fixture.ClueIdAt(3), fixture.SecretIdAt(0)), Is.False);
    }

    [Test]
    public void SelectionStaysAfterLinking()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.SecretLink(0).GetAttribute("aria-pressed"), Is.EqualTo("true"));
    }

    [Test]
    public void LinkedClueIsMarkedWhileSecretIsSelected()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.ClueLink(3).ClassList, Does.Contain("linked"));
    }

    [Test]
    public void LinkedClueIsNotMarkedWithoutSelection()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.ClueLink(3).ClassList, Does.Not.Contain("linked"));
    }

    [Test]
    public void LinkIsDrawnFromClueLinkToSecretLink()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        AssertConnects(fixture.Connections.Single(), fixture.ClueLink(3).Id, fixture.SecretLink(0).Id);
    }

    [Test]
    public void LinkIsDrawnFaintWithoutSelection()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Faint));
    }

    [Test]
    public void LinkOfSelectedSecretIsHighlighted()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Highlighted));
    }

    [Test]
    public void LinkOfSelectedClueIsHighlighted()
    {
        using Fixture fixture = new();
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Highlighted));
    }

    [Test]
    public void LinkOfOtherSecretStaysFaint()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(1);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Faint));
    }

    [Test]
    public void LinkBetweenCentralClueAndCentralSecretIsBoldInsteadOfFaint()
    {
        using Fixture fixture = new();
        fixture.MarkClueCentral(3);
        fixture.MarkSecretCentral(0);
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Bold));
    }

    [Test]
    public void LinkToNonCentralClueIsNotBold()
    {
        using Fixture fixture = new();
        fixture.MarkSecretCentral(0);
        fixture.ClickSecretLink(0);
        fixture.ClickClueLink(3);

        fixture.ClickSecretLink(0);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Faint));
    }

    [Test]
    public void HighlightedCentralLinkIsBold()
    {
        using Fixture fixture = new();
        fixture.MarkClueCentral(3);
        fixture.MarkSecretCentral(0);
        fixture.ClickSecretLink(0);

        fixture.ClickClueLink(3);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Highlighted.With(CssClass.Bold)));
    }

    [Test]
    public void ClickingOutsideLinkButtonsClearsSelection()
    {
        using Fixture fixture = new();
        fixture.ClickSecretLink(0);

        fixture.ClickOutsideLinkButtons();

        Assert.That(fixture.SecretLink(0).GetAttribute("aria-pressed"), Is.EqualTo("false"));
    }

    [Test]
    public void ClicksOnLinkButtonsDoNotCountAsOutside()
    {
        using Fixture fixture = new();

        var excluded = fixture.ExcludedFromOutsideClicks;

        Assert.That(excluded, Is.EquivalentTo(AllLinkButtonLabels));
    }

    private static IEnumerable<string> AllLinkButtonLabels => Enumerable
        .Range(1, 10)
        .SelectMany(number => new[] { $"Link clue {number}", $"Link secret {number}" });

    private static void AssertConnects(Connection connection, string? from, string? to)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(connection.From.ToString(), Is.EqualTo(from), "from");
            Assert.That(connection.To.ToString(), Is.EqualTo(to), "to");
        }
    }

    private static void AssertPressed(string? first, string? second)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(first, Is.EqualTo("false"), "previous selection");
            Assert.That(second, Is.EqualTo("true"), "new selection");
        }
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly BunitJSModuleInterop _clicks;
        private readonly IRenderedComponent<CluesAndSecrets> _component;

        public Fixture()
        {
            Value = Model.CluesAndSecrets.Empty;
            _clicks = _context.JSInterop.SetupModule("./js/clicks.js");
            _clicks.SetupModule("observeOutside", _ => true);
            _context.Services.AddPlatformServices();
            _context.ComponentFactories.AddStub<ConnectorLane>();
            _component = _context.Render<CluesAndSecrets>(parameters => parameters
                .Bind(component => component.Value, Value, changed => Value = changed));
        }

        public Model.CluesAndSecrets Value { get; private set; }

        public IReadOnlyList<Connection> Connections => _component
            .FindComponent<Stub<ConnectorLane>>()
            .Instance.Parameters
            .Get(lane => lane.Connections);

        public IEnumerable<string?> ExcludedFromOutsideClicks => _component
            .FindAll(OutsideClickSelector)
            .Select(element => element.GetAttribute("aria-label"));

        public void ClickClueLink(int index)
        {
            ClueLink(index).Click();
            RenderLatestValue();
        }

        public void ClickSecretLink(int index)
        {
            SecretLink(index).Click();
            RenderLatestValue();
        }

        public void MarkClueCentral(int index)
        {
            CentralCheckbox($"Clue {index + 1}").Change(true);
            RenderLatestValue();
        }

        public void MarkSecretCentral(int index)
        {
            CentralCheckbox($"Secret {index + 1}").Change(true);
            RenderLatestValue();
        }

        public void ClickOutsideLinkButtons()
            => _component.InvokeAsync(CallBrowserCallback).Wait();

        public IElement ClueLink(int index)
            => _component.Find($"button[aria-label='Link clue {index + 1}']");

        public IElement SecretLink(int index)
            => _component.Find($"button[aria-label='Link secret {index + 1}']");

        public Model.Id<Model.Clue> ClueIdAt(int index)
            => Value.Clues.Keys.ElementAt(index);

        public Model.Id<Model.Secret> SecretIdAt(int index)
            => Value.Secrets.Keys.ElementAt(index);

        public void Dispose()
            => _context.Dispose();

        private string OutsideClickSelector => (string)ObserveOutsideCall.Arguments[0]!;

        private JSRuntimeInvocation ObserveOutsideCall => _clicks.Invocations["observeOutside"].Single();

        private IElement CentralCheckbox(string entryLabel)
            => _component.Find($"input[aria-label='{entryLabel}'] ~ label > input[type='checkbox']");

        private void RenderLatestValue()
            => _component.Render(parameters => parameters.Add(component => component.Value, Value));

        /// <summary>
        /// Calls the click callback by name on the object passed to <c>observeOutside</c>, as the browser does.
        /// </summary>
        private void CallBrowserCallback()
        {
            var reference = ObserveOutsideCall.Arguments[1]!;
            var listener = reference.GetType().GetProperty("Value")!.GetValue(reference)!;
            listener.GetType().GetMethod("Notify")!.Invoke(listener, []);
        }
    }
}
