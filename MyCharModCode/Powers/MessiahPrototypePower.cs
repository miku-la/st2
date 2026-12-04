using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MyCharMod.MyCharModCode.Cards;

using MyCharMod.MyCharModCode.Extensions;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 弥赛亚刀锋原型: add one Unfinished Phantom Sword to hand each turn.
/// </summary>
public class MessiahPrototypePower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        var token = ModelDb.Card<LucyUnfinishedPhantomSword>()
            .CloneForPlayer(Owner.Player!);
        await CardPileCmd.AddGeneratedCardToCombat(
            token, PileType.Hand, Owner.Player, CardPilePosition.Bottom);
    }
}
