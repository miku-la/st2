using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using MyCharMod.MyCharModCode.Mechanics;
using MyCharMod.MyCharModCode.Powers;

using MyCharMod.MyCharModCode.Extensions;

namespace MyCharMod.MyCharModCode.Cards;

// ---------------------------------------------------------------------------
// Blue cards with trigger/counter behavior.
// ---------------------------------------------------------------------------

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyFaithStaff : LucyCard
{
    private bool _subscribed;

    public LucyFaithStaff()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(4, ValueProp.Move)];

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this && !_subscribed)
        {
            LucyDisplacement.StateEntered += OnDisplacementEntered;
            _subscribed = true;
        }

        return Task.CompletedTask;
    }

    public override Task BeforeCardRemoved(CardModel card)
    {
        if (card == this && _subscribed)
        {
            LucyDisplacement.StateEntered -= OnDisplacementEntered;
            _subscribed = false;
        }

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (_subscribed)
        {
            LucyDisplacement.StateEntered -= OnDisplacementEntered;
            _subscribed = false;
        }

        return Task.CompletedTask;
    }

    private async Task OnDisplacementEntered(
        PlayerChoiceContext choiceContext,
        Creature owner,
        int amount,
        CardModel source)
    {
        if (Owner == null
            || owner != Owner.Creature
            || Pile?.Type != PileType.Draw)
        {
            return;
        }

        await CardPileCmd.Add(this, PileType.Hand);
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
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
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
public class LucyVaserald : LucyCard
{
    public LucyVaserald()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override bool HasEnergyCostX => true;

    protected override HashSet<CardTag> CanonicalTags => [LucyTags.Weapon];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7, ValueProp.Move)];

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
        var hits = ResolveEnergyXValue();
        if (hits <= 0)
        {
            return;
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .WithHitCount(hits)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyFocusedStrike : LucyCard
{
    private bool _subscribed;
    private int _entriesThisTurn;

    public LucyFocusedStrike()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7, ValueProp.Move), new DynamicVar("Attacks", 1)];

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this && !_subscribed)
        {
            LucyDisplacement.StateEntered += OnDisplacementEntered;
            _subscribed = true;
        }

        return Task.CompletedTask;
    }

    public override Task BeforeCardRemoved(CardModel card)
    {
        if (card == this && _subscribed)
        {
            LucyDisplacement.StateEntered -= OnDisplacementEntered;
            _subscribed = false;
        }

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (_subscribed)
        {
            LucyDisplacement.StateEntered -= OnDisplacementEntered;
            _subscribed = false;
        }

        return Task.CompletedTask;
    }

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner)
        {
            _entriesThisTurn = 0;
            DynamicVars["Attacks"].BaseValue = 1;
        }

        return Task.CompletedTask;
    }

    private Task OnDisplacementEntered(
        PlayerChoiceContext choiceContext,
        Creature owner,
        int amount,
        CardModel source)
    {
        if (Owner == null || owner != Owner.Creature)
        {
            return Task.CompletedTask;
        }

        _entriesThisTurn += 1;
        DynamicVars["Attacks"].BaseValue = 1 + _entriesThisTurn;
        return Task.CompletedTask;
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

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(1 + _entriesThisTurn)
            .FromCard(this, cardPlay)
            .Targeting(target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyScaleArmor : LucyCard
{
    public LucyScaleArmor()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<ScaleArmorPower>(3)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<ScaleArmorPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["ScaleArmorPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ScaleArmorPower"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyFishing : LucyCard
{
    public LucyFishing()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<FishingPower>(1)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<FishingPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["FishingPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["FishingPower"].UpgradeValueBy(1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyLateResponse : LucyCard
{
    public LucyLateResponse()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<LateResponsePower>(6)];

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<LateResponsePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["LateResponsePower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["LateResponsePower"].UpgradeValueBy(2);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyCopy : LucyCard
{
    public LucyCopy()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<CopyPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyCrownOfThorns : LucyCard
{
    public LucyCrownOfThorns()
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

        var armed = Owner.Creature.GetPowerAmount<ArmedPower>();
        if (armed > 0)
        {
            await PowerCmd.Apply<ThornsPower>(
                choiceContext, Owner.Creature, armed, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyPossibility : LucyCard
{
    public LucyPossibility()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var skills = ModelDb.CardPool<MyCharMod.MyCharModCode.Character.MyCharModCardPool>()
            .AllCards
            .Where(card => card.Type == CardType.Skill
                           && card.Rarity != CardRarity.Token
                           && card.Rarity != CardRarity.Status
                           && card.Rarity != CardRarity.Curse)
            .ToList();

        var model = Owner.RunState.Rng.CombatCardGeneration.NextItem(skills);
        if (model == null)
        {
            return;
        }

        var copy = model.CloneForPlayer(Owner);
        LucyDisplacement.AddToCard(copy, 1);
        await CardPileCmd.AddGeneratedCardToCombat(
            copy, PileType.Hand, Owner, CardPilePosition.Bottom);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyOveraccelerationAbility : LucyCard
{
    public LucyOveraccelerationAbility()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<OveraccelerationPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}


