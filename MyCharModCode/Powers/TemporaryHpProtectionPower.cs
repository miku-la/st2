using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// "燃烧的羽毛": Temporary HP is not cleared by damage for the rest of this turn.
/// Removed at the start of the next player turn.
/// </summary>
public class TemporaryHpProtectionPower : MyCharModPower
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

        await PowerCmd.Remove(this);
    }
}
