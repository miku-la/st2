using MegaCrit.Sts2.Core.Entities.Powers;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// "武装" stacks. Weapon cards consume all stacks to add damage; armor cards consume
/// all stacks to add block.
/// </summary>
public class ArmedPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
}
