using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace MyCharMod.MyCharModCode.Extensions;

/// <summary>
/// Creates a player-owned card from either a mutable card instance or a
/// canonical ModelDb card. Canonical cards are created through the
/// combat/run card factory, matching the game's own generation effects.
/// </summary>
public static class CardCloneExtensions
{
    public static CardModel CloneForPlayer(this CardModel card, Player player)
    {
        if (card.IsMutable)
        {
            return card.CreateCloneForPlayer(player);
        }

        var combatState = player.Creature?.CombatState;
        if (combatState != null)
        {
            return combatState.CreateCard(card, player);
        }

        return player.RunState.CreateCard(card, player);
    }
}
