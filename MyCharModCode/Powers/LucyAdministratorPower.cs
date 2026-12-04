using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MyCharMod.MyCharModCode.Cards;
using MyCharMod.MyCharModCode.Mechanics;

namespace MyCharMod.MyCharModCode.Powers;

/// <summary>
/// 管理员的力量: after playing a card with a Displacement description, choose
/// either draw 2 cards or gain 1 Energy.
/// </summary>
public class AdministratorPower : MyCharModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player
            || cardPlay.Card is LucyAdministratorPower
            || !LucyDisplacement.MentionsDisplacement(cardPlay.Card))
        {
            return;
        }

        var draw = await Ask(choiceContext);
        if (draw)
        {
            await CardPileCmd.Draw(choiceContext, 2, Owner.Player!);
        }
        else
        {
            await PlayerCmd.GainEnergy(1, Owner.Player!);
        }
    }

    private static async Task<bool> Ask(PlayerChoiceContext choiceContext)
    {
        var modal = NModalContainer.Instance;
        var scene = ResourceLoader.Load<PackedScene>(
            SceneHelper.GetScenePath("ui/vertical_popup"));

        if (modal == null || scene == null)
        {
            return true;
        }

        var popup = scene.Instantiate<NVerticalPopup>();
        var result = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        popup.SetText(
            new LocString("powers", "MYCHARMOD-ADMINISTRATOR_POWER.title"),
            new LocString("powers", "MYCHARMOD-ADMINISTRATOR_POWER.choice"));
        popup.InitYesButton(
            new LocString("powers", "MYCHARMOD-ADMINISTRATOR_POWER.draw"),
            _ => result.TrySetResult(true));
        popup.InitNoButton(
            new LocString("powers", "MYCHARMOD-ADMINISTRATOR_POWER.energy"),
            _ => result.TrySetResult(false));

        modal.Add(popup);
        return await result.Task;
    }
}
