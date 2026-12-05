using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace MyCharMod.MyCharModCode.Patches;

/// <summary>
/// Lucy's battle portrait is narrower than the vanilla characters, so her
/// combat HP bar is also shorter. Widen it while keeping it centered.
/// </summary>
[HarmonyPatch(typeof(NHealthBar), nameof(NHealthBar.UpdateLayoutForCreatureBounds))]
internal static class LucyHealthBarPatch
{
    private const float WidthMultiplier = 1.45f;

    [HarmonyPostfix]
    private static void Postfix(NHealthBar __instance)
    {
        var creature = AccessTools
            .FieldRefAccess<NHealthBar, Creature>("_creature")(__instance);

        if (creature?.Player?.Character
            is not global::MyCharMod.MyCharModCode.Character.MyCharMod)
        {
            return;
        }

        var oldSize = __instance.HpBarContainer.Size;
        var newSize = new Vector2(oldSize.X * WidthMultiplier, oldSize.Y);

        var setSize = AccessTools.Method(
            typeof(NHealthBar), "SetHpBarContainerSizeWithOffsetsImmediately");
        if (setSize == null)
        {
            return;
        }

        setSize.Invoke(__instance, [newSize]);

        // Keep the widened bar centered on the creature.
        __instance.HpBarContainer.GlobalPosition -= new Vector2(
            (newSize.X - oldSize.X) * 0.5f, 0);
    }
}
