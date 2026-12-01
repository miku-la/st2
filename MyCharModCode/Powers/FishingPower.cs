using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 钓鱼: the first Skill/Attack with a Displacement description each turn draws.
/// </summary>
public class FishingPower : MyCharModPower
{
    private bool _triggered;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner.Player)
        {
            _triggered = false;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (_triggered
            || cardPlay.Card.Owner != Owner.Player
            || cardPlay.Card.Type is not (CardType.Skill or CardType.Attack)
            || !LucyDisplacement.MentionsDisplacement(cardPlay.Card))
        {
            return;
        }

        _triggered = true;
        await CardPileCmd.Draw(choiceContext, Amount, Owner.Player);
    }
}
