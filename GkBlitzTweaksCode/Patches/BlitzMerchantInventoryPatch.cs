using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Random;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

/// <summary>Reserves regular Blitz offers before the blitz merchant rolls his stock</summary>
[HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.GetBlitzEntries))]
internal static class BlitzMerchantInventoryPatch
{
    private static readonly BlitzMerchantEntryType[] GuaranteedOffers =
    [
        BlitzMerchantEntryType.CardRewards,
        BlitzMerchantEntryType.Potions
    ];

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> AdjustRolls(IEnumerable<CodeInstruction> instructions)
    {
        var pool = CodeInstruction.Call(() => Enum.GetValues<BlitzMerchantEntryType>());
        var curse = CodeInstruction.Call((Rng rng) => rng.NextItem<BlitzMerchantEntryType>(default!));
        var code = instructions.ToList();

        // Leave the game's rolls alone if an update changes either call
        if (code.Count(instruction => Equals(instruction.operand, pool.operand)) != 1 ||
            code.Count(instruction => Equals(instruction.operand, curse.operand)) != 1)
        {
            MainFile.Logger.Warn("Blitz merchant rolls changed. Keeping the game's rolls and filling missing guaranteed offers.");
            return code;
        }

        return new CodeMatcher(code)
            .MatchStartForward(new CodeMatch(instruction => Equals(instruction.operand, pool.operand)))
            .Advance(1)
            .Insert(CodeInstruction.Call(() => ExcludeGuaranteed(default!)))
            .Start()
            .MatchStartForward(new CodeMatch(instruction => Equals(instruction.operand, curse.operand)))
            .SetAndAdvance(OpCodes.Ldarg_0, null)
            .Insert(CodeInstruction.Call(() => BlitzMerchantCurseOptionsPatch.RollCursedEntry(default!, default!, default!)))
            .InstructionEnumeration();
    }

    private static BlitzMerchantEntryType[] ExcludeGuaranteed(BlitzMerchantEntryType[] types)
    {
        return types.Where(type => !GuaranteedOffers.Contains(type)).ToArray();
    }

    [HarmonyPostfix]
    private static void AddGuaranteed(Player player, List<BlitzMerchantEntry> __result)
    {
        var index = 0;
        foreach (var type in GuaranteedOffers.Distinct())
        {
            // Reuse a rolled offer if the game changed how it builds the pool
            var existing = __result.FindIndex(entry => entry.MerchantEntryType == type);
            var offer = existing >= 0 ? __result[existing] : BlitzMerchantEntry.Generate(player, type);
            if (existing >= 0)
                __result.RemoveAt(existing);
            __result.Insert(index++, offer);
        }
    }
}
