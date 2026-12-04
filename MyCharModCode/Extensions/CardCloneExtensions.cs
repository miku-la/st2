using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace MyCharMod.MyCharModCode.Extensions;

/// <summary>
/// Creates a player-owned clone from either a mutable card instance or a
/// canonical ModelDb card. Canonical cards must be made mutable before cloning.
/// </summary>
public static class CardCloneExtensions
{
    public static CardModel CloneForPlayer(this CardModel card, Player player)
    {
        var source = card.IsMutable
            ? card
            : (CardModel)card.MutableClone();
        return source.CreateCloneForPlayer(player);
    }
}
