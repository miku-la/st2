using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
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
        if (cardSource == null || !LucyDisplacement.HasDisplacement(cardSource))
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
