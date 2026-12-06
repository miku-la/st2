using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MyCharMod.MyCharModCode.Relics;

namespace MyCharMod.MyCharModCode.Patches;

/// <summary>
/// Makes Orobas's starter-relic refinement offer Lucy's upgraded necklace.
/// </summary>
[HarmonyPatch(typeof(TouchOfOrobas), nameof(TouchOfOrobas.GetUpgradedStarterRelic))]
internal static class LucyOrobasRelicPatch
{
    [HarmonyPostfix]
    private static void Postfix(RelicModel starterRelic, ref RelicModel __result)
    {
        if (starterRelic is LucyNecklace)
        {
            __result = (RelicModel)ModelDb.Relic<LucyNecklaceUpgraded>().ToMutable();
        }
    }
}
