using Microsoft.AspNetCore.Components;
using Trollkarl.Models;

namespace Trollkarl.Components.Domain;

public partial class SecretsAndClues
{
    [Parameter, EditorRequired]
    public Models.SecretsAndClues Value { get; set; } = Models.SecretsAndClues.Empty;

    [Parameter]
    public EventCallback<Models.SecretsAndClues> ValueChanged { get; set; }

    private static string SecretLabel(int index)
        => $"Secret {index + 1}";

    private static string ClueLabel(int index)
        => $"Clue {index + 1}";

    private Task SetSecretText(int index, string text)
        => UpdateSecret(index, secret => secret with
        {
            Text = text
        });

    private Task SetClueText(int index, string text)
        => UpdateClue(index, clue => clue with
        {
            Text = text
        });

    private Task SetSecretCentral(int index, bool isCentral)
        => UpdateSecret(index, secret => secret with
        {
            IsCentral = isCentral
        });

    private Task SetClueCentral(int index, bool isCentral)
        => UpdateClue(index, clue => clue with
        {
            IsCentral = isCentral
        });

    private Task UpdateSecret(int index, Func<Secret, Secret> update)
        => ValueChanged.InvokeAsync(Value with
        {
            Secrets = Value.Secrets.SetItem(index, update(Value.Secrets[index]))
        });

    private Task UpdateClue(int index, Func<Clue, Clue> update)
        => ValueChanged.InvokeAsync(Value with
        {
            Clues = Value.Clues.SetItem(index, update(Value.Clues[index]))
        });
}
