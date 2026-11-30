using System.Reflection.Emit;
using GkBlitzTweaks.GkBlitzTweaksCode.Merchant;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs.History;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

/// <summary>Adds custom offers to the Blitz merchant's cursed slot and run history</summary>
[HarmonyPatch]
internal static class BlitzMerchantCurseOptionsPatch
{
    private const string ArtPath = "res://GkBlitzTweaks/images/blitz/";

    // Pass the player into the cursed-slot draw so it can check their deck
    [HarmonyTranspiler]
    [HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.GetBlitzEntries))]
    private static IEnumerable<CodeInstruction> ExtendCursedRoll(IEnumerable<CodeInstruction> instructions)
    {
        var draw = CodeInstruction.Call((Rng rng) => rng.NextItem<BlitzMerchantEntryType>(default!));
        return new CodeMatcher(instructions)
            .MatchStartForward(new CodeMatch(instruction => Equals(instruction.operand, draw.operand)))
            .ThrowIfInvalid("Could not locate the Blitz merchant's cursed-slot draw.")
            .SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0))
            .Insert(CodeInstruction.Call(() => RollCursedEntry(default!, default!, default!)))
            .InstructionEnumeration();
    }

    // Modify the roll for the curse option including custom new options
    private static BlitzMerchantEntryType RollCursedEntry(Rng rng, IEnumerable<BlitzMerchantEntryType> vanilla, Player player)
    {
        var enchantOffers = CursedEnchantOffer.AllEnchants.Where(offer => player.Deck.Cards.Any(offer.Enchantment.CanEnchant)).ToList();
        var independent = vanilla.Append(CursedAmbergrisEntry.CursedAmbergris);
        if (enchantOffers.Count == 0)
            return rng.NextItem(independent);

        // Split Glam's original weight evenly among Glam and the new eligible enchantments
        var enchantments = enchantOffers.Select(offer => offer.Type).Append(BlitzMerchantEntryType.Glam).ToHashSet();
        var candidates = independent.Concat(enchantOffers.Select(offer => offer.Type));
        return rng.WeightedNextItem(candidates, type => enchantments.Contains(type) ? 1f / enchantments.Count : 1f);
    }

    // Build the matching offer when the merchant rolls a custom type
    [HarmonyPrefix]
    [HarmonyPatch(typeof(BlitzMerchantEntry), nameof(BlitzMerchantEntry.Generate))]
    private static bool CreateEntry(Player player, BlitzMerchantEntryType merchantEntryType, ref BlitzMerchantEntry __result)
    {
        // Ambergris
        if (merchantEntryType == CursedAmbergrisEntry.CursedAmbergris)
        {
            __result = new CursedAmbergrisEntry(player);
            return false;
        }
        
        // Enchant
        var offer = CursedEnchantOffer.AllEnchants.FirstOrDefault(candidate => candidate.Type == merchantEntryType);
        if (offer == null)
            return true;
        __result = new CursedEnchantEntry(player, offer);
        return false;
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(BlitzMerchantEntry), nameof(BlitzMerchantEntry.IsCursed), MethodType.Getter)]
    private static void MarkCursed(BlitzMerchantEntry __instance, ref bool __result)
    {
        __result |= __instance is CursedEnchantEntry or CursedAmbergrisEntry;
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(BlitzMerchantEntry), nameof(BlitzMerchantEntry.IconPath), MethodType.Getter)]
    private static void SetOfferArt(BlitzMerchantEntry __instance, ref string __result)
    {
        if (__instance is CursedEnchantEntry entry)
            __result = ArtPath + entry.Offer.ArtName + ".png";
        else if (__instance is CursedAmbergrisEntry)
            __result = ArtPath + "entry_ambergris.png";
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(BlitzMerchantEntry), nameof(BlitzMerchantEntry.SmallIconPath), MethodType.Getter)]
    private static void SetTokenArt(BlitzMerchantEntry __instance, ref string __result)
    {
        if (__instance is CursedEnchantEntry entry)
            __result = ArtPath + "small_tokens/" + entry.Offer.ArtName + ".png";
        else if (__instance is CursedAmbergrisEntry)
            __result = ArtPath + "small_tokens/entry_ambergris.png";
    }
    
    [HarmonyPrefix]
    [HarmonyPatch(typeof(BlitzMerchantEntry), nameof(BlitzMerchantEntry.GetTitleForHistory))]
    private static bool ShowHistoryTitle(BlitzMerchantHistoryEntry entry, ref LocString __result)
    {
        if (entry.Type == BlitzMerchantEntryType.Potions && entry.modelId == CursedAmbergrisEntry.Potion.Id)
        {
            __result = CursedAmbergrisEntry.OfferTitle;
            return false;
        }
        
        if (entry.Type != BlitzMerchantEntryType.Glam || entry.modelId == null)
            return true;
        var offer = CursedEnchantOffer.AllEnchants.FirstOrDefault(candidate => candidate.Enchantment.Id == entry.modelId);
        if (offer == null)
            return true;
        __result = offer.GetText("title");
        return false;
    }
}
