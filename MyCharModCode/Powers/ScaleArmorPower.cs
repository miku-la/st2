using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 鳞甲: whenever the owner enters Displacement, gain Block.
/// </summary>
public class ScaleArmorPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        LucyDisplacement.StateEntered += OnDisplacementEntered;
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        LucyDisplacement.StateEntered -= OnDisplacementEntered;
        return Task.CompletedTask;
    }

    private async Task OnDisplacementEntered(
        PlayerChoiceContext choiceContext,
        Creature owner,
        int amount,
        CardModel source)
    {
        if (owner != Owner)
        {
            return;
        }

        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}
