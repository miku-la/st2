using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using MyCharMod.MyCharModCode.Cards;
using MyCharMod.MyCharModCode.Extensions;
using MyCharMod.MyCharModCode.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace MyCharMod.MyCharModCode.Character;

public class MyCharMod : PlaceholderCharacterModel
{
    public const string CharacterId = "MyCharMod";
    
    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 70;
    
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<LucyDisplacementStrike>(),
        ModelDb.Card<LucyAcceleration>(),
        ModelDb.Card<MyCharModStrike>(),
        ModelDb.Card<MyCharModStrike>(),
        ModelDb.Card<MyCharModStrike>(),
        ModelDb.Card<MyCharModStrike>(),
        ModelDb.Card<MyCharModDefend>(),
        ModelDb.Card<MyCharModDefend>(),
        ModelDb.Card<MyCharModDefend>(),
        ModelDb.Card<MyCharModDefend>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<LucyPocketWatch>()
    ];
    
    public override CardPoolModel CardPool => ModelDb.CardPool<MyCharModCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<MyCharModRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<MyCharModPotionPool>();
    
    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets. 
        These are just some of the simplest assets, given some placeholders to differentiate your character with. 
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();

    /// <summary>
    /// Use a static Lucy portrait as the in-combat creature visual.
    /// </summary>
    public override NCreatureVisuals? CreateCustomVisuals()
    {
        return NodeFactory<NCreatureVisuals>.CreateFromResource(
            "character_lucy_battle.png".CharacterUiPath());
    }
}