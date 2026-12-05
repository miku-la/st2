using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MyCharMod.MyCharModCode.Cards;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 管理员的力量: after playing a card with a Displacement description, choose
/// either draw 2 cards or gain 1 Energy.
/// </summary>
public class AdministratorPower : MyCharModPower
{
    private readonly HashSet<CardModel> _displacementCards = [];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        // LucyCard consumes its Displacement keyword before AfterCardPlayed,
        // so remember it at the start of the play.
        if (cardPlay.Card.Owner == Owner.Player
            && cardPlay.Card is not LucyAdministratorPower
            && LucyDisplacement.HasDisplacement(cardPlay.Card))
        {
            _displacementCards.Add(cardPlay.Card);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var hasDisplacement = _displacementCards.Remove(cardPlay.Card)
            || LucyDisplacement.MentionsDisplacement(cardPlay.Card);

        if (cardPlay.Card.Owner != Owner.Player
            || cardPlay.Card is LucyAdministratorPower
            || !hasDisplacement)
        {
            return;
        }

        var player = Owner.Player;
        var combatState = Owner.CombatState;
        if (player == null || combatState == null)
        {
            return;
        }

        var choices = new List<CardModel>
        {
            combatState.CreateCard(
                ModelDb.Card<LucyAdministratorDraw>(), player),
            combatState.CreateCard(
                ModelDb.Card<LucyAdministratorEnergy>(), player),
        };

        var selected = await CardSelectCmd.FromChooseACardScreen(
            new BlockingPlayerChoiceContext(), choices, player);

        if (selected is KnowledgeDemon.IChoosable choosable)
        {
            await choosable.OnChosen();
        }
    }
}
