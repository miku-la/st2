using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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
    /// Resolve the card's Displacement keyword after its own effect completes.
    /// This is done in the base wrapper so every Lucy card behaves consistently.
    /// </summary>
    protected sealed override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await OnPlayInternal(choiceContext, cardPlay);

        var hadKeyword = LucyDisplacement.HasDisplacement(this);
        var amount = LucyDisplacement.TakeFromCard(this);
        if (hadKeyword && amount <= 0)
        {
            amount = 1;
        }

        if (amount > 0)
        {
            await EnterDisplacement(choiceContext, amount);
        }
    }

    protected abstract Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay);

    protected static CardSelectorPrefs Prompt(string key, int count = 1) =>
        new(new LocString("card_selection", key), count)
        {
            Cancelable = true
        };

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            var tips = new List<IHoverTip>();

            if (IsWeapon)
            {
                tips.Add(HoverTipFactory.Static(LucyHoverTips.Weapon));
            }

            if (IsArmor)
            {
                tips.Add(HoverTipFactory.Static(LucyHoverTips.Armor));
            }

            if (IsWeapon || IsArmor || DynamicVars.ContainsKey("ArmedPower"))
            {
                tips.Add(HoverTipFactory.FromPower<ArmedPower>());
            }

            var hasDisplacement1 = Keywords.Contains(LucyKeywords.Displacement1);
            var hasDisplacement2 = Keywords.Contains(LucyKeywords.Displacement2);
            if (hasDisplacement2)
            {
                tips.Add(HoverTipFactory.FromKeyword(LucyKeywords.Displacement2));
            }
            else if (hasDisplacement1)
            {
                tips.Add(HoverTipFactory.FromKeyword(LucyKeywords.Displacement1));
            }
            else if (this is LucyAcceleration or LucyHighPriestLegacy)
            {
                tips.Add(HoverTipFactory.FromKeyword(
                    IsUpgraded ? LucyKeywords.Displacement2 : LucyKeywords.Displacement1));
            }
            else if (this is LucyDisplacementStrike
                     or LucyDraw
                     or LucyEmergencyEquip
                     or LucyAmbush
                     or LucyExecute
                     or LucyDeliberation
                     or LucyDarkCross
                     or LucyFrozenDart
                     or LucyWhiteMoonSword)
            {
                tips.Add(HoverTipFactory.FromKeyword(LucyKeywords.Displacement1));
            }

            if (DynamicVars.ContainsKey("HealthLimitPower")
                || this is LucyBerserkerBlood
                || this is LucyStarHand
                || this is LucyFireRebirth)
            {
                tips.Add(HoverTipFactory.FromPower<HealthLimitPower>());
            }

            if (this is LucyRally
                or LucyAvenger
                or LucyAngelRing
                or LucyAngelSword)
            {
                tips.Add(HoverTipFactory.FromPower<TemporaryHpPower>());
            }

            if (this is LucyAngelRing or LucyAngelSword)
            {
                tips.Add(HoverTipFactory.FromPower<TemporaryHpProtectionPower>());
            }

            if (this is LucyBurningFeather)
            {
                tips.Add(HoverTipFactory.FromPower<TemporaryHpPower>());
                tips.Add(HoverTipFactory.FromPower<TemporaryHpProtectionPower>());
            }

            return tips;
        }
    }
}
