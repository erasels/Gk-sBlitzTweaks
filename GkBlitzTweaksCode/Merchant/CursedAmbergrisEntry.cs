using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs.History;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Merchant;

internal sealed class CursedAmbergrisEntry(Player player) : BlitzMerchantEntry(player)
{
    [CustomEnum] 
    public static BlitzMerchantEntryType CursedAmbergris = default;

    internal static PotionModel Potion => ModelDb.Potion<Ambergris>();
    public override BlitzMerchantEntryType MerchantEntryType => CursedAmbergris;
    internal static LocString OfferTitle => new("merchant_room", "GKBLITZTWEAKS.blitz.ambergris.title");
    public override LocString Title => OfferTitle;
    public override LocString Description => new("merchant_room", "GKBLITZTWEAKS.blitz.ambergris.description");
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPotion(Potion)];

    protected override async Task<bool> OnTrySelect()
    {
        await GiveCurse();
        await RewardsCmd.OfferCustom(_player, [new PotionReward(Potion.ToMutable(), _player)]);
        return true;
    }

    // History packets need a vanilla entry type. The potion ID identifies this trade.
    public override BlitzMerchantHistoryEntry GenerateHistoryEntry(bool wasPicked)
    {
        return new BlitzMerchantHistoryEntry(BlitzMerchantEntryType.Potions, wasPicked) { modelId = Potion.Id };
    }
}