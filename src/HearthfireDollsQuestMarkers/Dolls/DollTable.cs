using System.Globalization;
using Mutagen.Bethesda.Plugins;

namespace HearthfireDollsQuestMarkers.Dolls;

/// <summary>
/// The 41 dolls grouped by quest, in the order of every array of the tracker script. That order is part of the save
/// format: it must not change between releases.
/// </summary>
internal sealed class DollTable
{
    public const int MinDollsPerTheme = 3;
    public const int MaxDollsPerTheme = 4;
    public const int ThemeCount = 11;
    public const int DollCount = 41;

    private static readonly ModKey AnchorMaster = ModKey.FromFileName("Skyrim.esm");

    private static readonly string[] Header =
        ["theme", "slot", "doll", "editor_id", "item", "doll_ref", "place_kind", "place", "place_name", "anchor"];

    private DollTable(IReadOnlyList<DollEntry> dolls)
    {
        Dolls = dolls;
        Themes = [.. dolls.Select(d => d.Theme).Distinct()];
        FirstDolls = [.. Themes.Select(theme => dolls.TakeWhile(d => d.Theme != theme).Count()), dolls.Count];
    }

    public IReadOnlyList<DollEntry> Dolls { get; }

    /// <summary>Theme keys, in quest order.</summary>
    public IReadOnlyList<string> Themes { get; }

    /// <summary>Rank of the first doll of each theme, then the number of dolls: theme <c>i</c> spans ranks <c>[i]</c> to <c>[i + 1]</c>.</summary>
    public IReadOnlyList<int> FirstDolls { get; }

    public IEnumerable<DollEntry> Of(string theme) => Dolls.Where(d => d.Theme == theme);

    public static DollTable Load(string path) => Parse(File.ReadAllText(path));

    public static DollTable Parse(string csv)
    {
        var rows = Csv.Parse(csv);
        if (rows.Count == 0 || !rows[0].SequenceEqual(Header))
        {
            throw new ModException($"Table des poupées : en-tête attendu {string.Join(",", Header)}.");
        }

        var dolls = rows.Skip(1).Select((row, i) => ParseRow(row, i + 2)).ToList();
        var problems = Problems(dolls).ToList();
        return problems.Count == 0 ? new DollTable(dolls) : throw ModException.WithDetails("Table des poupées invalide :", problems);
    }

    private static DollEntry ParseRow(IReadOnlyList<string> row, int line)
    {
        if (row.Count != Header.Length
            || !int.TryParse(row[1], NumberStyles.None, CultureInfo.InvariantCulture, out var slot)
            || !TryParseId(row[4], out var item)
            || !TryParseId(row[5], out var reference)
            || !Enum.TryParse<PlaceKind>(row[6], ignoreCase: true, out var kind)
            || !FormKey.TryFactory(row[7], out var place)
            || !TryParseId(row[9], out var anchor))
        {
            throw new ModException($"Table des poupées, ligne {line} illisible : {string.Join(",", row)}");
        }

        return new DollEntry(
            row[0],
            slot,
            row[2],
            row[3],
            new FormKey(DollMod.PluginKey, item),
            new FormKey(DollMod.PluginKey, reference),
            kind,
            place,
            row[8],
            new FormKey(AnchorMaster, anchor));
    }

    private static bool TryParseId(string text, out uint id) =>
        uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out id);

    private static IEnumerable<string> Problems(List<DollEntry> dolls)
    {
        var groups = dolls.GroupBy(d => d.Theme).ToList();
        if (groups.Count != ThemeCount || dolls.Count != DollCount)
        {
            yield return $"{dolls.Count} poupées en {groups.Count} thèmes au lieu de {DollCount} en {ThemeCount}";
        }

        if (!groups.SelectMany(g => g).SequenceEqual(dolls))
        {
            yield return "les poupées d'un thème doivent se suivre";
        }

        foreach (var theme in groups)
        {
            var slots = theme.Select(d => d.Slot).ToList();
            if (slots.Count is < MinDollsPerTheme or > MaxDollsPerTheme || !slots.SequenceEqual(Enumerable.Range(1, slots.Count)))
            {
                yield return $"{theme.Key} : rangs {string.Join(", ", slots)}, attendus de 1 à {MinDollsPerTheme} ou {MaxDollsPerTheme}";
            }
        }

        foreach (var duplicate in Duplicates(dolls, d => d.Key)
            .Concat(Duplicates(dolls, d => d.Item))
            .Concat(Duplicates(dolls, d => d.Reference))
            .Concat(Duplicates(dolls, d => d.Anchor)))
        {
            yield return $"{duplicate} en double";
        }
    }

    private static IEnumerable<object> Duplicates<T>(List<DollEntry> dolls, Func<DollEntry, T> key)
        where T : notnull =>
        dolls.GroupBy(key).Where(g => g.Count() > 1).Select(g => (object)g.Key);
}
