using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 复制: copy the first card with a Displacement keyword played each turn.
/// </summary>
public class CopyPower : MyCharModPower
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
            || !LucyDisplacement.HasDisplacement(cardPlay.Card))
        {
            return;
        }

        _triggered = true;
        var copy = cardPlay.Card.CreateCloneForPlayer(Owner.Player!);
        await CardPileCmd.AddGeneratedCardToCombat(
            copy, PileType.Hand, Owner.Player, CardPilePosition.Bottom);
    }
}
