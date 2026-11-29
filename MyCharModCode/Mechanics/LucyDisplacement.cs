using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MyCharMod.MyCharModCode.Powers;

namespace MyCharMod.MyCharModCode.Mechanics;

/// <summary>
/// Utility methods for the "位移" (Displacement) card keyword and player state.
/// </summary>
public static class LucyDisplacement
{
    public static int GetAmount(CardModel card) =>
        LucyKeywords.DisplacementAmount[card];

    public static bool HasDisplacement(CardModel card) =>
        GetAmount(card) > 0 || card.Keywords.Contains(LucyKeywords.Displacement);

    public static void AddToCard(CardModel card, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        LucyKeywords.DisplacementAmount[card] = GetAmount(card) + amount;
        card.AddKeyword(LucyKeywords.Displacement);
    }

    public static int TakeFromCard(CardModel card)
    {
        var amount = GetAmount(card);
        if (amount <= 0 && !card.Keywords.Contains(LucyKeywords.Displacement))
        {
            return 0;
        }

        LucyKeywords.DisplacementAmount[card] = 0;
        card.RemoveKeyword(LucyKeywords.Displacement);
        return amount;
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

        var existing = owner.GetPower<DisplacementPower>();
        if (existing != null)
        {
            await PowerCmd.Remove(existing);
        }

        var power = await PowerCmd.Apply<DisplacementPower>(
            choiceContext, owner, amount, owner, source);

        if (power != null)
        {
            power.AppliedBy = source;
        }
    }
}

/// <summary>
/// Marker for cards that should not consume the player's Displacement state.
/// </summary>
public interface IDoesNotConsumeDisplacement
{
}
