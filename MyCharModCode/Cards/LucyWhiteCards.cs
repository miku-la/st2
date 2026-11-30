using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MyCharMod.MyCharModCode.Mechanics;
using MyCharMod.MyCharModCode.Powers;

namespace MyCharMod.MyCharModCode.Cards;

// ---------------------------------------------------------------------------
// Starter uniques
// ---------------------------------------------------------------------------

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyDisplacementStrike : LucyCard
{
    public LucyDisplacementStrike()
        : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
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

        var damage = DynamicVars.Damage.BaseValue;
        await DamageCmd.Attack(damage)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        if (IsInDisplacement)
        {
            await DamageCmd.Attack(damage)
                .FromCard(this, cardPlay)
                .Targeting(target)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAcceleration : LucyCard
{
    public LucyAcceleration()
        : base(0, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Displacement", 1), new CardsVar(2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            Prompt("TO_DISPLACE"),
            card => !LucyDisplacement.HasDisplacement(card),
            this);

        var card = selected.FirstOrDefault();
        if (card != null)
        {
            LucyDisplacement.AddToCard(card, DynamicVars["Displacement"].IntValue);
        }

        if (IsInDisplacement)
        {
            await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Displacement"].UpgradeValueBy(1);
    }
}

// ---------------------------------------------------------------------------
// White cards
// ---------------------------------------------------------------------------

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyDraw : LucyCard, IDoesNotConsumeDisplacement
{
    public LucyDraw()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyEmergencyEquip : LucyCard
{
    public LucyEmergencyEquip()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Armor];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(7, ValueProp.Move)];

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
        await EnterDisplacement(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyShadowDagger : LucyCard
{
    public LucyShadowDagger()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6, ValueProp.Move), new PowerVar<VulnerablePower>(1)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        var bonus = await ConsumeArmedForDamage();
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            target,
            DynamicVars.Vulnerable.BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars.Vulnerable.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAmbush : LucyCard
{
    public LucyAmbush()
        : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6, ValueProp.Move)];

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

        if (CurrentDisplacement > 0)
        {
            await CardPileCmd.Draw(choiceContext, CurrentDisplacement, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyBeg : LucyCard
{
    public LucyBeg()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<WeakPower>(2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            target,
            DynamicVars.Weak.BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Weak.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyExecute : LucyCard
{
    public LucyExecute()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(16, ValueProp.Move)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        var bonus = await ConsumeArmedForDamage();
        // TODO: confirm whether "weapon" is intended only after upgrading.
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);

        if (target.IsDead && !target.IsSecondaryEnemy)
        {
            await EnterDisplacement(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyHighPriestLegacy : LucyCard
{
    public LucyHighPriestLegacy()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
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
            Owner.PlayerCombatState!.DrawPile,
            Owner,
            Prompt("TO_DISPLACE_DRAW"),
            card => !LucyDisplacement.HasDisplacement(card));

        var card = selected.FirstOrDefault();
        if (card == null)
        {
            return;
        }

        LucyDisplacement.AddToCard(card, DynamicVars["Displacement"].IntValue);
        card.AddKeyword(CardKeyword.Exhaust);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Displacement"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyDeliberation : LucyCard
{
    public LucyDeliberation()
        : base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(7, ValueProp.Move)];

    public override bool GainsBlock => true;

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var times = IsInDisplacement ? 3 : 2;
        for (var i = 0; i < times; i++)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyDarkCross : LucyCard
{
    public LucyDarkCross()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7, ValueProp.Move), new DynamicVar("PerDisplacement", 2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var bonus = await ConsumeArmedForDamage();
        var perDisplacement = DynamicVars["PerDisplacement"].IntValue;
        var damage = DynamicVars.Damage.BaseValue
                     + bonus
                     + CurrentDisplacement * perDisplacement;

        await DamageCmd.Attack(damage)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["PerDisplacement"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyTacticalPreparation : LucyCard
{
    public LucyTacticalPreparation()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(5, ValueProp.Move), new PowerVar<ArmedPower>(4)];

    public override bool GainsBlock => true;

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<ArmedPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["ArmedPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ArmedPower"].UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyGuardianCertificate : LucyCard
{
    public LucyGuardianCertificate()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Armor];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(6, ValueProp.Move)];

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

        if (Owner.PlayerCombatState!.DiscardPile.Cards.Count > 0)
        {
            var selected = await CardSelectCmd.FromCombatPile(
                choiceContext,
                Owner.PlayerCombatState.DiscardPile,
                Owner,
                Prompt("TO_RECOVER"),
                _ => true);

            var card = selected.FirstOrDefault();
            if (card != null)
            {
                await CardPileCmd.Add(card, PileType.Hand);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyFrozenDart : LucyCard
{
    public LucyFrozenDart()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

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

        var bonus = await ConsumeArmedForDamage();
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
        await EnterDisplacement(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyWarmUp : LucyCard
{
    public LucyWarmUp()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(1)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<DrawCardsNextTurnPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars.Cards.BaseValue,
            Owner.Creature,
            this);
        await PowerCmd.Apply<EnergyNextTurnPower>(
            choiceContext,
            Owner.Creature,
            1,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyDemonHunter : LucyCard
{
    public LucyDemonHunter()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6, ValueProp.Move), new HitCountVar(3)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        var bonus = await ConsumeArmedForDamage();
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .WithHitCount(DynamicVars.HitCount.IntValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HitCount.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyStrawberryPill : LucyCard
{
    public LucyStrawberryPill()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<HealthLimitPower>(4), new CardsVar(2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<HealthLimitPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["HealthLimitPower"].BaseValue,
            Owner.Creature,
            this);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["HealthLimitPower"].UpgradeValueBy(2);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyStarHand : LucyCard
{
    public LucyStarHand()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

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

        var bonus = await ConsumeArmedForDamage();
        var results = await CreatureCmd.Damage(
            choiceContext,
            target,
            DynamicVars.Damage.BaseValue + bonus,
            ValueProp.Move,
            Owner.Creature,
            this,
            cardPlay);

        var dealt = results.Sum(result => result.UnblockedDamage);
        if (dealt > 0)
        {
            await PowerCmd.Apply<HealthLimitPower>(
                choiceContext,
                Owner.Creature,
                dealt,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyBerserkerBlood : LucyCard
{
    public LucyBerserkerBlood()
        : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var limit = Owner.Creature.GetPowerAmount<HealthLimitPower>();
        var energy = limit > 0 ? 2 : 1;

        if (limit > 0)
        {
            await CreatureCmd.Damage(
                choiceContext,
                Owner.Creature,
                limit,
                ValueProp.Unblockable,
                Owner.Creature,
                this,
                cardPlay);
        }

        await PlayerCmd.GainEnergy(energy, Owner);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyBurningFeather : LucyCard
{
    public LucyBurningFeather()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<TemporaryHpProtectionPower>(
            choiceContext,
            Owner.Creature,
            1,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyWhiteMoonSword : LucyCard
{
    public LucyWhiteMoonSword()
        : base(3, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(27, ValueProp.Move)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target is null)
        {
            return;
        }

        var bonus = await ConsumeArmedForDamage();
        // TODO: confirm what "Displacement has double effect on this card" means.
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyGetAway : LucyCard
{
    public LucyGetAway()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(13, ValueProp.Move)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}


