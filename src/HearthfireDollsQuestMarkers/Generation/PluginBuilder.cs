using HearthfireDollsQuestMarkers.Dolls;
using HearthfireDollsQuestMarkers.Papyrus;
using HearthfireDollsQuestMarkers.Texts;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Strings;
using Noggog;

namespace HearthfireDollsQuestMarkers.Generation;

/// <summary>
/// Builds the plugin from the doll table and the texts: a hidden tracker quest, the quest of the menu, the list of the
/// dolls, and one journal quest per theme. It only adds records: nothing of the game nor of Additional Hearthfire Dolls is overridden.
/// </summary>
internal sealed class PluginBuilder(DollTable table, IReadOnlyDictionary<string, ModTexts> texts)
{
    public const ushort StartedStage = 10;
    public const ushort CompletedStage = 100;

    /// <summary>Header version read by every Special Edition runtime.</summary>
    public const float HeaderVersion = 1.70f;

    /// <summary>Start Game Enabled, with the bit the Creation Kit writes along with it.</summary>
    public const Quest.Flag AlwaysOn = (Quest.Flag)0x11;

    /// <summary>Record version of Special Edition and quest version, as the Creation Kit writes them.</summary>
    public const ushort FormVersion = 44;
    public const byte QuestFormVersion = 255;

    private const byte ThemeQuestPriority = 50;

    /// <summary>Time the welcome notification stays on screen; 2 on those of the game.</summary>
    private const uint WelcomeSeconds = 6;

    public static readonly IReadOnlyList<ModKey> Masters = [ModKey.FromFileName("Skyrim.esm"), DollMod.PluginKey];

    public static string DollAlias(int slot) => $"Doll{slot}";

    public static string PlaceAlias(int slot) => $"Place{slot}";

    /// <summary>The tracker script reaches the marker of a doll by this ID: its rank in the quest.</summary>
    public static uint DollAliasId(int slot) => (uint)slot - 1;

    public static uint PlaceAliasId(int slot) => (uint)(slot - 1 + DollTable.MaxDollsPerTheme);

    /// <summary>
    /// Objective text of a doll. Its name is written in full: the alias that carries its marker may hold another
    /// reference. The journal replaces the tag of the place by its name in the language of the game.
    /// </summary>
    public static string ObjectiveText(ModTexts texts, DollEntry doll) =>
        texts.Objectives.For(doll.PlaceKind, texts.Dolls[doll.Key], Aliases.TextTag(PlaceAlias(doll.Slot)));

    public SkyrimMod Build()
    {
        var mod = new SkyrimMod(ModInfo.PluginKey, SkyrimRelease.SkyrimSE, HeaderVersion);
        mod.ModHeader.Flags |= SkyrimModHeader.HeaderFlag.Small | SkyrimModHeader.HeaderFlag.Localized;
        mod.ModHeader.Author = ModInfo.Author;
        mod.ModHeader.Description = $"{ModInfo.VersionStamp} journal quests and markers for the 41 dolls of Additional Hearthfire Dolls.";
        mod.ModHeader.MasterReferences.SetTo(Masters.Select(m => new MasterReference { Master = m }));

        mod.Quests.Add(TrackerQuest());
        mod.Quests.Add(MenuQuest());
        for (var i = 0; i < table.Themes.Count; i++)
        {
            mod.Quests.Add(ThemeQuest(i));
        }

        mod.Messages.Add(new Message(ModRecords.WelcomeMessage, SkyrimRelease.SkyrimSE)
        {
            EditorID = ModRecords.WelcomeMessageEditorId,
            FormVersion = FormVersion,
            Description = Translated(t => t.Welcome),
            DisplayTime = WelcomeSeconds,

            // Unused by the game, always four bytes in its own messages.
            INAM = new byte[4],
        });
        var list = new FormList(ModRecords.DollList, SkyrimRelease.SkyrimSE) { EditorID = ModRecords.DollListEditorId, FormVersion = FormVersion };
        list.Items.AddRange(table.Dolls.Select(d => new FormLink<ISkyrimMajorRecordGetter>(d.Item)));
        mod.FormLists.Add(list);
        mod.ModHeader.Stats.NextFormID = ModRecords.All(table).Keys.Max(k => k.ID) + 1;
        return mod;
    }

