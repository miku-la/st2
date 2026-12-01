using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 迟来的应对: whenever the owner gains Health Limit, damage all enemies.
/// </summary>
public class LateResponsePower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is not HealthLimitPower
            || power.Owner != Owner
            || amount <= 0
            || Owner.CombatState == null)
        {
            return;
        }

        await CreatureCmd.Damage(
            choiceContext,
            Owner.CombatState.GetOpponentsOf(Owner),
            Amount,
            ValueProp.Unpowered,
            Owner,
            null,
            null);
    }
}

