using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MyCharMod.MyCharModCode.Character;
using MyCharMod.MyCharModCode.Extensions;

namespace MyCharMod.MyCharModCode.Potions;

[Pool(typeof(MyCharModPotionPool))]
public abstract class MyCharModPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}