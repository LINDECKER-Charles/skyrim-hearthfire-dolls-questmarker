using HearthfireDollsQuestMarkers.Dolls;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace HearthfireDollsQuestMarkers.Verification;

/// <summary>Where the dolls stand in the game: the place named by their objective and the anchor of their marker.</summary>
internal sealed class DollSurroundings(DollTable table, ISkyrimModGetter dolls, ISkyrimModGetter game)
{
    private const int InitiallyDisabled = 0x800;
    private const int Deleted = 0x20;
    private const int Persistent = 0x400;

    /// <summary>A marker on its anchor must already lead to the doll: about 30 metres.</summary>
    private const float MaxAnchorDistance = 2000;

    private readonly Dictionary<FormKey, ILocationGetter> _locations = game.Locations.ToDictionary(l => l.FormKey);

    /// <summary>Interior cell of each doll standing in one.</summary>
    private readonly Dictionary<FormKey, FormKey> _interiors = dolls.Cells.EnumerateMajorRecords<ICellGetter>()
        .SelectMany(cell => Placed(cell).Select(placed => (placed.FormKey, Cell: cell.FormKey)))
        .ToDictionary(p => p.FormKey, p => p.Cell);

    /// <summary>World of each doll standing outside.</summary>
    private readonly Dictionary<FormKey, FormKey> _worlds = dolls.Worldspaces
        .SelectMany(world => world.EnumerateMajorRecords<IPlacedObjectGetter>().Select(placed => (placed.FormKey, World: world.FormKey)))
        .ToDictionary(p => p.FormKey, p => p.World);

    private readonly Dictionary<FormKey, P3Float> _positions = dolls.EnumerateMajorRecords<IPlacedObjectGetter>()
        .ToDictionary(p => p.FormKey, PositionOf);

    public IEnumerable<string> PlaceProblems()
    {
        var cells = game.Cells.EnumerateMajorRecords<ICellGetter>().Where(c => _interiors.ContainsValue(c.FormKey)).ToDictionary(c => c.FormKey);
        foreach (var doll in table.Dolls)
        {
            var name = _locations.GetValueOrDefault(doll.Place)?.Name?.String;
            if (name != doll.PlaceName)
            {
                yield return $"{doll} : lieu {doll.Place} nommé « {name ?? "(absent)"} », « {doll.PlaceName} » dans la table";
            }

            if (doll.PlaceKind == PlaceKind.In
                && _interiors.TryGetValue(doll.Reference, out var cell)
                && !WithParents(cells.GetValueOrDefault(cell)?.Location.FormKey).Contains(doll.Place))
            {
                yield return $"{doll} : sa cellule {cell} n'est pas dans {doll.PlaceName}";
            }
        }
    }

    public IEnumerable<string> AnchorProblems()
    {
        var anchors = table.Dolls.Select(d => d.Anchor).ToHashSet();
        var standing = game.Cells.EnumerateMajorRecords<ICellGetter>().Select(cell => (Where: cell.FormKey, cell.Persistent))
            .Concat(game.Worldspaces.Where(w => w.TopCell is not null).Select(world => (Where: world.FormKey, world.TopCell!.Persistent)))
            .SelectMany(s => s.Persistent.OfType<IPlacedObjectGetter>().Where(p => anchors.Contains(p.FormKey)).Select(p => (s.Where, Anchor: p)))
            .ToDictionary(s => s.Anchor.FormKey);
        foreach (var doll in table.Dolls)
        {
            if (!standing.TryGetValue(doll.Anchor, out var found))
            {
                yield return $"{doll} : ancrage {doll.Anchor} absent ou temporaire";
                continue;
            }

            var flags = found.Anchor.MajorRecordFlagsRaw;
            if ((flags & Persistent) == 0 || (flags & (InitiallyDisabled | Deleted)) != 0 || found.Anchor.EnableParent is not null)
            {
                yield return $"{doll} : ancrage {doll.Anchor} temporaire, ou qui peut être désactivé";
            }

            if (found.Where != (_interiors.TryGetValue(doll.Reference, out var cell) ? cell : _worlds.GetValueOrDefault(doll.Reference)))
            {
                yield return $"{doll} : ancrage {doll.Anchor} dans une autre cellule";
            }
            else if ((PositionOf(found.Anchor) - _positions[doll.Reference]).Magnitude is > MaxAnchorDistance and var distance)
            {
                yield return $"{doll} : ancrage {doll.Anchor} à {distance:F0} unités de la poupée";
            }
        }
    }

    private HashSet<FormKey> WithParents(FormKey? location)
    {
        var chain = new HashSet<FormKey>();
        while (location is { } key && _locations.TryGetValue(key, out var record) && chain.Add(key))
        {
            location = record.ParentLocation.FormKey;
        }

        return chain;
    }

    private static P3Float PositionOf(IPlacedObjectGetter placed) => placed.Placement?.Position ?? default;

    private static IEnumerable<IPlacedGetter> Placed(ICellGetter cell) => cell.Persistent.Concat(cell.Temporary);
}
