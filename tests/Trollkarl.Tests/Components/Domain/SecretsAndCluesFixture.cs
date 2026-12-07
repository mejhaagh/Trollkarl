using AngleSharp.Dom;
using Bunit.TestDoubles;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;

namespace Trollkarl.Tests.Components.Domain;

internal sealed class SecretsAndCluesFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly IRenderedComponent<SecretsAndClues> _component;

    public SecretsAndCluesFixture()
    {
        Value = Model.SecretsAndClues.Empty;
        _context.ComponentFactories.AddStub<ConnectorLane>();
        _component = _context.Render<SecretsAndClues>(parameters => parameters
            .Bind(component => component.Value, Value, changed => Value = changed));
    }

    public Model.SecretsAndClues Value { get; private set; }

    public IReadOnlyList<Connection> Connections => _component
        .FindComponent<Stub<ConnectorLane>>()
        .Instance.Parameters
        .Get(lane => lane.Connections);

    public void ClickSecretLink(int index)
    {
        SecretLink(index).Click();
        RenderLatestValue();
    }

    public void ClickClueLink(int index)
    {
        ClueLink(index).Click();
        RenderLatestValue();
    }

    public void MarkSecretCentral(int index)
    {
        CentralCheckbox($"Secret {index + 1}").Change(true);
        RenderLatestValue();
    }

    public void MarkClueCentral(int index)
    {
        CentralCheckbox($"Clue {index + 1}").Change(true);
        RenderLatestValue();
    }

    public IElement SecretLink(int index)
        => _component.Find($"button[aria-label='Link secret {index + 1}']");

    public IElement ClueLink(int index)
        => _component.Find($"button[aria-label='Link clue {index + 1}']");

    public void Dispose()
        => _context.Dispose();

    private IElement CentralCheckbox(string entryLabel)
        => _component.Find($"input[aria-label='{entryLabel}'] ~ label > input[type='checkbox']");

    private void RenderLatestValue()
        => _component.Render(parameters => parameters.Add(component => component.Value, Value));
}
