using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace GkBlitzTweaks.GkBlitzTweaksCode.Patches;

/// <summary>Fits the expanded stock into the merchant screen and onto the rug</summary>
[HarmonyPatch]
internal static class BlitzMerchantLayoutPatch
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
    private static void FitShopSlots(NMerchantInventory __instance, MerchantInventory inventory)
    {
        var container = __instance._blitzContainer;
        var count = inventory.BlitzEntries.Count;
        if (container == null || count <= container.GetChildCount())
            return;

        // Instantiate the same scene so each offer gets its own hitbox, effects and signals
        var template = container.GetChild<NBlitzMerchantSlot>(0);
        var scene = GD.Load<PackedScene>(template.SceneFilePath);
        while (container.GetChildCount() < count)
            container.AddChild(scene.Instantiate<NBlitzMerchantSlot>());

        // Fill down each column so the two guaranteed offers sit together on the left
        var columns = (count + 1) / 2;
        var spacing = 1360f / columns;
        var scale = Math.Min(1f, spacing / 300f);
        // Hover tweens reset the slot's own scale
        container.Scale = Vector2.One * scale;
        for (var i = 0; i < count; i++)
        {
            var slot = container.GetChild<NBlitzMerchantSlot>(i);
            var center = new Vector2(195f + spacing * (i / 2 + 0.5f), i % 2 == 0 ? 320f : 675f);
            slot.Position = center / scale;
        }
    }

    [HarmonyTranspiler]
    [HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.UpdateBlitzNavigation))]
    private static IEnumerable<CodeInstruction> UseShopRows(IEnumerable<CodeInstruction> instructions)
    {
        var chunk = CodeInstruction.Call(() => Enumerable.Chunk<NMerchantSlot>(default!, 3));
        foreach (var instruction in instructions)
        {
            if (Equals(instruction.operand, chunk.operand))
                instruction.operand = CodeInstruction.Call(() => GetShopRows(default!, 3)).operand;
            yield return instruction;
        }
    }

    private static IEnumerable<NMerchantSlot[]> GetShopRows(IEnumerable<NMerchantSlot> slots, int columns)
    {
        // Use the visible rows so the game's stocked-neighbor checks follow the screen
        var visible = slots.ToList();
        if (visible.Count <= 6)
            return visible.Chunk(columns);
        return visible.GroupBy(slot => slot.Position.Y).OrderBy(row => row.Key)
            .Select(row => row.OrderBy(slot => slot.Position.X).ToArray());
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(NBlitzMerchantSlot), "CreateHoverTip")]
    private static void AlignShopTip(NBlitzMerchantSlot __instance)
    {
        var count = __instance.GetParent().GetChildCount();
        if (count <= 6 || !NHoverTipSet._activeHoverTips.TryGetValue(__instance, out var tip))
            return;

        var lastColumn = (count - 1) / 2;
        var alignment = __instance.GetIndex() / 2 == lastColumn ? HoverTipAlignment.Left : HoverTipAlignment.Right;
        tip.SetAlignment(__instance._hitbox, alignment);
    }

    // Rearrange the small items on the Blitz Merchant rug (not the screen)
    [HarmonyPrefix]
    [HarmonyPatch(typeof(NBlitzMerchantButton), nameof(NBlitzMerchantButton.Setup))]
    private static void FitRugTokens(NBlitzMerchantButton __instance, MerchantInventory inventory)
    {
        var originals = __instance.TokenSlots;
        var count = inventory.BlitzEntries.Count;
        if (count <= originals.Length)
            return;

        // Spread each row between its original ends and keep each token on a nearby Spine anchor
        var tokens = new Sprite2D[count];
        var firstRow = (count + 1) / 2;
        var firstAnchorRow = (originals.Length + 1) / 2;
        FitRugRow(originals[..firstAnchorRow], tokens.AsSpan(0, firstRow));
        FitRugRow(originals[firstAnchorRow..], tokens.AsSpan(firstRow));
        __instance.TokenSlots = tokens;
    }

    private static void FitRugRow(Sprite2D[] anchors, Span<Sprite2D> tokens)
    {
        var start = anchors[0].GlobalPosition;
        var end = anchors[^1].GlobalPosition;
        var scale = anchors.Length / (float)tokens.Length;
        var lastAnchor = -1;
        for (var i = 0; i < tokens.Length; i++)
        {
            var fraction = i / (float)Math.Max(1, tokens.Length - 1);
            var index = Mathf.RoundToInt(fraction * (anchors.Length - 1));
            var anchor = anchors[index];
            var token = anchor;
            if (index == lastAnchor)
            {
                token = new Sprite2D { Rotation = anchor.Rotation };
                anchor.GetParent().AddChild(token);
            }

            token.GlobalPosition = start.Lerp(end, fraction);
            token.Scale = Vector2.One * scale;
            tokens[i] = token;
            lastAnchor = index;
        }
    }
}
