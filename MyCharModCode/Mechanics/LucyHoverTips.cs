using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.HoverTips;

namespace MyCharMod.MyCharModCode.Mechanics;

/// <summary>
/// Static hover tips for card tags that do not have a power/card model.
/// Localization lives in static_hover_tips.json.
/// </summary>
public static class LucyHoverTips
{
    [CustomEnum]
    public static StaticHoverTip Weapon;

    [CustomEnum]
    public static StaticHoverTip Armor;
}
