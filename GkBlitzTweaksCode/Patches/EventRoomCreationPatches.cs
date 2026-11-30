using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

// Thanks to Quipsol and Pikube for the Blitz Events code
[HarmonyPatch]
public class EventRoomCreationPatches
{
    // Inserted ?-Node should always be an event
    [HarmonyPatch(typeof(RunManager), "RollRoomTypeFor")]
    [HarmonyPrefix]
    private static bool CheckForBlitzEventRoom(MapPointType pointType, ref RoomType __result)
    {
        var isBlitz = RunManager.Instance.State!.GameMode is GameMode.Blitz;
        if (!isBlitz)
            return true;

        var isUnknown = pointType is MapPointType.Unknown;
        if (!isUnknown)
            return true;
        
        __result = RoomType.Event;
        return false;
    }


    // Enforce only applicable events to spawn
    [HarmonyPatch(typeof(RoomSet), nameof(RoomSet.NextEvent), MethodType.Getter)]
    [HarmonyPrefix]
    private static bool FilterEventsForBlitz(RoomSet __instance, ref EventModel __result)
    {
        var runState = RunManager.Instance.State!;
        if (runState.GameMode is not GameMode.Blitz)
            return true;

        var allowedEvents = __instance.events.Where(AllowedEvents.IsAllowed).ToList();
        if (allowedEvents.Count == 0)
            return true;

        // Keep the room set’s order and wrap its visit counter over the shorter list
        __result = allowedEvents[__instance.eventsVisited % allowedEvents.Count];
        return false;
    }
}