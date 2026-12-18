using System.Reactive.Disposables;
using Trollkarl.Components.Domain.Linking;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using static Trollkarl.Components.Platform.Types.LinkState;

namespace Trollkarl.Components.Domain.Sections.CluesAndSecrets;

public sealed partial class Editor(Clicks clicks) : IDisposable
{
    private ClueOrSecretSelection _selection = new NoSelection();
    private IDisposable _deselections = Disposable.Empty;

    private IReadOnlyList<Connection> Connections => Value.Links
        .Select(link => link.Connection(LinkClass(link)))
        .ToList();

    public void Dispose()
        => _deselections.Dispose();

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
            _deselections = clicks
                .Outside(CssClass.LinkButton)
                .Subscribe(_ => ClearSelection());
    }

    private static string ClueLabel(int position)
        => $"Clue {position + 1}";

    private static string SecretLabel(int position)
        => $"Secret {position + 1}";

    private static string ClueLinkLabel(int position)
        => $"Link clue {position + 1}";

    private static string SecretLinkLabel(int position)
        => $"Link secret {position + 1}";

    private CssClass LinkClass(Link link)
        => (IsSelected: link.Contains(_selection), IsCentral: Value.IsCentral(link)) switch
        {
            (IsSelected: true, IsCentral: true) => CssClass.Highlighted.With(CssClass.Bold),
            (IsSelected: true, IsCentral: false) => CssClass.Highlighted,
            (IsSelected: false, IsCentral: true) => CssClass.Bold,
            (IsSelected: false, IsCentral: false) => CssClass.Faint
        };

    private LinkState ClueLinkState(Id<Clue> clueId)
        => _selection switch
        {
            _ when _selection.Selects(clueId)
                => Selected,
            SecretSelection selection when Value.IsLinked(clueId, selection.SecretId)
                => Linked,
            _ => Idle
        };

    private LinkState SecretLinkState(Id<Secret> secretId)
        => _selection switch
        {
            _ when _selection.Selects(secretId)
                => Selected,
            ClueSelection selection when Value.IsLinked(selection.ClueId, secretId)
                => Linked,
            _ => Idle
        };

    private Task ClickClueLink(Id<Clue> clueId)
    {
        if (_selection is SecretSelection selection)
            return ToggleLink(clueId, selection.SecretId);

        _selection = _selection.Toggle(clueId);
        return Task.CompletedTask;
    }

    private Task ClickSecretLink(Id<Secret> secretId)
    {
        if (_selection is ClueSelection selection)
            return ToggleLink(selection.ClueId, secretId);

        _selection = _selection.Toggle(secretId);
        return Task.CompletedTask;
    }

    private void ClearSelection()
    {
        _selection = new NoSelection();
        StateHasChanged();
    }

    private Task SetClueText(Id<Clue> clueId, string text)
        => UpdateClue(clueId, clue => clue with
        {
            Text = text
        });

    private Task SetSecretText(Id<Secret> secretId, string text)
        => UpdateSecret(secretId, secret => secret with
        {
            Text = text
        });

    private Task SetClueCentral(Id<Clue> clueId, bool isCentral)
        => UpdateClue(clueId, clue => clue with
        {
            IsCentral = isCentral
        });

    private Task SetSecretCentral(Id<Secret> secretId, bool isCentral)
        => UpdateSecret(secretId, secret => secret with
        {
            IsCentral = isCentral
        });

    private Task ToggleLink(Id<Clue> clueId, Id<Secret> secretId)
        => Change(Value.IsLinked(clueId, secretId)
            ? Value.RemoveLink(clueId, secretId)
            : Value.AddLink(clueId, secretId));

    private Task UpdateClue(Id<Clue> clueId, Func<Clue, Clue> update)
        => Change(Value with
        {
            Clues = Value.Clues.SetItem(clueId, update(Value.Clues[clueId]))
        });

    private Task UpdateSecret(Id<Secret> secretId, Func<Secret, Secret> update)
        => Change(Value with
        {
            Secrets = Value.Secrets.SetItem(secretId, update(Value.Secrets[secretId]))
        });
}
