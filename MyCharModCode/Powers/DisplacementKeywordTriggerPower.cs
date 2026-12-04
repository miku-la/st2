using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MyCharMod.MyCharModCode.Cards;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// Resolves Displacement keywords on cards that do not inherit LucyCard, such as
/// status cards. LucyCard handles its own keyword after OnPlay.
/// </summary>
public class DisplacementKeywordTriggerPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player
            || cardPlay.Card is LucyCard
            || !LucyDisplacement.HasDisplacement(cardPlay.Card))
        {
            return;
        }

        var amount = LucyDisplacement.TakeFromCard(cardPlay.Card);
        if (amount > 0)
        {
            await LucyDisplacement.EnterState(
                choiceContext, Owner, amount, cardPlay.Card);
        }
    }
}
