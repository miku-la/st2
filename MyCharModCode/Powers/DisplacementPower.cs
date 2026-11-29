using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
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
    /// The card that granted this state. Playing it should not immediately remove the state.
    /// </summary>
    public CardModel? AppliedBy { get; set; }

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

        modifiedCost = Math.Max(0m, originalCost - Amount);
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

        if (cardPlay.Card == AppliedBy)
        {
            return;
        }

        if (cardPlay.Card is IDoesNotConsumeDisplacement)
        {
            return;
        }

        await PowerCmd.Remove(this);
    }
}
