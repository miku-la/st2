using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace MyCharMod.MyCharModCode.Patches;

/// <summary>
/// Replaces the rest-site camp background with Chrono Ark's forest/bonfire art.
/// The art is inserted behind the resting characters.
/// </summary>
[HarmonyPatch(typeof(NRestSiteRoom), nameof(NRestSiteRoom._Ready))]
internal static class LucyRestSiteBgPatch
{
    private const string BackgroundPath = "res://MyCharMod/images/charui/lucy_rest_bg.png";
    private const string NodeName = "LucyRestSiteBackground";

    [HarmonyPostfix]
    private static void Postfix(NRestSiteRoom __instance)
    {
        var background = __instance.GetNodeOrNull<Control>("BgContainer");
        if (background == null)
        {
            return;
        }

        var old = background.GetNodeOrNull<TextureRect>(NodeName);
        old?.QueueFree();

        var texture = ResourceLoader.Load<Texture2D>(BackgroundPath);
        if (texture == null)
        {
            MainFile.Logger.Info("Lucy rest-site background texture not found.");
            return;
        }

        var rect = new TextureRect
        {
            Name = NodeName,
            Texture = texture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        rect.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        background.AddChild(rect);
        background.MoveChild(rect, 1);
    }
}
