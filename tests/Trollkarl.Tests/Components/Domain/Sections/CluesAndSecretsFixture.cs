using AngleSharp.Dom;
using Bunit.TestDoubles;
using Trollkarl.Components.Domain.Sections;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Services;

namespace Trollkarl.Tests.Components.Domain.Sections;

internal sealed class CluesAndSecretsFixture : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly BunitJSModuleInterop _clicks;
    private readonly IRenderedComponent<CluesAndSecrets> _component;

    public CluesAndSecretsFixture()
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
