using Keen.Game2.Simulation.WorldObjects.CubeBlocks.Lcd;
using Keen.Game2.Simulation.WorldObjects.CubeGrids.ResourceDistribution.Conveyors;
using Keen.Game2.Simulation.WorldObjects.Items;

namespace SE2Auto.ReadOnlyPrototype;

/// <summary>
/// Compile-time prototype, not a registered game component. Call only from a
/// validated simulation context with an ownership/docking-approved inventory set.
/// </summary>
public static class InventoryDisplay
{
    public static string ReadItem(
        InventoryComponent origin,
        ItemDefinition item,
        IReadOnlySet<InventoryComponent> permittedInventories)
    {
        ArgumentNullException.ThrowIfNull(origin);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(permittedInventories);
        if (!permittedInventories.Contains(origin))
            throw new InvalidOperationException("The display's starting inventory is not permitted.");

        if (origin.ConveyorSystem is null)
            throw new InvalidOperationException("The display has no conveyor system.");
        var counted = new HashSet<InventoryComponent>(ReferenceEqualityComparer.Instance) { origin };
        var total = origin.CountItem(item);
        // Search inbound paths with the actual item filter, not all unfiltered inventories.
        foreach (var inventory in ConveyorSystemComponent.IterateReachableInventories(origin, item, false, true))
        {
            if (!permittedInventories.Contains(inventory) || !counted.Add(inventory))
                continue;
            if (counted.Count > 256)
                throw new InvalidOperationException("Prototype inventory limit exceeded; no complete total available.");
            total += inventory.CountItem(item);
        }

        return $"SE2 auto - read-only\nSelected item total: {total}\nInventories counted: {counted.Count}";
    }

    public static void WriteText(LcdMultiPanelComponent display, int surfaceIndex, string text)
    {
        ArgumentNullException.ThrowIfNull(display);
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfNegative(surfaceIndex);
        var state = display.GetSurfaceState(surfaceIndex);
        if (state.Content != LcdPanelContent.TextAndImage)
            display.SetSurfaceContent(surfaceIndex, LcdPanelContent.TextAndImage);
        if (state.Text != text)
            display.SetSurfaceText(surfaceIndex, text);
    }
}
