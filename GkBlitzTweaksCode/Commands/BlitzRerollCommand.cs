using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Commands;

/// <summary>
/// Rerolls the current room, refreshing merchant inventory, chests, and events.
/// </summary>
public sealed class BlitzRerollCommand : AbstractConsoleCmd
{
    public override string CmdName => "blitzreroll";
    public override string Args => "";
    public override string Description => "Rerolls the current Blitz room.";
    public override bool IsNetworked => true;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        var manager = RunManager.Instance;
        var state = manager.State;
        if (!manager.IsInProgress || state?.GameMode != GameMode.Blitz)
            return new CmdResult(false, "Can only be used in blitz.");
        if (args.Length != 0 || manager.IsChangingRooms || state.CurrentRoom is not { } current)
            return new CmdResult(false, "Use blitzreroll once the room is ready.");

        var pointType = state.CurrentMapPoint?.PointType ?? MapPointType.Unassigned;
        var ancient = (current as EventRoom)?.CanonicalEvent as AncientEventModel;
        var room = manager.CreateRoom(current.RoomType, pointType, ancient);
        return new CmdResult(Reroll(manager, room), true, $"Rerolling {room.RoomType}.");
    }

    private static async Task Reroll(RunManager manager, AbstractRoom room)
    {
        manager.SetIsChangingRooms(true);
        try
        {
            // Exiting clears the merchant inventory
            await manager.ExitCurrentRooms();
            
            // End chest relic picking mode otherwise it throws an exception
            if (room is TreasureRoom && manager.TreasureRoomRelicSynchronizer.CurrentRelics != null)
                manager.TreasureRoomRelicSynchronizer.EndRelicVoting();

            await manager.EnterRoomWithoutExitingCurrentRoom(room, true);
        }
        finally
        {
            manager.SetIsChangingRooms(false);
        }
    }
}
