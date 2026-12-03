using BaseLib.Abstracts;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Relics;

/// <summary>Lets the player take any cards from their next three combat card rewards.</summary>
[Pool(typeof(EventRelicPool))]
public sealed class Greed : CustomRelicModel
{
    private const int RewardLimit = 3;
    private int _rewardsUsed;
    public override string PackedIconPath => ImageHelper.GetImagePath("ui/run_history/neow.png");
    protected override string PackedIconOutlinePath => ImageHelper.GetImagePath("ui/run_history/neow_outline.png");
    protected override string BigIconPath => PackedIconPath;
    public override RelicRarity Rarity => RelicRarity.Event;
    public override bool IsUsedUp => RewardsUsed >= RewardLimit;
    public override bool ShowCounter => !IsUsedUp;
    public override int DisplayAmount => RewardLimit - RewardsUsed;

    [SavedProperty]
    public int RewardsUsed
    {
        get => _rewardsUsed;
        set
        {
            AssertMutable();
            _rewardsUsed = value;
            Status = IsUsedUp ? RelicStatus.Disabled : RelicStatus.Normal;
            InvokeDisplayAmountChanged();
        }
    }

    internal bool AppliesTo(Player player) => player == Owner && !IsUsedUp && player.RunState.CurrentRoom is CombatRoom;

    // The current card is still in the reward when this hook runs.
    public override bool ShouldAllowSelectingMoreCardRewards(Player player, CardReward cardReward)
    {
        return AppliesTo(player) && cardReward.Cards.Skip(1).Any();
    }

    // Spend one use when the reward is completed.
    public override Task AfterRewardTaken(Player player, Reward reward)
    {
        if (reward is CardReward && AppliesTo(player))
            RewardsUsed++;
        return Task.CompletedTask;
    }
}

[HarmonyPatch(typeof(CardReward), nameof(CardReward.OnSkipped))]
internal static class SkippedCardRewardPatch
{
    [HarmonyPostfix]
    private static void Postfix(CardReward __instance)
    {
        // Leaving the rewards screen spends a use even if the reward was never opened.
        if (__instance.Player.GetRelic<Greed>() is { } relic && relic.AppliesTo(__instance.Player))
            relic.RewardsUsed++;
    }
}