using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MyCharMod.MyCharModCode.Mechanics;
using MyCharMod.MyCharModCode.Powers;

using MyCharMod.MyCharModCode.Extensions;

namespace MyCharMod.MyCharModCode.Cards;

// ---------------------------------------------------------------------------
// Gold and ancient cards implemented from the 2026-12-04 design pass.
// Trigger/counter-heavy cards not implemented yet are listed in PROJECT_STATE.
// ---------------------------------------------------------------------------

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyBattleStandard : LucyCard
{
    public LucyBattleStandard()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<BattleStandardPower>(1)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<BattleStandardPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAnger : LucyCard
{
    public LucyAnger()
        : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<ArmedLockPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyPrismStick : LucyCard
{
    public LucyPrismStick()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<PrismPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyProphecyForm : LucyCard
{
    public LucyProphecyForm()
        : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<ProphecyPower>(2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<ProphecyPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["ProphecyPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ProphecyPower"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyReappearance : LucyCard
{
    public LucyReappearance()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var hand = Owner.PlayerCombatState!.Hand.Cards.ToList();
        foreach (var card in hand)
        {
            var copy = card.CloneForPlayer(Owner);
            copy.AddKeyword(CardKeyword.Ethereal);
            LucyDisplacement.AddToCard(copy, 1);
            await CardPileCmd.AddGeneratedCardToCombat(
                copy, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyBreakLimit : LucyCard
{
    public LucyBreakLimit()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<BreakLimitPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAccelerationCircle : LucyCard
{
    public LucyAccelerationCircle()
        : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(2)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);

        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            Prompt("TO_DISPLACE", 3),
            _ => true,
            this);

        foreach (var card in selected)
        {
            LucyDisplacement.AddToCard(card, 1);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyKingsSword : LucyCard
{
    public LucyKingsSword()
        : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8, ValueProp.Move), new DynamicVar("Hits", 1)];

    private int CountWeaponOrArmorCards()
    {
        var allCards = Owner?.PlayerCombatState?.AllCards;
        return allCards?.Count(card =>
            card.Tags.Contains(LucyTags.Weapon)
            || card.Tags.Contains(LucyTags.Armor)) ?? 0;
    }

    protected override void AddExtraArgsToDescription(LocString description)
    {
        DynamicVars["Hits"].BaseValue = 1 + CountWeaponOrArmorCards();
    }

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
        var count = CountWeaponOrArmorCards();

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .WithHitCount(1 + count)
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
public class LucyKingsCape : LucyCard
{
    public LucyKingsCape()
        : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<HealthLimitPower>(20)];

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
    }

    protected override void OnUpgrade()
    {
        DynamicVars["HealthLimitPower"].UpgradeValueBy(5);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyKingsArmor : LucyCard
{
    public LucyKingsArmor()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Armor];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(6, ValueProp.Move), new DynamicVar("Hits", 3)];

    public override bool GainsBlock => true;

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        for (var i = 0; i < DynamicVars["Hits"].IntValue; i++)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyGambler : LucyCard
{
    public LucyGambler()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("CardsToAdd", 3)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var pool = ModelDb.CardPool<MyCharMod.MyCharModCode.Character.MyCharModCardPool>()
            .AllCards
            .Where(card => card.Tags.Contains(LucyTags.Weapon)
                           || card.Tags.Contains(LucyTags.Armor))
            .ToList();

        for (var i = 0; i < DynamicVars["CardsToAdd"].IntValue; i++)
        {
            var model = Owner.RunState.Rng.CombatCardGeneration.NextItem(pool);
            if (model == null)
            {
                break;
            }

            var copy = model.CloneForPlayer(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(
                copy, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CardsToAdd"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyCheat : LucyCard
{
    public LucyCheat()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(11, ValueProp.Move)];

    public override bool GainsBlock => true;

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await EnterDisplacement(choiceContext, 4);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucySunscreen : LucyCard
{
    public LucySunscreen()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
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

        var statuses = Owner.PlayerCombatState!.Hand.Cards
            .Where(card => card.Type == CardType.Status)
            .ToList();
        foreach (var card in statuses)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        await EnterDisplacement(choiceContext, 1);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyFoxOrb : LucyCard
{
    public LucyFoxOrb()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var temp = Owner.Creature.GetPowerAmount<TemporaryHpPower>();
        if (temp <= 0)
        {
            return;
        }

        await CreatureCmd.Heal(Owner.Creature, temp);
        await PowerCmd.Remove<TemporaryHpPower>(Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucySmallCamera : LucyCard
{
    public LucySmallCamera()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<SmallCameraPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyDeepBreath : LucyCard
{
    public LucyDeepBreath()
        : base(0, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        foreach (var card in Owner.PlayerCombatState!.Hand.Cards.ToList())
        {
            LucyDisplacement.AddToCard(card, 1);
        }

        if (IsUpgraded || IsInDisplacement)
        {
            await CardPileCmd.Draw(choiceContext, 2, Owner);
        }
    }
}
