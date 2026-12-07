using AngleSharp.Dom;
using Bunit.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Trollkarl.Components.Domain;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Domain;

internal sealed class SecretsAndCluesFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _clicks;
    private readonly IRenderedComponent<SecretsAndClues> _component;

    public SecretsAndCluesFixture()
    {
        Value = Model.SecretsAndClues.Empty;
        _clicks = _context.JSInterop.SetupModule("./js/clicks.js");
        _clicks.SetupModule("observeOutside", _ => true);
        _context.Services.AddSingleton<JsModuleFactory>();
        _context.Services.AddSingleton<Clicks>();
        _context.ComponentFactories.AddStub<ConnectorLane>();
        _component = _context.Render<SecretsAndClues>(parameters => parameters
            .Bind(component => component.Value, Value, changed => Value = changed));
    }

    public Model.SecretsAndClues Value { get; private set; }

    public IReadOnlyList<Connection> Connections => _component
        .FindComponent<Stub<ConnectorLane>>()
        .Instance.Parameters
        .Get(lane => lane.Connections);

    public IEnumerable<string?> ExcludedFromOutsideClicks => _component
        .FindAll(OutsideClickSelector)
        .Select(element => element.GetAttribute("aria-label"));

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

    public void ClickOutsideLinkButtons()
        => _component.InvokeAsync(CallBrowserCallback).Wait();

    public IElement SecretLink(int index)
        => _component.Find($"button[aria-label='Link secret {index + 1}']");

    public IElement ClueLink(int index)
        => _component.Find($"button[aria-label='Link clue {index + 1}']");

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
        listener.GetType().GetMethod("OnClick")!.Invoke(listener, []);
    }
}
