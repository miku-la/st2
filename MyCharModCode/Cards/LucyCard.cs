using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MyCharMod.MyCharModCode.Character;
using MyCharMod.MyCharModCode.Mechanics;
using MyCharMod.MyCharModCode.Powers;

namespace MyCharMod.MyCharModCode.Cards;

/// <summary>
/// Shared base class for Lucy's cards.
/// </summary>
public abstract class LucyCard(
    int cost,
    CardType type,
    CardRarity rarity,
    TargetType target)
    : MyCharModCard(cost, type, rarity, target)
{
    protected bool IsWeapon => CanonicalTags.Contains(LucyTags.Weapon);

    protected bool IsArmor => CanonicalTags.Contains(LucyTags.Armor);

    protected int CurrentDisplacement =>
        Owner.Creature.GetPowerAmount<DisplacementPower>();

    protected bool IsInDisplacement => CurrentDisplacement > 0;

    /// <summary>
    /// Consumes all Armed stacks when this card is a weapon, returning the damage bonus.
    /// </summary>
    protected async Task<int> ConsumeArmedForDamage()
    {
        if (!IsWeapon)
        {
            return 0;
        }

        return await ConsumeArmed();
    }

    /// <summary>
    /// Consumes all Armed stacks when this card is armor, returning the block bonus.
    /// </summary>
    protected async Task<int> ConsumeArmedForBlock()
    {
        if (!IsArmor)
        {
            return 0;
        }

        return await ConsumeArmed();
    }

    private async Task<int> ConsumeArmed()
    {
        var power = Owner.Creature.GetPower<ArmedPower>();
        if (power == null || power.Amount <= 0)
        {
            return 0;
        }

        var amount = power.Amount;
        await PowerCmd.Remove(power);
        return amount;
    }

    protected async Task EnterDisplacement(PlayerChoiceContext choiceContext, int amount = 1)
    {
        await LucyDisplacement.EnterState(choiceContext, Owner.Creature, amount, this);
    }

    /// <summary>
    /// Cards that received the Displacement keyword from another effect enter
    /// Displacement after they are played.
    /// </summary>
    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card != this)
        {
            return;
        }

        var amount = LucyDisplacement.TakeFromCard(this);
        if (amount > 0)
        {
            await EnterDisplacement(choiceContext, amount);
        }
    }

    protected static CardSelectorPrefs Prompt(string key, int count = 1) =>
        new(new LocString("card_selection", key), count)
        {
            Cancelable = true
        };
}
