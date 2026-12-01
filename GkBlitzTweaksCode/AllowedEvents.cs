using MegaCrit.Sts2.Core.Models;

namespace GkBlitzTweaks.GkBlitzTweaksCode;

// Thanks to Quipsol and Pikube for the Blitz Events code
/// <summary>
///     Keeps track of eligible events and supplies interop method for mods in case
///     automatic filtering doesn't work correctly for them.
/// </summary>
public static class AllowedEvents
{
    private static readonly Dictionary<Type, bool> Eligibility = new();
    private static readonly HashSet<Type> ManuallyForbidden = [];

    // Check whether a given EventModel can spawn in Blitz with caching
    internal static bool IsAllowed(EventModel eventModel)
    {
        var eventType = eventModel.GetType();
        if (ManuallyForbidden.Contains(eventType))
            return false;
        if (!Eligibility.TryGetValue(eventType, out var allowed))
            Eligibility[eventType] = allowed = EventParser.IsAllowed(eventType);
        return allowed;
    }

    /// Interop method to add an event to Blitz mode, overriding automatic filtering.
    public static void AddEvents(EventModel eventModel)
    {
        Eligibility[eventModel.GetType()] = true;
    }

    /// Interop method to add events to Blitz mode.
    public static void AddEvents(IEnumerable<EventModel> eventModels)
    {
        foreach (var eventModel in eventModels)
            AddEvents(eventModel);
    }

    /// <summary>Excludes an event even if another mod allows it.</summary>
    public static void RemoveEvents(EventModel eventModel)
    {
        ManuallyForbidden.Add(eventModel.GetType());
    }

    /// <summary>Excludes multiple events from Blitz.</summary>
    public static void RemoveEvents(IEnumerable<EventModel> eventModels)
    {
        foreach (var eventModel in eventModels)
            RemoveEvents(eventModel);
    }
}