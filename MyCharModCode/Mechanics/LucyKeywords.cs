using BaseLib.Patches.Content;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace MyCharMod.MyCharModCode.Mechanics;

/// <summary>
/// Card keywords and the per-card displacement value.
/// Separate keywords are used so the card can display "位移1" / "位移2".
/// </summary>
public static class LucyKeywords
{
    [CustomEnum("LUCY_DISPLACEMENT_1"), KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Displacement1;

    [CustomEnum("LUCY_DISPLACEMENT_2"), KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Displacement2;

    /// <summary>
    /// The amount of displacement attached to a card in the draw/hand/discard pile.
    /// Stored on the card so card effects can read and consume it.
    /// </summary>
    public static readonly SavedSpireField<CardModel, int> DisplacementAmount =
        new(() => 0, "lucy_displacement");
}
