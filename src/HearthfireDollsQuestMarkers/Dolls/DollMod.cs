using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace HearthfireDollsQuestMarkers.Dolls;

/// <summary>
/// What this mod relies on in <c>AdditionalHearthfireDolls.esp</c>, checked against the doll table. A translation keeps
/// the same FormIDs and passes; any other edition that moved them is refused.
/// </summary>
internal static class DollMod
{
    public const string PluginFileName = "AdditionalHearthfireDolls.esp";

    public static readonly ModKey PluginKey = ModKey.FromFileName(PluginFileName);

    public static IEnumerable<string> Problems(ISkyrimModGetter plugin, DollTable table)
    {
        var placed = plugin.EnumerateMajorRecords<IPlacedObjectGetter>().ToDictionary(r => r.FormKey);
        var items = plugin.MiscItems.ToDictionary(m => m.FormKey);
        foreach (var doll in table.Dolls)
        {
            if (!items.TryGetValue(doll.Item, out var item) || item.EditorID != doll.EditorId)
            {
                yield return $"{doll} : objet {doll.Item} absent ou différent de {doll.EditorId}";
            }

            if (!placed.TryGetValue(doll.Reference, out var reference) || reference.Base.FormKey != doll.Item)
            {
                yield return $"{doll} : référence absente, ou d'un autre objet";
            }
        }

        foreach (var reference in placed.Values.Where(r => items.ContainsKey(r.Base.FormKey) && table.Dolls.All(d => d.Reference != r.FormKey)))
        {
            yield return $"{reference.FormKey} : poupée posée dans le monde, absente de la table";
        }
    }

    /// <exception cref="ModException">The plugin does not match the table.</exception>
    public static void Check(ISkyrimModGetter plugin, DollTable table)
    {
        var problems = Problems(plugin, table).ToList();
        if (problems.Count > 0)
        {
            throw ModException.WithDetails($"{PluginFileName} ne correspond pas à la table des poupées :", problems);
        }
    }
}
