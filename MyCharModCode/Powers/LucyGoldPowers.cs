using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MyCharMod.MyCharModCode.Cards;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>战旗: extra draw and give a hand card Displacement 1 each turn.</summary>
public class BattleStandardPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, 1, player);

        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            player,
            new MegaCrit.Sts2.Core.CardSelection.CardSelectorPrefs(
                new MegaCrit.Sts2.Core.Localization.LocString("card_selection", "TO_DISPLACE"),
                1)
            {
                Cancelable = true
            },
            _ => true,
            this);

        var card = selected.FirstOrDefault();
        if (card != null)
        {
            LucyDisplacement.AddToCard(card, 1);
        }
    }
}

/// <summary>愤怒: Armed no longer decreases when weapon/armor cards are played.</summary>
public class ArmedLockPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;
}

/// <summary>奇迹棱镜棒: displacement-keyword cards deal 50% more damage.</summary>
public class PrismPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        MegaCrit.Sts2.Core.ValueProps.ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource == null
            || cardSource is not LucyCard
            || dealer != Owner
            || cardSource.Owner != Owner.Player
            || !LucyDisplacement.HasDisplacement(cardSource))
        {
            return amount;
        }

        return amount * 1.5m;
    }
}

/// <summary>预言形态: choose cards from the draw pile and give them Displacement 2.</summary>
public class ProphecyPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner.Player)
        {
            return;
        }

        var drawPile = player.PlayerCombatState?.DrawPile;
        if (drawPile == null || drawPile.Cards.Count == 0)
        {
            return;
        }

        var selected = await CardSelectCmd.FromCombatPile(
            choiceContext,
            drawPile,
            player,
            new MegaCrit.Sts2.Core.CardSelection.CardSelectorPrefs(
                new MegaCrit.Sts2.Core.Localization.LocString("card_selection", "TO_DISPLACE_DRAW"),
                Amount)
            {
                Cancelable = true
            },
            _ => true);

        foreach (var card in selected)
        {
            LucyDisplacement.AddToCard(card, 2);
            await CardPileCmd.Add(card, PileType.Hand);
        }
    }
}

/// <summary>突破极限: after a displacement-described card is played, protect temporary HP this turn.</summary>
public class BreakLimitPower : MyCharModPower
{
    private bool _triggered;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner.Player)
        {
            _triggered = false;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (_triggered
            || cardPlay.Card.Owner != Owner.Player
            || !LucyDisplacement.MentionsDisplacement(cardPlay.Card))
        {
            return;
        }

        _triggered = true;
        await PowerCmd.Apply<TemporaryHpProtectionPower>(
            choiceContext, Owner, 1, Owner, cardPlay.Card);
    }
}

/// <summary>小型相机: displacement-keyword cards upgrade after being played.</summary>
public class SmallCameraPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner.Player
            && LucyDisplacement.HasDisplacement(cardPlay.Card))
        {
            cardPlay.Card.UpgradeInternal();
        }

        return Task.CompletedTask;
    }
}

/// <summary>Counts entries into Displacement this combat for 混乱打击.</summary>
public class DisplacementEntryCounterPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;
}

/// <summary>Prevents the two spade aces from generating each other repeatedly.</summary>
public class SpadeLockPower : MyCharModPower
{
    public bool GoldLocked { get; set; }
    public bool DarkLocked { get; set; }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner.Player)
        {
            GoldLocked = false;
            DarkLocked = false;
        }

        return Task.CompletedTask;
    }
}

/// <summary>Counts Displacement entries this turn for 集中一击.</summary>
public class TurnDisplacementEntryCounterPower : MyCharModPower
{
    public int Entries { get; set; }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner.Player)
        {
            Entries = 0;
        }

        return Task.CompletedTask;
    }
}

/// <summary>自动蓄力: replay cards played this turn at end of turn.</summary>
public class AutoChargePower : MyCharModPower
{
    private sealed record PlayedCard(CardModel Canonical, int UpgradeLevel, int Displacement);

    private readonly List<PlayedCard> _played = [];
    private bool _replaying;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (!_replaying
            && cardPlay.Card.Owner == Owner.Player
            && cardPlay.Card is not LucyAutoCharge)
        {
            _played.Add(new PlayedCard(
                cardPlay.Card.CanonicalInstance,
                cardPlay.Card.CurrentUpgradeLevel,
                LucyDisplacement.GetAmountOrKeyword(cardPlay.Card)));
        }

        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || Owner.Player == null)
        {
            return;
        }

        if (_played.Count > 0)
        {
            _replaying = true;
            var cards = _played.ToList();
            _played.Clear();

            foreach (var played in cards)
            {
                var combatState = Owner.CombatState;
                if (combatState == null || Owner.Player == null)
                {
                    continue;
                }

                var copy = combatState.CreateCard(played.Canonical, Owner.Player);

                for (var i = 0; i < played.UpgradeLevel && copy.IsUpgradable; i++)
                {
                    copy.UpgradeInternal();
                }

                if (played.Displacement > 0)
                {
                    LucyDisplacement.AddToCard(copy, played.Displacement);
                }

                // Auto-played cards should not leave a second copy in the discard pile.
                copy.AddKeyword(CardKeyword.Exhaust);

                await CardPileCmd.Add(copy, PileType.Hand);
                await CardCmd.AutoPlay(choiceContext, copy, null);
            }

            _replaying = false;
        }

        // The effect lasts only for the turn the skill was played.
        await PowerCmd.Remove(this);
    }
}

/// <summary>血色迷雾: entering Displacement is replaced by gaining Strength.</summary>
public class BloodMistPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;
}

/// <summary>黑色荆棘铠甲: reflect all damage received this turn to the attacker.</summary>
public class ReflectDamagePower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner.Player)
        {
            await PowerCmd.Remove(this);
        }
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != Owner || dealer == null || result.TotalDamage <= 0)
        {
            return;
        }

        await CreatureCmd.Damage(
            choiceContext,
            dealer,
            result.TotalDamage,
            ValueProp.Unpowered,
            Owner,
            null,
            null);
    }
}

