using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MyCharMod.MyCharModCode.Character;

namespace MyCharMod.MyCharModCode.Patches;

/// <summary>
/// Replaces the vanilla character-select background for Lucy with the
/// full-screen official artwork. This avoids shipping a .tscn scene.
/// </summary>
[HarmonyPatch(typeof(NCharacterSelectScreen), nameof(NCharacterSelectScreen.SelectCharacter))]
internal static class LucyCharacterSelectBgPatch
{
    private const string BackgroundPath = "res://MyCharMod/images/charui/lucy_char_select_bg.png";
    private const string NodeName = "LucyCharacterSelectBackground";

    [HarmonyPostfix]
    private static void Postfix(NCharacterSelectScreen __instance, NCharacterSelectButton charSelectButton)
    {
        if (charSelectButton?.Character is not global::MyCharMod.MyCharModCode.Character.MyCharMod)
        {
            return;
        }

        var background = __instance.GetNodeOrNull<Control>("AnimatedBg");
        if (background == null)
        {
            return;
        }

        var old = background.GetNodeOrNull<TextureRect>(NodeName);
        old?.QueueFree();

        var texture = ResourceLoader.Load<Texture2D>(BackgroundPath);
        if (texture == null)
        {
            MainFile.Logger.Info("Lucy character-select background texture not found.");
            return;
        }

        var rect = new TextureRect
        {
            Name = NodeName,
            Texture = texture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        rect.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        background.AddChild(rect);
    }
}
