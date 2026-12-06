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
    TargetType target,
    bool showInCardLibrary = true)
    : MyCharModCard(cost, type, rarity, target, showInCardLibrary)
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
        if (Owner.Creature.HasPower<ArmedLockPower>())
        {
            return 0;
        }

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
            var description = GetDescriptionForPile(PileType.None);

            if (IsWeapon)
            {
                tips.Add(HoverTipFactory.Static(LucyHoverTips.Weapon));
            }

            if (IsArmor)
            {
                tips.Add(HoverTipFactory.Static(LucyHoverTips.Armor));
            }

            if (IsWeapon || IsArmor || DynamicVars.ContainsKey("ArmedPower")
                || this is LucyCrownOfThorns
                || description.Contains("武装", StringComparison.OrdinalIgnoreCase)
                || description.Contains("Armed", StringComparison.OrdinalIgnoreCase))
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
            else if (LucyDisplacement.MentionsDisplacement(this))
            {
                tips.Add(HoverTipFactory.FromKeyword(LucyKeywords.Displacement1));
            }

            var hasHealthLimit = DynamicVars.ContainsKey("HealthLimitPower")
                || this is LucyBerserkerBlood
                || this is LucyStarHand
                || this is LucyFireRebirth
                || this is LucyLateResponse
                || description.Contains("体力极限", StringComparison.Ordinal)
                || description.Contains("Health Limit", StringComparison.OrdinalIgnoreCase);
            if (hasHealthLimit)
            {
                tips.Add(HoverTipFactory.FromPower<HealthLimitPower>());
            }

            var hasTemporaryHp = (this is LucyRally
                or LucyAvenger
                or LucyAngelRing
                or LucyAngelSword
                or LucyBurningFeather)
                || description.Contains("临时体力", StringComparison.Ordinal)
                || description.Contains("Temporary HP", StringComparison.OrdinalIgnoreCase);
            if (hasTemporaryHp)
            {
                tips.Add(HoverTipFactory.FromPower<TemporaryHpPower>());
            }

            var protectsTemporaryHp = (this is LucyAngelRing
                or LucyAngelSword
                or LucyBurningFeather)
                || description.Contains("保护你的临时体力", StringComparison.Ordinal)
                || description.Contains("不会因受到伤害而消失", StringComparison.Ordinal)
                || description.Contains("cannot be removed by damage", StringComparison.OrdinalIgnoreCase);
            if (protectsTemporaryHp)
            {
                tips.Add(HoverTipFactory.FromPower<TemporaryHpProtectionPower>());
            }

            return tips;
        }

    }
}
