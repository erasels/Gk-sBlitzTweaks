using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

// Thanks to Quipsol and Pikube for the Blitz Events code
[HarmonyPatch(typeof(BlitzActMap))]
internal static class EventRoomMapInsertPatches
{
    // This readonly layout is used for map generation and relic calculations
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = nameof(BlitzActMap.pointTypes))]
    private static extern ref MapPointType[] PointTypes(BlitzActMap? declaringType);

    private static MapPointType[]? baseLayout;

    // Insert event nodes per act so that the current act isn't affected if the player changes the amount via config
    [HarmonyPrefix]
    [HarmonyPatch(MethodType.Constructor, typeof(IRunState))]
    private static void SetNewActLayout()
    {
        baseLayout ??= PointTypes(null);
        var layout = baseLayout.Where(type => type != MapPointType.Unknown).ToList();
        int shop = layout.IndexOf(MapPointType.Shop);
        int eventCount = Math.Clamp(Config.BlitzEventNodes, 0, 3);
        // Custom layouts guard. Insert before shop or 3rd or last node
        layout.InsertRange(shop >= 0 ? shop : Math.Min(2, layout.Count), Enumerable.Repeat(MapPointType.Unknown, eventCount));
        PointTypes(null) = layout.ToArray();
    }

    [HarmonyPrefix]
    [HarmonyPatch(MethodType.Constructor, typeof(SerializableActMap), typeof(IRunState))]
    private static void SetSavedActLayout(SerializableActMap saved)
    {
        // Keep the original layout when loading, changes should only affect new Blitz acts
        baseLayout ??= PointTypes(null);
        PointTypes(null) = saved.Points.OrderBy(point => point.Coord.row)
            .Select(point => point.PointType).ToArray();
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