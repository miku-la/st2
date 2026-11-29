using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace MyCharMod.MyCharModCode.Mechanics;

/// <summary>
/// Behavior-less tags used by Lucy's equipment cards.
/// </summary>
public static class LucyTags
{
    [CustomEnum]
    public static CardTag Weapon;

    [CustomEnum]
    public static CardTag Armor;
}
