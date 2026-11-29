using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Relics;

/// <summary>
/// Lucy's starter relic: at combat start, give a random card in the draw pile
/// Displacement 1 if it does not already have Displacement.
/// </summary>
public class LucyPocketWatch : MyCharModRelic
{
    private bool _pending;

    public override RelicRarity Rarity => RelicRarity.Starter;

    public override Task BeforeCombatStart()
    {
        _pending = !TryApply();
        return Task.CompletedTask;
    }

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (_pending)
        {
            _pending = !TryApply();
        }

        return Task.CompletedTask;
    }

    private bool TryApply()
    {
        var drawPile = Owner.PlayerCombatState?.DrawPile.Cards;
        if (drawPile == null || drawPile.Count == 0)
        {
            return false;
        }

        var candidates = drawPile
            .Where(card => !LucyDisplacement.HasDisplacement(card))
            .ToList();

        if (candidates.Count == 0)
        {
            return true;
        }

        var card = Owner.RunState.Rng.CombatCardSelection.NextItem(candidates);
        if (card == null)
        {
            return false;
        }

        LucyDisplacement.AddToCard(card, 1);
        return true;
    }
}
