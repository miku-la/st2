using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MyCharMod.MyCharModCode.Powers;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 墨水保护罩: gain Health Limit at the start of each turn.
/// </summary>
public class InkBarrierPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        await PowerCmd.Apply<HealthLimitPower>(
            choiceContext, Owner, Amount, Owner, null);
    }
}
