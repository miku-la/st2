using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MyCharMod.MyCharModCode.Powers;

namespace MyCharMod.MyCharModCode.Mechanics;

/// <summary>
/// Utility methods for the "位移" (Displacement) card keyword and player state.
/// </summary>
public static class LucyDisplacement
{
    /// <summary>
    /// Raised after a player enters Displacement. The amount is the number of
    /// layers gained and the source is the card that granted it.
    /// </summary>
    public static event Func<PlayerChoiceContext, Creature, int, CardModel, Task>? StateEntered;

    private static CardKeyword KeywordFor(int amount) =>
        amount >= 2
            ? LucyKeywords.Displacement2
            : LucyKeywords.Displacement1;

    public static int GetAmount(CardModel card) =>
        LucyKeywords.DisplacementAmount[card];

    /// <summary>
    /// Returns the saved amount, or infers it from the visible keyword for
    /// cards whose keyword was defined canonically.
    /// </summary>
    public static int GetAmountOrKeyword(CardModel card)
    {
        var amount = GetAmount(card);
        if (amount > 0)
        {
            return amount;
        }

        if (card.Keywords.Contains(LucyKeywords.Displacement2))
        {
            return 2;
        }

        return card.Keywords.Contains(LucyKeywords.Displacement1) ? 1 : 0;
    }

    public static bool HasDisplacement(CardModel card) =>
        GetAmount(card) > 0
        || card.Keywords.Contains(LucyKeywords.Displacement1)
        || card.Keywords.Contains(LucyKeywords.Displacement2);

    public static bool MentionsDisplacement(CardModel card)
    {
        if (HasDisplacement(card))
        {
            return true;
        }

        var text = card.GetDescriptionForPile(PileType.None);
        return text.Contains("位移", StringComparison.Ordinal)
               || text.Contains("displacement", StringComparison.OrdinalIgnoreCase);
    }

    public static void AddToCard(CardModel card, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        var total = GetAmount(card) + amount;
        LucyKeywords.DisplacementAmount[card] = total;
        card.RemoveKeyword(LucyKeywords.Displacement1);
        card.RemoveKeyword(LucyKeywords.Displacement2);
        card.AddKeyword(KeywordFor(total));
    }

    public static int TakeFromCard(CardModel card)
    {
        var hadOne = card.Keywords.Contains(LucyKeywords.Displacement1);
        var hadTwo = card.Keywords.Contains(LucyKeywords.Displacement2);
        var amount = GetAmount(card);

        LucyKeywords.DisplacementAmount[card] = 0;
        card.RemoveKeyword(LucyKeywords.Displacement1);
        card.RemoveKeyword(LucyKeywords.Displacement2);

        if (amount > 0)
        {
            return amount;
        }

        return hadTwo ? 2 : hadOne ? 1 : 0;
    }

    public static bool IsInDisplacement(Creature creature) =>
        creature.GetPowerAmount<DisplacementPower>() > 0;

    public static async Task EnterState(
        PlayerChoiceContext choiceContext,
        Creature owner,
        int amount,
        CardModel source)
    {
        if (amount <= 0)
        {
            return;
        }

        if (owner.HasPower<BloodMistPower>())
        {
            await PowerCmd.Apply<StrengthPower>(
                choiceContext, owner, 3, owner, source);
            return;
        }

        var existing = owner.GetPower<DisplacementPower>();
        if (existing != null)
        {
            await PowerCmd.Remove(existing);
        }

        var power = await PowerCmd.Apply<DisplacementPower>(
            choiceContext, owner, amount, owner, source)
            ?? owner.GetPower<DisplacementPower>();

        if (power != null)
        {
            power.AppliedBy = source;
            power.SkipNextPlay = true;
        }

        if (owner.HasPower<DisplacementEntryCounterPower>())
        {
            await PowerCmd.Apply<DisplacementEntryCounterPower>(
                choiceContext, owner, 1, owner, source);
        }

        var turnCounter = owner.GetPower<TurnDisplacementEntryCounterPower>();
        if (turnCounter != null)
        {
            turnCounter.Entries++;
        }

        if (StateEntered == null)
        {
            return;
        }

        foreach (var handler in StateEntered.GetInvocationList()
                     .Cast<Func<PlayerChoiceContext, Creature, int, CardModel, Task>>())
        {
            await handler(choiceContext, owner, amount, source);
        }
    }
}

/// <summary>
/// Marker for cards that should not consume the player's Displacement state.
/// </summary>
public interface IDoesNotConsumeDisplacement
{
}
