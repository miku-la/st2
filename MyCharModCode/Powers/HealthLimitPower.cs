using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// "体力极限": when unblocked damage is taken, consume up to that many stacks
/// and turn them into Temporary HP.
/// </summary>
public class HealthLimitPower : MyCharModPower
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
        if (target != Owner || result.UnblockedDamage <= 0 || Amount <= 0)
        {
            return;
        }

        var convert = Math.Min(Amount, result.UnblockedDamage);
        if (convert <= 0)
        {
            return;
        }

        SetAmount(Amount - convert);
        var temporaryHp = await PowerCmd.Apply<TemporaryHpPower>(
            choiceContext, Owner, convert, Owner, cardSource);

        // The same unblocked damage clears Temporary HP, unless Burning Feather
        // protects it for this turn.
        if (temporaryHp != null && !Owner.HasPower<TemporaryHpProtectionPower>())
        {
            await PowerCmd.Remove(temporaryHp);
        }
    }
}
