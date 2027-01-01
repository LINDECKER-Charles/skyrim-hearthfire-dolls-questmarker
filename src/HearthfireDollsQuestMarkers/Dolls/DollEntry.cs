using Mutagen.Bethesda.Plugins;

namespace HearthfireDollsQuestMarkers.Dolls;

/// <summary>How a doll stands relative to its place: the objective text says so.</summary>
internal enum PlaceKind
{
    /// <summary>Inside the named place.</summary>
    In,

    /// <summary>Outside, the place being the nearest one the game names.</summary>
    Near,
}

/// <summary>One row of <c>data/dolls.csv</c>.</summary>
/// <param name="Theme">Key of the quest, as in the text files.</param>
/// <param name="Slot">Position in the quest, from 1.</param>
/// <param name="Key">Key of the doll, as in the text files.</param>
/// <param name="EditorId">EditorID of the item, to check the row: a translation keeps it.</param>
/// <param name="Item">Item of the doll.</param>
/// <param name="Reference">Doll placed in the world.</param>
/// <param name="PlaceName">English name of the location, to check the row; the game shows its own.</param>
/// <param name="Anchor">Persistent reference of the game standing near the doll: carries the marker until the doll is in memory.</param>
internal sealed record DollEntry(
    string Theme,
    int Slot,
    string Key,
    string EditorId,
    FormKey Item,
    FormKey Reference,
    PlaceKind PlaceKind,
    FormKey Place,
    string PlaceName,
    FormKey Anchor)
{
    /// <summary>Journal index of the doll's objective.</summary>
    public ushort Objective => (ushort)(Slot * 10);

    public override string ToString() => $"{Key} ({Reference})";
}
