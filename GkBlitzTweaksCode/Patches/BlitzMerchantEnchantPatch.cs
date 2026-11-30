using GkBlitzTweaks.GkBlitzTweaksCode.Enchantments;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Blitz;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

/// <summary>
///     Adds new possible enchantments to be rolled for Blitz merchant wares and enchanted card rewards.
/// </summary>
[HarmonyPatch(typeof(BlitzMerchantEntry), nameof(BlitzMerchantEntry.Generate))]
internal static class BlitzMerchantEnchantPatch
{
    [HarmonyPrefix]
    private static void Prefix()
    {
        var options = BlitzRunModel.shopEnchantmentOptions;
        if (!options.Any(option => option.Item1 is Sown))
            options.Add((ModelDb.Enchantment<Sown>(), 1));
        if (!options.Any(option => option.Item1 is Flexing))
            options.Add((ModelDb.Enchantment<Flexing>(), 3));
    }
}