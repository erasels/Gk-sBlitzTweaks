using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Merchant;

/// <summary>Lists the enchantment and artwork for each custom cursed merchant offer.</summary>
internal sealed record CursedEnchantOffer(BlitzMerchantEntryType Type, EnchantmentModel Enchantment, string ArtName)
{
    [CustomEnum] 
    public static BlitzMerchantEntryType CursedSoulsPower = default;

    // Add a type and its enchantment here to share the cursed enchantment weight
    public static IEnumerable<CursedEnchantOffer> AllEnchants
    {
        get
        {
            yield return new CursedEnchantOffer(CursedSoulsPower, ModelDb.Enchantment<SoulsPower>(), "entry_souls_power");
        }
    }

    // Glam's localized title and description both take an enchantment name so it can be abused for this
    public LocString GetText(string field)
    {
        var text = new LocString("merchant_room", $"MERCHANT.blitz.glam_entry.{field}");
        text.Add("Enchantment", Enchantment.Title);
        text.Add("Amount", 1m);
        return text;
    }
}
