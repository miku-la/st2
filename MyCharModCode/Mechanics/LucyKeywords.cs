using BaseLib.Patches.Content;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace MyCharMod.MyCharModCode.Mechanics;

/// <summary>
/// Card keywords and the per-card displacement value.
/// </summary>
public static class LucyKeywords
{
    [CustomEnum("LUCY_DISPLACEMENT"), KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Displacement;

    /// <summary>
    /// The amount of displacement attached to a card in the draw/hand/discard pile.
    /// Stored on the card so card effects can read and consume it.
    /// </summary>
    public static readonly SavedSpireField<CardModel, int> DisplacementAmount =
        new(() => 0, "lucy_displacement");
}
