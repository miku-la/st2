using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 运筹帷幄: gain Armed at the start of each turn.
/// </summary>
public class StrategizePower : MyCharModPower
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

        await PowerCmd.Apply<ArmedPower>(
            choiceContext, Owner, Amount, Owner, null);
    }
}
