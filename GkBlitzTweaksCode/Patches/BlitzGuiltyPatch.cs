using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Runs;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

/// <summary>
/// Reduce the amount of combats Guilty lasts in Blitz to 3 combats.
/// </summary>
[HarmonyPatch]
internal static class BlitzGuiltyPatch
{
    private const int CombatLimit = 3;

    // Both new and loaded deck cards pass through AddCard
    [HarmonyPatch(typeof(RunState), nameof(RunState.AddCard), typeof(CardModel), typeof(Player))]
    [HarmonyPostfix]
    private static void ShowRemainingCombats(RunState __instance, CardModel card)
    {
        if (__instance.GameMode == GameMode.Blitz && card is Guilty guilty)
            UpdateCountdown(guilty);
    }

    [HarmonyPatch(typeof(Guilty), nameof(Guilty.AfterCombatEnd))]
    [HarmonyPrefix]
    private static bool CountBlitzCombat(Guilty __instance, ref Task __result)
    {
        if (__instance.Pile?.Type != PileType.Deck || __instance.Owner.RunState.GameMode != GameMode.Blitz)
            return true;

        __instance.CombatsSeen++;
        UpdateCountdown(__instance);
        __result = __instance.CombatsSeen >= CombatLimit
            ? CardPileCmd.RemoveFromDeck(__instance)
            : Task.CompletedTask;
        return false;
    }

    private static void UpdateCountdown(Guilty guilty)
    {
        guilty.DynamicVars["Combats"].BaseValue = Math.Max(0, CombatLimit - guilty.CombatsSeen);
    }
}