    private Quest TrackerQuest()
    {
        var quest = NewQuest(ModRecords.TrackerQuest, ModRecords.TrackerQuestEditorId);
        quest.Flags = AlwaysOn;
        quest.Aliases.Add(Aliases.Player());
        quest.NextAliasID = Aliases.PlayerId + 1;
        var dollList = ScriptBindings.Object(ModScripts.DollListProperty, ModRecords.DollList);
        quest.VirtualMachineAdapter = ScriptBindings.Adapter(
            quest.FormKey,
            ScriptBindings.Script(
                ModScripts.Tracker,
                ScriptBindings.Objects(ModScripts.TrackerProperties.ThemeQuests, table.Themes.Select((_, i) => ModRecords.ThemeQuest(i))),
                ScriptBindings.Ints(ModScripts.TrackerProperties.FirstDolls, table.FirstDolls),
                dollList,
                ScriptBindings.Ints(ModScripts.TrackerProperties.DollRefs, table.Dolls.Select(d => (int)d.Reference.ID)),
                ScriptBindings.Objects(ModScripts.TrackerProperties.Anchors, table.Dolls.Select(d => d.Anchor)),
                ScriptBindings.Objects(ModScripts.TrackerProperties.Places, table.Dolls.Select(d => d.Place)),
                ScriptBindings.Object(ModScripts.TrackerProperties.WelcomeMessage, ModRecords.WelcomeMessage)),
            [(Aliases.PlayerId, ScriptBindings.Script(ModScripts.PlayerAlias, dollList.DeepCopy()))]);
        return quest;
    }

    private static Quest MenuQuest()
    {
        var quest = NewQuest(ModRecords.MenuQuest, ModRecords.MenuQuestEditorId);
        quest.Flags = AlwaysOn;
        quest.Aliases.Add(Aliases.Player());
        quest.NextAliasID = Aliases.PlayerId + 1;
        quest.VirtualMachineAdapter = ScriptBindings.Adapter(
            quest.FormKey,
            ScriptBindings.Script(ModScripts.Config, ScriptBindings.Object(ModScripts.TrackerProperty, ModRecords.TrackerQuest)),
            [(Aliases.PlayerId, ScriptBindings.Script(ModScripts.SkyUiPlayerLoadGameAlias))]);
        return quest;
    }

    /// <summary>
    /// Not Run Once: starting the quest again after it was hidden resets its stages and objectives. Each marker starts on
    /// its anchor; the tracker script moves it to the doll.
    /// </summary>
    private Quest ThemeQuest(int index)
    {
        var theme = table.Themes[index];
        var quest = NewQuest(ModRecords.ThemeQuest(index), ModRecords.ThemeQuestEditorId(theme));
        quest.Name = Translated(t => t.Themes[theme].Title);
        quest.Type = Quest.TypeEnum.SideQuest;
        quest.Priority = ThemeQuestPriority;
        quest.Stages.Add(Stage(StartedStage, Translated(t => t.Themes[theme].Started), flags: null));
        quest.Stages.Add(Stage(CompletedStage, Translated(t => t.Themes[theme].Completed), QuestLogEntry.Flag.CompleteQuest));
        foreach (var doll in table.Of(theme))
        {
            quest.Aliases.Add(Aliases.Reference(DollAliasId(doll.Slot), DollAlias(doll.Slot), Aliases.Lenient, doll.Anchor));
            var objective = new QuestObjective { Index = doll.Objective, Flags = 0, DisplayText = Translated(t => ObjectiveText(t, doll)) };
            objective.Targets.Add(new QuestObjectiveTarget { AliasID = (int)DollAliasId(doll.Slot) });
            quest.Objectives.Add(objective);
        }

        foreach (var doll in table.Of(theme))
        {
            quest.Aliases.Add(Aliases.Place(PlaceAliasId(doll.Slot), PlaceAlias(doll.Slot), Aliases.NamedInText, doll.Place));
        }

        quest.NextAliasID = PlaceAliasId(DollTable.MaxDollsPerTheme) + 1;
        quest.VirtualMachineAdapter = ScriptBindings.Adapter(
            quest.FormKey,
            script: null,
            table.Of(theme).Select(doll => (
                DollAliasId(doll.Slot),
                ScriptBindings.Script(ModScripts.MarkerAlias, ScriptBindings.Object(ModScripts.TrackerProperty, ModRecords.TrackerQuest)))));
        return quest;
    }

    private static Quest NewQuest(FormKey key, string editorId) => new(key, SkyrimRelease.SkyrimSE)
    {
        EditorID = editorId,
        FormVersion = FormVersion,
        QuestFormVersion = QuestFormVersion,
        Type = Quest.TypeEnum.None,
    };

    private static QuestStage Stage(ushort index, TranslatedString log, QuestLogEntry.Flag? flags)
    {
        var stage = new QuestStage { Index = index };
        stage.LogEntries.Add(new QuestLogEntry { Flags = flags ?? 0, Entry = log });
        return stage;
    }

    private TranslatedString Translated(Func<ModTexts, string> text) =>
        new(Language.English, StringTables.Written.Select(w => new KeyValuePair<Language, string>(w.Language, text(texts[w.TextsName]))));
}
