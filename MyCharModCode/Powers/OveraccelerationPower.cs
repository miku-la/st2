using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 超加速（能力）: every third Displacement entry in a turn grants 1 Energy.
/// </summary>
public class OveraccelerationPower : MyCharModPower
{
    private int _entries;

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

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner.Player)
        {
            _entries = 0;
        }

        return Task.CompletedTask;
    }

    private async Task OnDisplacementEntered(
        PlayerChoiceContext choiceContext,
        Creature owner,
        int amount,
        CardModel source)
    {
        if (owner != Owner || Owner.Player == null)
        {
            return;
        }

        _entries++;
        if (_entries < 3)
        {
            return;
        }

        _entries -= 3;
        await PlayerCmd.GainEnergy(1, Owner.Player);
    }
}
