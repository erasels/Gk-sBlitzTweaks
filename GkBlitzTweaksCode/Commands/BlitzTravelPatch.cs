using HarmonyLib;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Debug;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Runs;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Commands;

/// <summary>
///     Makes the travel command work in Blitz. Clicking on the top panel map nodes moves you to that room.
/// </summary>
[HarmonyPatch]
internal static class BlitzTravelPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(NBlitzTopBarMapPoint), nameof(NBlitzTopBarMapPoint._Ready))]
    private static void ConnectTravel(NBlitzTopBarMapPoint __instance)
    {
        __instance.Released += _ =>
        {
            if (NMapScreen.Instance is { IsDebugTravelEnabled: true, IsTraveling: false } && !RunManager.Instance.IsChangingRooms)
                // Dispatch through the console so multiplayer partners travel together.
                NDevConsole.Instance?._devConsole.ProcessCommand($"travel {__instance.Point.coord.row}");
        };
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(TravelConsoleCmd), nameof(TravelConsoleCmd.Process))]
    private static bool TravelToRow(string[] args, ref CmdResult __result)
    {
        var manager = RunManager.Instance;
        var state = manager.State;
        if (args.Length == 0 || state?.Map is not BlitzActMap map)
            return true;

        var screen = NMapScreen.Instance;
        if (screen is not { IsDebugTravelEnabled: true, IsTraveling: false } || manager.IsChangingRooms)
            __result = new CmdResult(false, "Enable travel and wait for the current room to finish loading.");
        else if (args.Length != 1 || !int.TryParse(args[0], out var row) || map.GetMapPoints().Find(point => point.coord.row == row) is not { } point)
            __result = new CmdResult(false, "Unknown Blitz map node.");
        else if (state.CurrentMapCoord == point.coord)
            __result = new CmdResult(false, "Already at this node.");
        else
            __result = new CmdResult(Travel(state, point, screen), true, $"Traveling to {point.PointType}.");

        return false;
    }

    private static async Task Travel(RunState state, MapPoint point, NMapScreen screen)
    {
        screen.IsTraveling = true;
        try
        {
            // Clear the old route from this row so normal progression works after a jump back
            state._visitedMapCoords.RemoveAll(coord => coord.row >= point.coord.row);
            await NRun.Instance!.GlobalUi.TopBar.BlitzMap.TravelToMapCoord(point.coord);
        }
        finally
        {
            screen.IsTraveling = false;
        }
    }
}