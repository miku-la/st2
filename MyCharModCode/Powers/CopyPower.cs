using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MyCharMod.MyCharModCode.Cards;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 复制: copy the first card with a Displacement keyword/description played
/// each turn.
/// </summary>
public class CopyPower : MyCharModPower
{
    private sealed record PendingCard(CardModel Card, int Displacement);

    private readonly List<PendingCard> _pending = [];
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
            _pending.Clear();
        }

        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner.Player
            && cardPlay.Card is not LucyCopy
            && LucyDisplacement.HasDisplacement(cardPlay.Card))
        {
            _pending.Add(new PendingCard(
                cardPlay.Card,
                LucyDisplacement.GetAmountOrKeyword(cardPlay.Card)));
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (_triggered)
        {
            return;
        }

        var pending = _pending.Find(entry => entry.Card == cardPlay.Card);
        if (pending == null)
        {
            return;
        }

        _pending.Remove(pending);
        _triggered = true;

        var player = Owner.Player;
        var combatState = Owner.CombatState;
        if (player == null || combatState == null)
        {
            return;
        }

        var copy = combatState.CreateCard(cardPlay.Card.CanonicalInstance, player);
        for (var i = 0; i < cardPlay.Card.CurrentUpgradeLevel && copy.IsUpgradable; i++)
        {
            copy.UpgradeInternal();
        }

        if (pending.Displacement > 0)
        {
            LucyDisplacement.AddToCard(copy, pending.Displacement);
        }

        await CardPileCmd.AddGeneratedCardToCombat(
            copy, PileType.Hand, player, CardPilePosition.Bottom);
    }
}
