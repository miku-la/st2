using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MyCharMod.MyCharModCode.Mechanics;
using MyCharMod.MyCharModCode.Powers;

using MyCharMod.MyCharModCode.Extensions;

namespace MyCharMod.MyCharModCode.Cards;

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyChaosStrike : LucyCard
{
    public LucyChaosStrike()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        MakeCalculatedDamage(
            8,
            (card, _) =>
            {
                var chaos = (LucyChaosStrike)card;
                var baseDamage = chaos.IsUpgraded ? 12m : 8m;
                var bonus = chaos.EntryCount * 5m;
                return bonus + (chaos.IsInDisplacement ? baseDamage + bonus : 0m);
            },
            1,
            ValueProp.Move);

    private int EntryCount =>
        Math.Max(0, Owner.Creature.GetPowerAmount<DisplacementEntryCounterPower>() - 1);

    private decimal CalculateDamage()
    {
        var baseDamage = IsUpgraded ? 12m : 8m;
        var damage = baseDamage + EntryCount * 5m;
        return IsInDisplacement ? damage * 2m : damage;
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

        await DamageCmd.Attack(CalculateDamage())
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(4);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyGoldSpadeAce : LucyCard
{
    public LucyGoldSpadeAce()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(10, ValueProp.Move)];

    public override bool GainsBlock => true;

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        var lockPower = Owner.Creature.GetPower<SpadeLockPower>();
        if (lockPower == null)
        {
            lockPower = await PowerCmd.Apply<SpadeLockPower>(
                choiceContext, Owner.Creature, 1, Owner.Creature, this);
        }

        if (lockPower == null || lockPower.DarkLocked)
        {
            return;
        }

        lockPower.GoldLocked = true;
        var copy = ModelDb.Card<LucyDarkSpadeAce>().CloneForPlayer(Owner);
        copy.EnergyCost.SetThisTurnOrUntilPlayed(0);
        await CardPileCmd.AddGeneratedCardToCombat(
            copy, PileType.Hand, Owner, CardPilePosition.Bottom);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyDarkSpadeAce : LucyCard
{
    public LucyDarkSpadeAce()
        : base(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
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

        var lockPower = Owner.Creature.GetPower<SpadeLockPower>();
        if (lockPower == null)
        {
            lockPower = await PowerCmd.Apply<SpadeLockPower>(
                choiceContext, Owner.Creature, 1, Owner.Creature, this);
        }

        if (lockPower == null || lockPower.GoldLocked)
        {
            return;
        }

        lockPower.DarkLocked = true;
        var copy = ModelDb.Card<LucyGoldSpadeAce>().CloneForPlayer(Owner);
        copy.EnergyCost.SetThisTurnOrUntilPlayed(0);
        await CardPileCmd.AddGeneratedCardToCombat(
            copy, PileType.Hand, Owner, CardPilePosition.Bottom);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyReuse : LucyCard
{
    public LucyReuse()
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

        var hand = Owner.PlayerCombatState!.Hand.Cards.ToList();
        var count = Math.Min(2, hand.Count);
        if (count > 0)
        {
            var selected = await CardSelectCmd.FromHand(
                choiceContext,
                Owner,
                Prompt("TO_DISCARD", count),
                _ => true,
                this);

            foreach (var card in selected)
            {
                await CardCmd.Discard(choiceContext, card);
            }
        }

        EnergyCost.AddThisTurn(1);
    }

    protected override CardLocation GetResultLocationForCardPlay()
    {
        var location = base.GetResultLocationForCardPlay();
        if (location.pileType == PileType.Discard)
        {
            location.pileType = PileType.Hand;
        }

        return location;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyShowdown : LucyCard
{
    public LucyShowdown()
        : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Chance", 20)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        if (card != this)
        {
            return true;
        }

        return Owner.PlayerCombatState?.PlayPile.Cards.Count == 0;
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (Owner.PlayerCombatState!.PlayPile.Cards.Count > 1)
        {
            return;
        }

        foreach (var card in Owner.PlayerCombatState.Hand.Cards.ToList())
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        if (Owner.RunState.Rng.CombatCardSelection.NextInt(100)
            >= DynamicVars["Chance"].IntValue)
        {
            return;
        }

        var enemies = Owner.Creature.CombatState?.HittableEnemies.ToList();
        if (enemies == null || enemies.Count == 0)
        {
            return;
        }

        var target = Owner.RunState.Rng.CombatCardSelection.NextItem(enemies);
        if (target != null)
        {
            await CreatureCmd.Kill(target, this, force: true);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Chance"].UpgradeValueBy(10);
    }
}

