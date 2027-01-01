using System.Text.Json;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GameAssets;

/// <summary>
/// Dolls placed by "AdditionalHearthfireDolls.esp": reference, item, model and position on the world map. A doll in an
/// interior, or in a world off the map such as Blackreach, stands at the exterior door that leads to it, found by
/// following the load doors of Skyrim.esm.
/// Writes dolls.json.
/// </summary>
internal static class Dolls
{
    private static readonly ModKey DollEsp = ModKey.FromNameAndExtension("AdditionalHearthfireDolls.esp");
    private static readonly ModKey SkyrimEsm = ModKey.FromNameAndExtension("Skyrim.esm");
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public static int Export(string data, string dollMod, string output)
    {
        using var skyrim = SkyrimMod.CreateFromBinaryOverlay(new ModPath(SkyrimEsm, Path.Combine(data, SkyrimEsm.FileName)), SkyrimRelease.SkyrimSE);
        using var mod = SkyrimMod.CreateFromBinaryOverlay(new ModPath(DollEsp, Path.Combine(dollMod, DollEsp.FileName)), SkyrimRelease.SkyrimSE);

        // Walled cities and open valleys are child worldspaces sharing Tamriel's coordinates, and its climate or sky. Those
        // without either, such as Blackreach, lie underground with coordinates of their own.
        const WorldspaceParent.Flag outdoors = WorldspaceParent.Flag.UseClimateData | WorldspaceParent.Flag.UseSkyCell;
        var onMap = skyrim.Worldspaces.Where(w => w.FormKey == World.Tamriel
                || (w.Parent is { } parent && parent.Worldspace.FormKey == World.Tamriel && (parent.Flags & outdoors) != 0))
            .Select(w => w.FormKey).ToHashSet();
        var items = mod.MiscItems.ToDictionary(m => m.FormKey);
        var doors = Places(skyrim, onMap).Where(p => p.Ref.TeleportDestination is not null).ToList();
        var dolls = Places(mod, onMap)
            .Where(p => p.Ref.FormKey.ModKey == DollEsp && items.ContainsKey(p.Ref.Base.FormKey))
            .OrderBy(p => p.Ref.FormKey.ID)
            .Select(p => Describe(p, items[p.Ref.Base.FormKey], doors))
            .ToList();

        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "dolls.json"), JsonSerializer.Serialize(dolls, Indented) + "\n");
        Console.WriteLine($"{DollEsp}: {dolls.Count} dolls, {dolls.Count(d => d.Door is not null)} behind a door -> {output}");
        return 0;
    }

    private static Doll Describe(Place place, IMiscItemGetter item, List<Place> doors)
    {
        var model = item.Model ?? throw new InvalidOperationException($"{item.EditorID}: no model");
        if (model.AlternateTextures is { Count: > 0 })
        {
            throw new InvalidOperationException($"{item.EditorID}: alternate textures are not read");
        }
        var door = place.Worldspace is null ? ExteriorDoor(place.Cell, doors) : null;
        var at = (door ?? place).Ref.Placement!.Position;
        return new Doll(
            place.Ref.FormKey.ID.ToString("X6", null),
            item.EditorID ?? "",
            "meshes/" + model.File.GivenPath.Replace('\\', '/'),
            place.Worldspace ?? place.CellName,
            door?.Ref.FormKey.ToString(),
            (door ?? place).Worldspace!,
            Math.Round(at.X, 1),
            Math.Round(at.Y, 1));
    }

    // Breadth first from the cell of the doll; among the nearest exterior doors, the lowest FormID.
    private static Place ExteriorDoor(FormKey start, List<Place> doors)
    {
        var byRef = doors.ToDictionary(d => d.Ref.FormKey);
        var byCell = doors.Where(d => d.Worldspace is null).ToLookup(d => d.Cell);
        var seen = new HashSet<FormKey> { start };
        var frontier = new List<FormKey> { start };
        while (frontier.Count > 0)
        {
            var targets = frontier.SelectMany(cell => byCell[cell])
                .Select(d => byRef.GetValueOrDefault(d.Ref.TeleportDestination!.Door.FormKey))
                .OfType<Place>().OrderBy(d => d.Ref.FormKey.ID).ToList();
            if (targets.Find(d => d.Worldspace is not null) is { } exit)
            {
                return exit;
            }
            frontier = targets.Select(d => d.Cell).Where(seen.Add).ToList();
        }
        throw new InvalidOperationException($"no exterior door leads to cell {start}");
    }

    private static IEnumerable<Place> Places(ISkyrimModGetter mod, HashSet<FormKey> onMap)
    {
        var interiors = mod.Cells.Records.SelectMany(b => b.SubBlocks).SelectMany(s => s.Cells)
            .SelectMany(c => InCell(c, c.FormKey, c.EditorID, null));
        var exteriors = mod.Worldspaces.SelectMany(w => w.SubCells.SelectMany(b => b.Items).SelectMany(s => s.Items)
            .Concat(w.TopCell is { } top ? [top] : [])
            .SelectMany(c => onMap.Contains(w.FormKey) ? InCell(c, c.FormKey, c.EditorID, w.EditorID) : InCell(c, w.FormKey, w.EditorID, null)));
        return interiors.Concat(exteriors);
    }

    private static IEnumerable<Place> InCell(ICellGetter cell, FormKey space, string? name, string? worldspace) =>
        cell.Persistent.Concat(cell.Temporary).OfType<IPlacedObjectGetter>()
            .Where(r => r.Placement is not null)
            .Select(r => new Place(r, space, name ?? space.ToString(), worldspace));

    private sealed record Place(IPlacedObjectGetter Ref, FormKey Cell, string CellName, string? Worldspace);

    private sealed record Doll(string Ref, string Item, string Model, string Space, string? Door, string Worldspace, double X, double Y);
}
