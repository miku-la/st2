using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MyCharMod.MyCharModCode.Mechanics;
using MyCharMod.MyCharModCode.Powers;

namespace MyCharMod.MyCharModCode.Relics;

/// <summary>
/// Lucy's starter relic: at combat start, give a random card in the draw pile
/// Displacement 1 if it does not already have Displacement.
/// </summary>
public class LucyNecklace : MyCharModRelic
{
    private bool _pending;

    public override RelicRarity Rarity => RelicRarity.Starter;

    protected virtual int CardsToDisplace => 1;

    public override Task BeforeCombatStart()
    {
        _pending = !TryApply();
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner)
        {
            return;
        }

        if (!player.Creature.HasPower<DisplacementEntryCounterPower>())
        {
            await PowerCmd.Apply<DisplacementEntryCounterPower>(
                choiceContext, player.Creature, 1, player.Creature, null);
        }

        if (!player.Creature.HasPower<DisplacementKeywordTriggerPower>())
        {
            await PowerCmd.Apply<DisplacementKeywordTriggerPower>(
                choiceContext, player.Creature, 1, player.Creature, null);
        }

        if (!player.Creature.HasPower<TurnDisplacementEntryCounterPower>())
        {
            await PowerCmd.Apply<TurnDisplacementEntryCounterPower>(
                choiceContext, player.Creature, 1, player.Creature, null);
        }

        if (_pending)
        {
            _pending = !TryApply();
        }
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

        for (var i = 0; i < CardsToDisplace && candidates.Count > 0; i++)
        {
            var card = Owner.RunState.Rng.CombatCardSelection.NextItem(candidates);
            if (card == null)
            {
                return false;
            }

            LucyDisplacement.AddToCard(card, 1);
            candidates.Remove(card);
        }

        return true;
    }
}

/// <summary>
/// Orobas-upgraded starter relic: give three random draw-pile cards
/// Displacement 1.
/// </summary>
public class LucyNecklaceUpgraded : LucyNecklace
{
    protected override int CardsToDisplace => 3;
}

