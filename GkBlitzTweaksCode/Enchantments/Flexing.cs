using BaseLib.Abstracts;
using GkBlitzTweaks.GkBlitzTweaksCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Enchantments;

public sealed class Flexing : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;
    public override bool ShowAmount => true;
    protected override string CustomIconPath => ModelDb.Power<StrengthPower>().ResolvedBigIconPath;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    public override bool CanEnchantCardType(CardType cardType)
    {
        return cardType is CardType.Attack or CardType.Skill;
    }

    public override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    {
        var owner = Card.Owner.Creature;
        return PowerCmd.Apply<FlexPower>(choiceContext, owner, Amount, owner, Card);
    }
}