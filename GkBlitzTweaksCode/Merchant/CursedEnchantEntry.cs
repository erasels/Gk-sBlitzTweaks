using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs.History;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Merchant;

/// <summary>Handles a Blitz merchant offer to enchant a card for a curse.</summary>
internal sealed class CursedEnchantEntry(Player player, CursedEnchantOffer offer) : BlitzMerchantEntry(player)
{
    public CursedEnchantOffer Offer => offer;
    public override BlitzMerchantEntryType MerchantEntryType => offer.Type;
    public override LocString Title => offer.GetText("title");
    public override LocString Description => offer.GetText("description");
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment(offer.Enchantment);

    // Wait for a card choice so backing out doesn't give the player a curse
    protected override async Task<bool> OnTrySelect()
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1) { Cancelable = true };
        var card = (await CardSelectCmd.FromDeckForEnchantment(_player, offer.Enchantment, 1, prefs)).FirstOrDefault();
        if (card == null)
            return false;

        await GiveCurse();
        CardCmd.Enchant(offer.Enchantment.ToMutable(), card, 1);
        if (NCardEnchantVfx.Create(card) is { } effect)
            NRun.Instance?.GlobalUi.CardPreviewContainer.AddChildSafely(effect);
        return true;
    }

    // History packets only encode vanilla entry types, the model ID identifies the offer
    public override BlitzMerchantHistoryEntry GenerateHistoryEntry(bool wasPicked)
    {
        return new BlitzMerchantHistoryEntry(BlitzMerchantEntryType.Glam, wasPicked) { modelId = offer.Enchantment.Id };
    }
}
