using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

// Thanks to Quipsol and Pikube for the Blitz Events code
/// <summary>
/// Inserts event (?) Node into Blitz node top-bar panel and map.
/// </summary>
internal static class EventRoomMapInsertPatches
{
    // The game owns a static readonly array. A field reference can replace it once
    // during mod initialization so map generation, relics and other readers share the layout.
    // TODO: Check compat with Blitz Events mod
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = nameof(BlitzActMap.pointTypes))]
    private static extern ref MapPointType[] PointTypes(BlitzActMap? declaringType);

    internal static void InsertEventPoint()
    {
        // Check if an event was already inserted, no map ref needed
        ref var pointTypes = ref PointTypes(null);
        if (Array.IndexOf(pointTypes, MapPointType.Unknown) >= 0) 
            return;

        var layout = new List<MapPointType>(pointTypes);
        var shop = layout.IndexOf(MapPointType.Shop);
        // Custom layouts guard. Insert before shop or 3rd or last node
        layout.Insert(shop >= 0 ? shop : Math.Min(2, layout.Count), MapPointType.Unknown);
        pointTypes = layout.ToArray();
    }
}

[HarmonyPatch]
public class EventRoomTopBarIconPatch
{
    // Set the ?-Node textures for the new Blitz map point
    [HarmonyPatch(typeof(NBlitzTopBarMapPoint), "UpdateIcon")]
    [HarmonyPrefix]
    private static void SetUnknownPointIcon(TextureRect ____icon, TextureRect ____outline, MapPoint ____mapPoint)
    {
        if (____mapPoint.PointType is not MapPointType.Unknown)
            return;

        var filename = NNormalMapPoint.IconName(____mapPoint.PointType);
        var path = NNormalMapPoint.IconPath(filename);
        ____icon.Texture = ResourceLoader.Load<Texture2D>(path);
        var path2 = NNormalMapPoint.OutlinePath(NNormalMapPoint.IconName(____mapPoint.PointType));
        ____outline.Texture = ResourceLoader.Load<Texture2D>(path2);
    }
}