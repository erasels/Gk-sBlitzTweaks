using System.Runtime.CompilerServices;
using GkBlitzTweaks.GkBlitzTweaksCode.Relics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Runs;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

[HarmonyPatch(typeof(Neow), "GenerateInitialOptions")]
internal static class BlitzNeowOptionsPatch
{
    // Add Packs and Greed alongside the normal draft option
    [HarmonyPostfix]
    private static void Postfix(Neow __instance, ref IReadOnlyList<EventOption> __result)
    {
        if (__instance.Owner!.RunState.GameMode != GameMode.Blitz)
            return;

        var options = __result.ToList();
        if (ScrollBoxes.CanGenerateBundles(__instance.Owner))
            options.Add(Option(__instance, "PACKS", () => ChoosePacks(__instance)));
        options.Add(Option(__instance, "GREED", () => RelicCmd.Obtain<Greed>(__instance.Owner)));
        __result = options;
    }

    private static EventOption Option(Neow neow, string name, Func<Task> reward)
    {
        var key = "GKBLITZTWEAKS-" + name;
        return new EventOption(neow, async () =>
        {
            await reward();
            // Blitz can still have modifier choices
            var modifiers = neow.GenerateNeowModifiers();
            if (modifiers.Count > 0)
                SetEventState(neow, neow.InitialDescription, modifiers);
            else
                neow.SetEventFinished(neow.L10NLookup(neow.Id.Entry + ".pages.DONE.description"));
        }, new LocString("ascension", key + ".title"), new LocString("ascension", key + ".description"), key, []);
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "SetEventState")]
    private static extern void SetEventState(EventModel model, LocString description, IEnumerable<EventOption> options);

    private static async Task ChoosePacks(Neow neow)
    {
        var player = neow.Owner!;
        List<IReadOnlyList<CardModel>> bundles = [];
        // Upgrade the cards before showing the packs so the preview matches the reward
        foreach (var pack in ScrollBoxes.GenerateRandomBundles(player, player.PlayerRng.Rewards))
        {
            var cards = pack.Select(card => player.RunState.CreateCard(card, player)).ToList();
            CardCmd.Upgrade(cards, CardPreviewStyle.None);
            bundles.Add(cards);
        }

        foreach (var card in await CardSelectCmd.FromChooseABundleScreen(player, bundles))
            await CardPileCmd.Add(card, PileType.Deck);
    }
}