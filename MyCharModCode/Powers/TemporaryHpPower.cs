using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// "临时体力": heals at combat end, but is cleared by unblocked damage.
/// </summary>
public class TemporaryHpPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != Owner || result.UnblockedDamage <= 0)
        {
            return;
        }

        if (Owner.HasPower<TemporaryHpProtectionPower>())
        {
            return;
        }

        await PowerCmd.Remove(this);
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (Amount <= 0 || Owner.IsDead)
        {
            return;
        }

        var amount = Amount;
        SetAmount(0);
        await CreatureCmd.Heal(Owner, amount);
        await PowerCmd.Remove(this);
    }
}
