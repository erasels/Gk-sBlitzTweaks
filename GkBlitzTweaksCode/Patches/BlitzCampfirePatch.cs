using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

/// <summary>
/// Add extra campfire option that upgrades 2 random cards.
/// </summary>
[HarmonyPatch(typeof(RestSiteOption), nameof(RestSiteOption.Generate))]
internal static class BlitzCampfirePatch
{
    [HarmonyPostfix]
    private static void AddOption(Player player, List<RestSiteOption> __result)
    {
        if (player.RunState.GameMode == GameMode.Blitz)
            __result.Add(new QuickSmithOption(player));
    }
}

internal sealed class QuickSmithOption(Player owner) : CustomRestSiteOption(owner)
{
    public override string OptionId => "GK_BLITZ_QUICK_SMITH";
    public override string CustomIconPath => "res://GkBlitzTweaks/images/blitz/option_quick_smith.png";
    public override bool IsEnabled => Owner.Deck.UpgradableCardCount > 0;

    public override async Task<bool> OnSelect()
    {
        var cards = Owner.Deck.Cards.Where(card => card.IsUpgradable).ToList()
            .StableShuffle(Owner.PlayerRng.NonCombatGeneration).Take(2).ToList();
        if (cards.Count == 0)
            return false;

        foreach (var card in cards)
            CardCmd.Upgrade(card);

        await Hook.AfterRestSiteSmith(Owner.RunState, Owner);
        return true;
    }
}
