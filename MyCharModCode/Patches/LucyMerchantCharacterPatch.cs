using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace MyCharMod.MyCharModCode.Patches;

/// <summary>
/// Replaces the standard shopkeeper's animated character with Lucy's
/// full-body portrait.
/// </summary>
[HarmonyPatch(typeof(NMerchantCharacter), nameof(NMerchantCharacter._Ready))]
internal static class LucyMerchantCharacterPatch
{
    private const string TexturePath =
        "res://MyCharMod/images/charui/character_lucy_merchant.png";

    [HarmonyPostfix]
    private static void Postfix(NMerchantCharacter __instance)
    {
        if (__instance.GetNodeOrNull<Sprite2D>("LucyMerchantSprite") != null)
        {
            return;
        }

        var texture = ResourceLoader.Load<Texture2D>(TexturePath);
        if (texture == null)
        {
            MainFile.Logger.Info("Lucy merchant portrait texture not found.");
            return;
        }

        // Hide the placeholder Spine character, but keep it alive so its
        // animation state and scene references remain valid.
        foreach (var child in __instance.GetChildren())
        {
            if (child is Node2D node)
            {
                node.Visible = false;
            }
        }

        var sprite = new Sprite2D
        {
            Name = "LucyMerchantSprite",
            Texture = texture,
            Centered = false,
            Position = new Vector2(-165, -495),
            Scale = new Vector2(0.55f, 0.55f),
            TextureFilter = CanvasItem.TextureFilterEnum.Linear,
        };
        __instance.AddChild(sprite);
    }
}
