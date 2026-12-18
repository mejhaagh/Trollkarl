using Bunit.TestDoubles;
using Microsoft.AspNetCore.Components;
using Trollkarl.Components.Domain.Sections.CluesAndSecrets;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;

namespace Trollkarl.Tests.Components.Domain.Sections.CluesAndSecrets;

internal sealed class ColumnsTests
{
    private static readonly Link ClueToSecret = new(new Id<Clue>(3), new Id<Secret>(0));

    [Test]
    public void CluesAreLabelledByPosition()
    {
        using Fixture fixture = new();

        Assert.That(fixture.ClueLabels, Is.EqualTo(Labels("Clue")));
    }

    [Test]
    public void SecretsAreLabelledByPosition()
    {
        using Fixture fixture = new();

        Assert.That(fixture.SecretLabels, Is.EqualTo(Labels("Secret")));
    }

    [Test]
    public void LinkIsDrawnFromClueAnchorToSecretAnchor()
    {
        using Fixture fixture = new();

        AssertConnects(fixture.Connections.Single(), "clue-link-3", "secret-link-0");
    }

    [Test]
    public void LinkIsDrawnFaint()
    {
        using Fixture fixture = new();

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Faint));
    }

    [Test]
    public void HighlightedLinkIsDrawnHighlighted()
    {
        using Fixture fixture = new(isHighlighted: true);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Highlighted));
    }

    [Test]
    public void LinkBetweenCentralClueAndCentralSecretIsBoldInsteadOfFaint()
    {
        using Fixture fixture = new(isClueCentral: true, isSecretCentral: true);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Bold));
    }

    [Test]
    public void LinkToNonCentralClueIsNotBold()
    {
        using Fixture fixture = new(isSecretCentral: true);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Faint));
    }

    [Test]
    public void HighlightedCentralLinkIsBold()
    {
        using Fixture fixture = new(isClueCentral: true, isSecretCentral: true, isHighlighted: true);

        Assert.That(fixture.Connections.Single().CssClass, Is.EqualTo(CssClass.Highlighted.With(CssClass.Bold)));
    }

    private static IEnumerable<string> Labels(string kind) => Enumerable
        .Range(1, 10)
        .Select(number => $"{kind} {number}");

    private static void AssertConnects(Connection connection, string from, string to)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(connection.From.ToString(), Is.EqualTo(from), "from");
            Assert.That(connection.To.ToString(), Is.EqualTo(to), "to");
        }
    }

    private sealed class Fixture : IDisposable
    {
        private readonly BunitContext _context = new();
        private readonly IRenderedComponent<Columns> _component;

        public Fixture(bool isClueCentral = false, bool isSecretCentral = false, bool isHighlighted = false)
        {
            var empty = Model.CluesAndSecrets.Empty;
            var value = empty with
            {
                Clues = empty.Clues.SetItem(ClueToSecret.ClueId, Clue.Empty with { IsCentral = isClueCentral }),
                Secrets = empty.Secrets.SetItem(ClueToSecret.SecretId, Secret.Empty with { IsCentral = isSecretCentral }),
                Links = [ClueToSecret]
            };
            IReadOnlySet<Link> highlightedLinks = isHighlighted
                ? new HashSet<Link> { ClueToSecret }
                : new HashSet<Link>();
            _context.ComponentFactories.AddStub<ConnectorLane>();
            _component = _context.Render<Columns>(parameters => parameters
                .Add(columns => columns.Value, value)
                .Add(columns => columns.HighlightedLinks, highlightedLinks)
                .Add(columns => columns.ClueTemplate, entry => LabelOf("clue", entry.Label))
                .Add(columns => columns.SecretTemplate, entry => LabelOf("secret", entry.Label)));
        }

        public IEnumerable<string> ClueLabels => LabelsOf("clue");

        public IEnumerable<string> SecretLabels => LabelsOf("secret");

        public IReadOnlyList<Connection> Connections => _component
            .FindComponent<Stub<ConnectorLane>>()
            .Instance.Parameters
            .Get(lane => lane.Connections);

        public void Dispose()
            => _context.Dispose();

        private static RenderFragment LabelOf(string kind, string label)
            => builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "class", kind);
                builder.AddContent(2, label);
                builder.CloseElement();
            };

        private IEnumerable<string> LabelsOf(string kind) => _component
            .FindAll($"span.{kind}")
            .Select(element => element.TextContent);
    }
}
