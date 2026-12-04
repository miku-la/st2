using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MyCharMod.MyCharModCode.Mechanics;
using MyCharMod.MyCharModCode.Powers;

using MyCharMod.MyCharModCode.Extensions;

namespace MyCharMod.MyCharModCode.Cards;

// ---------------------------------------------------------------------------
// Blue cards
// Cards whose trigger/counter behavior is still being clarified are not in
// this file yet; see PROJECT_STATE.md for the deferred list.
// ---------------------------------------------------------------------------

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyRally : LucyCard
{
    public LucyRally()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3, ValueProp.Move)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        if (Owner.Creature.HasPower<TemporaryHpPower>())
        {
            await CardPileCmd.Draw(choiceContext, 1, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyFocus : LucyCard
{
    public LucyFocus()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(3)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CardPileCmd.Draw(
            choiceContext,
            DynamicVars.Cards.BaseValue + CurrentDisplacement,
            Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyFireRebirth : LucyCard
{
    public LucyFireRebirth()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("EnergyGain", 2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var limit = Owner.Creature.GetPower<HealthLimitPower>();
        if (limit == null || limit.Amount <= 0)
        {
            return;
        }

        await PowerCmd.Remove(limit);
        await PlayerCmd.GainEnergy(DynamicVars["EnergyGain"].IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["EnergyGain"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyWildernessMelody : LucyCard
{
    public LucyWildernessMelody()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<WeakPower>(2), new PowerVar<VulnerablePower>(1)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var targets = Owner.Creature.CombatState!.GetOpponentsOf(Owner.Creature);
        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            targets,
            DynamicVars.Weak.BaseValue,
            Owner.Creature,
            this);
        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            targets,
            DynamicVars.Vulnerable.BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Weak.UpgradeValueBy(1);
        DynamicVars.Vulnerable.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyCrownOfNature : LucyCard
{
    public LucyCrownOfNature()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Armor];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(11, ValueProp.Move), new PowerVar<HealthLimitPower>(4)];

    public override bool GainsBlock => true;

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var bonus = await ConsumeArmedForBlock();
        await CreatureCmd.GainBlock(
            Owner.Creature,
            DynamicVars.Block.BaseValue + bonus,
            ValueProp.Move,
            cardPlay);
        await PowerCmd.Apply<HealthLimitPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["HealthLimitPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
        DynamicVars["HealthLimitPower"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyInjectMagic : LucyCard
{
    public LucyInjectMagic()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(7, ValueProp.Move), new DynamicVar("Targets", 1)];

    public override bool GainsBlock => true;

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        var count = DynamicVars["Targets"].IntValue;
        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            Prompt("TO_INJECT", count),
            card => card.IsUpgradable
                    && (card.Tags.Contains(LucyTags.Weapon)
                        || card.Tags.Contains(LucyTags.Armor)),
            this);

        foreach (var card in selected)
        {
            card.UpgradeInternal();
            LucyDisplacement.AddToCard(card, 1);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(1);
        DynamicVars["Targets"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyShieldBreaker : LucyCard
{
    public LucyShieldBreaker()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(12, ValueProp.Move)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        if (target.Block > 0)
        {
            await CreatureCmd.LoseBlock(choiceContext, target, target.Block, Owner.Creature);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyDoubleBarrel : LucyCard
{
    public LucyDoubleBarrel()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5, ValueProp.Move)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        var bonus = await ConsumeArmedForDamage() * 2;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .WithHitCount(2)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyKiteFlying : LucyCard
{
    public LucyKiteFlying()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("ArmedGain", 5)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var current = Owner.Creature.GetPower<ArmedPower>()?.Amount ?? 0;
        var gained = current + DynamicVars["ArmedGain"].IntValue;
        var extra = gained / 5 * 3;
        var existing = Owner.Creature.GetPower<ArmedPower>();
        if (existing != null)
        {
            await PowerCmd.Remove(existing);
        }

        await PowerCmd.Apply<ArmedPower>(
            choiceContext,
            Owner.Creature,
            gained + extra,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ArmedGain"].UpgradeValueBy(2);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyHolySwordKarsaga : LucyCard
{
    public LucyHolySwordKarsaga()
        : base(4, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(30, ValueProp.Move)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var bonus = await ConsumeArmedForDamage();
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(11);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyPursuit : LucyCard
{
    public LucyPursuit()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(15, ValueProp.Move), new DynamicVar("EnergyGain", 3)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        if (target.IsDead && !target.IsSecondaryEnemy)
        {
            await PlayerCmd.GainEnergy(DynamicVars["EnergyGain"].IntValue, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5);
        DynamicVars["EnergyGain"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyOveracceleration : LucyCard
{
    public LucyOveracceleration()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var count = Owner.PlayerCombatState!.Hand.Cards
            .Count(LucyDisplacement.MentionsDisplacement);
        await PlayerCmd.GainEnergy(count, Owner);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyTacticalChange : LucyCard
{
    public LucyTacticalChange()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("ExtraDraw", 0)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var cards = Owner.PlayerCombatState!.Hand.Cards
            .Where(LucyDisplacement.HasDisplacement)
            .ToList();

        foreach (var card in cards)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        await CardPileCmd.Draw(
            choiceContext,
            cards.Count + DynamicVars["ExtraDraw"].IntValue,
            Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ExtraDraw"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAvenger : LucyCard
{
    public LucyAvenger()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(15, ValueProp.Move), new DynamicVar("PerTempHp", 2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        var temp = Owner.Creature.GetPowerAmount<TemporaryHpPower>();
        if (temp > 0)
        {
            await PowerCmd.Remove<TemporaryHpPower>(Owner.Creature);
        }

        var bonus = temp * DynamicVars["PerTempHp"].IntValue;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["PerTempHp"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyCamping : LucyCard
{
    public LucyCamping()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("CampCards", 3)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var count = DynamicVars["CampCards"].IntValue;
        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            Prompt("TO_CAMP", count),
            _ => true,
            this);

        foreach (var card in selected)
        {
            LucyDisplacement.AddToCard(card, 1);
            card.GiveSingleTurnRetain();
        }

        PlayerCmd.EndTurn(Owner, canBackOut: true);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CampCards"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyClick : LucyCard
{
    public LucyClick()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("EnergyGain", 1)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var empty = Owner.PlayerCombatState!.Energy == 0;
        await CardPileCmd.Draw(choiceContext, 1, Owner);
        if (empty)
        {
            await PlayerCmd.GainEnergy(DynamicVars["EnergyGain"].IntValue, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["EnergyGain"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyProposal : LucyCard
{
    public LucyProposal()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Displacement", 1)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var selected = await CardSelectCmd.FromCombatPile(
            choiceContext,
            Owner.PlayerCombatState!.DiscardPile,
            Owner,
            Prompt("TO_PROPOSE"),
            _ => true);

        var card = selected.FirstOrDefault();
        if (card == null)
        {
            return;
        }

        LucyDisplacement.AddToCard(card, DynamicVars["Displacement"].IntValue);
        await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Top);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Displacement"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAngelRing : LucyCard
{
    public LucyAngelRing()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(7, ValueProp.Move)];

    public override bool GainsBlock => true;

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<TemporaryHpProtectionPower>(
            choiceContext, Owner.Creature, 2, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAngelSword : LucyCard
{
    public LucyAngelSword()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8, ValueProp.Move)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
        await PowerCmd.Apply<TemporaryHpProtectionPower>(
            choiceContext, Owner.Creature, 2, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAgentGlasses : LucyCard
{
    public LucyAgentGlasses()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var armed = Owner.Creature.GetPower<ArmedPower>();
        if (armed == null || armed.Amount <= 0)
        {
            return;
        }

        var amount = armed.Amount * 2;
        await PowerCmd.Remove(armed);
        await PowerCmd.Apply<ArmedPower>(
            choiceContext, Owner.Creature, amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucySurf : LucyCard
{
    public LucySurf()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("BlockPerCost", 6), new DynamicVar("SpecialBlock", 12)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            Prompt("TO_SURF"),
            _ => true,
            this);

        var card = selected.FirstOrDefault();
        if (card == null)
        {
            return;
        }

        var type = card.Type;
        var cost = Math.Max(0, card.EnergyCost.GetWithModifiers(CostModifiers.All));
        await CardCmd.Exhaust(choiceContext, card);

        var block = type is CardType.Status or CardType.Curse or CardType.Quest
            ? DynamicVars["SpecialBlock"].IntValue
            : DynamicVars["BlockPerCost"].IntValue * Math.Max(cost, 1);

        await CreatureCmd.GainBlock(Owner.Creature, block, ValueProp.Move, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BlockPerCost"].UpgradeValueBy(2);
        DynamicVars["SpecialBlock"].UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucySandcastle : LucyCard
{
    public LucySandcastle()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("EnergyGain", 1)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, 3, Owner);

        if (Owner.PlayerCombatState!.Hand.Cards.Count <= 5)
        {
            await PlayerCmd.GainEnergy(DynamicVars["EnergyGain"].IntValue, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["EnergyGain"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyPickup : LucyCard
{
    public LucyPickup()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var selected = await CardSelectCmd.FromCombatPile(
            choiceContext,
            Owner.PlayerCombatState!.ExhaustPile,
            Owner,
            Prompt("TO_PICKUP"),
            _ => true);

        var card = selected.FirstOrDefault();
        if (card == null)
        {
            return;
        }

        await CardPileCmd.Add(card, PileType.Hand);
        card.EnergyCost.AddThisCombat(1);
        card.AddKeyword(CardKeyword.Ethereal);
        card.AddKeyword(CardKeyword.Exhaust);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyInkBarrier : LucyCard
{
    public LucyInkBarrier()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<InkBarrierPower>(2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<InkBarrierPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["InkBarrierPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["InkBarrierPower"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyStrategize : LucyCard
{
    public LucyStrategize()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<StrategizePower>(4)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<StrategizePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StrategizePower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["StrategizePower"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyMessiahPrototype : LucyCard
{
    public LucyMessiahPrototype()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<MessiahPrototypePower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);

        var token = ModelDb.Card<LucyUnfinishedPhantomSword>()
            .CloneForPlayer(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(
            token, PileType.Hand, Owner, CardPilePosition.Bottom);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}
