using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace MyCharMod.MyCharModCode.Patches;

/// <summary>
/// Lucy's battle portrait is narrower than the vanilla characters, so her
/// combat HP bar is also shorter. Feed a temporarily widened bounds rect into
/// the vanilla layout, then restore the visual's real bounds.
/// </summary>
[HarmonyPatch(typeof(NHealthBar), nameof(NHealthBar.UpdateLayoutForCreatureBounds))]
internal static class LucyHealthBarPatch
{
    private const float WidthMultiplier = 1.45f;

    [HarmonyPrefix]
    private static void Prefix(
        NHealthBar __instance,
        Control bounds,
        out Vector2 __state)
    {
        __state = bounds.Size;

        var creature = AccessTools
            .FieldRefAccess<NHealthBar, Creature>("_creature")(__instance);

        if (creature?.Player?.Character
            is not global::MyCharMod.MyCharModCode.Character.MyCharMod)
        {
            return;
        }

        var extra = bounds.Size.X * (WidthMultiplier - 1f);
        bounds.Size = new Vector2(bounds.Size.X + extra, bounds.Size.Y);
        bounds.Position -= new Vector2(extra * 0.5f, 0f);
    }

    [HarmonyPostfix]
    private static void Postfix(Control bounds, Vector2 __state)
    {
        if (__state == Vector2.Zero || bounds.Size == __state)
        {
            return;
        }

        var extra = bounds.Size.X - __state.X;
        bounds.Size = __state;
        bounds.Position += new Vector2(extra * 0.5f, 0f);
    }
}
