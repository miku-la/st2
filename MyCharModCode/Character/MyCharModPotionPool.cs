using BaseLib.Abstracts;
using MyCharMod.MyCharModCode.Extensions;
using Godot;

namespace MyCharMod.MyCharModCode.Character;

public class MyCharModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => MyCharMod.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}