using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;

namespace MyCharMod.MyCharModCode.Cards;

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAdministratorDraw : LucyCard, KnowledgeDemon.IChoosable
{
    public LucyAdministratorDraw()
        : base(0, CardType.Skill, CardRarity.Token, TargetType.None, false)
    {
    }

    public override bool CanBeGeneratedInCombat => false;

    public override bool CanBeGeneratedByModifiers => false;

    public async Task OnChosen()
    {
        await CardPileCmd.Draw(
            new BlockingPlayerChoiceContext(), 2, Owner);
    }

    protected override Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        return Task.CompletedTask;
    }
}

[Pool(typeof(MyCharMod.MyCharModCode.Character.MyCharModCardPool))]
public class LucyAdministratorEnergy : LucyCard, KnowledgeDemon.IChoosable
{
    public LucyAdministratorEnergy()
        : base(0, CardType.Skill, CardRarity.Token, TargetType.None, false)
    {
    }

    public override bool CanBeGeneratedInCombat => false;

    public override bool CanBeGeneratedByModifiers => false;

    public async Task OnChosen()
    {
        await PlayerCmd.GainEnergy(1, Owner);
    }

    protected override Task OnPlayInternal(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        return Task.CompletedTask;
    }
}
