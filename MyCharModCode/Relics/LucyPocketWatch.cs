using MegaCrit.Sts2.Core.Entities.Relics;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Relics;

/// <summary>
/// Lucy's starter relic: at combat start, give a random card in the draw pile
/// Displacement 1 if it does not already have Displacement.
/// </summary>
public class LucyPocketWatch : MyCharModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override Task BeforeCombatStart()
    {
        var drawPile = Owner.PlayerCombatState?.DrawPile.Cards;
        if (drawPile == null || drawPile.Count == 0)
        {
            return Task.CompletedTask;
        }

        var candidates = drawPile
            .Where(card => !LucyDisplacement.HasDisplacement(card))
            .ToList();

        if (candidates.Count == 0)
        {
            return Task.CompletedTask;
        }

        var card = Owner.RunState.Rng.CombatCardSelection.NextItem(candidates);
        if (card != null)
        {
            LucyDisplacement.AddToCard(card, 1);
        }

        return Task.CompletedTask;
    }
}
