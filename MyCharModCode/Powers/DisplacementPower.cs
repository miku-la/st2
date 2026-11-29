using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MyCharMod.MyCharModCode.Cards;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// Player state granted by the "位移" card keyword.
/// The next card played costs less; after it is played the state is removed.
/// </summary>
public class DisplacementPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>
    /// The card that granted this state. Kept for debugging/inspection.
    /// </summary>
    public CardModel? AppliedBy { get; set; }

    /// <summary>
    /// The AfterCardPlayed hook runs once for the card that granted this
    /// state. Skip that first event, then consume the state on the next card.
    /// </summary>
    public bool SkipNextPlay { get; set; }

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card.Owner?.Creature != Owner)
        {
            return false;
        }

        var reduction = card is LucyWhiteMoonSword ? Amount * 2 : Amount;
        modifiedCost = Math.Max(0m, originalCost - reduction);
        return true;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player)
        {
            return;
        }

        if (SkipNextPlay)
        {
            SkipNextPlay = false;
            return;
        }

        if (cardPlay.Card is IDoesNotConsumeDisplacement)
        {
            return;
        }

        await PowerCmd.Remove(this);
    }
}
