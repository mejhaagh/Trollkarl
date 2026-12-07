using System.Reactive.Disposables;
using Trollkarl.Components.Domain.Linking;
using Trollkarl.Components.Platform;
using Trollkarl.Components.Platform.Connectors;
using Trollkarl.Components.Platform.Services;
using Trollkarl.Components.Platform.Types;
using Trollkarl.Model;
using static Trollkarl.Components.Platform.LinkState;

namespace Trollkarl.Components.Domain;

public partial class CluesAndSecrets(Clicks clicks) : IDisposable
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

    private static string ClueLabel(int index)
        => $"Clue {index + 1}";

    private static string SecretLabel(int index)
        => $"Secret {index + 1}";

    private static string ClueLinkLabel(int index)
        => $"Link clue {index + 1}";

    private static string SecretLinkLabel(int index)
        => $"Link secret {index + 1}";

    private static AnchorId ClueAnchor(int index)
        => new Id<Clue>(index).ToAnchorId();

    private static AnchorId SecretAnchor(int index)
        => new Id<Secret>(index).ToAnchorId();

    private CssClass LinkClass(Link link)
        => (IsSelected: link.Contains(_selection), IsCentral: Value.IsCentral(link)) switch
        {
            (IsSelected: true, IsCentral: true) => CssClass.Highlighted.With(CssClass.Bold),
            (IsSelected: true, IsCentral: false) => CssClass.Highlighted,
            (IsSelected: false, IsCentral: true) => CssClass.Bold,
            (IsSelected: false, IsCentral: false) => CssClass.Faint
        };

    private LinkState ClueLinkState(int index)
    {
        Id<Clue> clueId = new(index);
        return _selection switch
        {
            _ when _selection.Selects(clueId)
                => Selected,
            SecretSelection selection when Value.IsLinked(clueId, selection.SecretId)
                => Linked,
            _ => Idle
        };
    }

    private LinkState SecretLinkState(int index)
    {
        Id<Secret> secretId = new(index);
        return _selection switch
        {
            _ when _selection.Selects(secretId)
                => Selected,
            ClueSelection selection when Value.IsLinked(selection.ClueId, secretId)
                => Linked,
            _ => Idle
        };
    }

    private Task ClickClueLink(int index)
    {
        Id<Clue> clueId = new(index);
        if (_selection is SecretSelection selection)
            return ToggleLink(clueId, selection.SecretId);

        _selection = _selection.Toggle(clueId);
        return Task.CompletedTask;
    }

    private Task ClickSecretLink(int index)
    {
        Id<Secret> secretId = new(index);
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

    private Task SetClueText(int index, string text)
        => UpdateClue(index, clue => clue with
        {
            Text = text
        });

    private Task SetSecretText(int index, string text)
        => UpdateSecret(index, secret => secret with
        {
            Text = text
        });

    private Task SetClueCentral(int index, bool isCentral)
        => UpdateClue(index, clue => clue with
        {
            IsCentral = isCentral
        });

    private Task SetSecretCentral(int index, bool isCentral)
        => UpdateSecret(index, secret => secret with
        {
            IsCentral = isCentral
        });

    private Task ToggleLink(Id<Clue> clueId, Id<Secret> secretId)
        => Change(Value.IsLinked(clueId, secretId)
            ? Value.RemoveLink(clueId, secretId)
            : Value.AddLink(clueId, secretId));

    private Task UpdateClue(int index, Func<Clue, Clue> update)
        => Change(Value with
        {
            Clues = Value.Clues.SetItem(index, update(Value.Clues[index]))
        });

    private Task UpdateSecret(int index, Func<Secret, Secret> update)
        => Change(Value with
        {
            Secrets = Value.Secrets.SetItem(index, update(Value.Secrets[index]))
        });
}
