using HearthfireDollsQuestMarkers.Dolls;
using Mutagen.Bethesda.Plugins;

namespace HearthfireDollsQuestMarkers.Generation;

/// <summary>
/// FormIDs and EditorIDs of every record of the plugin. A save stores script state and quest progress by FormID: none
/// of them may ever change. They stay in the range of light plugins that every game version reads (0x800 to 0xFFF).
/// </summary>
internal static class ModRecords
{
    public static readonly FormKey TrackerQuest = Own(0x800);
    public static readonly FormKey MenuQuest = Own(0x801);
    public static readonly FormKey WelcomeMessage = Own(0x802);
    public static readonly FormKey DollList = Own(0x803);

    public const string TrackerQuestEditorId = "HFDQM_TrackerQuest";
    public const string MenuQuestEditorId = "HFDQM_MenuQuest";
    public const string WelcomeMessageEditorId = "HFDQM_WelcomeMessage";
    public const string DollListEditorId = "HFDQM_DollList";

    private const uint FirstThemeQuest = 0x810;

    public static FormKey ThemeQuest(int themeIndex) => Own(FirstThemeQuest + (uint)themeIndex);

    public static string ThemeQuestEditorId(string theme) => $"HFDQM_Quest_{char.ToUpperInvariant(theme[0])}{theme[1..]}";

    /// <summary>Every record of the plugin with its EditorID.</summary>
    public static IReadOnlyDictionary<FormKey, string> All(DollTable table)
    {
        var records = new Dictionary<FormKey, string>
        {
            [TrackerQuest] = TrackerQuestEditorId,
            [MenuQuest] = MenuQuestEditorId,
            [WelcomeMessage] = WelcomeMessageEditorId,
            [DollList] = DollListEditorId,
        };
        for (var i = 0; i < table.Themes.Count; i++)
        {
            records.Add(ThemeQuest(i), ThemeQuestEditorId(table.Themes[i]));
        }

        return records;
    }

    private static FormKey Own(uint id) => new(ModInfo.PluginKey, id);
}
