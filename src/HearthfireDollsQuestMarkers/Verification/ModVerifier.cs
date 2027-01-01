using HearthfireDollsQuestMarkers.Dolls;
using HearthfireDollsQuestMarkers.Generation;
using HearthfireDollsQuestMarkers.Papyrus;
using HearthfireDollsQuestMarkers.Texts;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Strings;

namespace HearthfireDollsQuestMarkers.Verification;

/// <summary>
/// Reads a built mod folder back from disk and compares it with its sources: the doll table, the texts, the scripts, the
/// game and every installed <c>AdditionalHearthfireDolls.esp</c>. It shares the names and FormIDs of the generator, not its code.
/// </summary>
internal sealed class ModVerifier(DollTable table, IReadOnlyDictionary<string, ModTexts> texts, ScriptSources sources, string modDirectory)
{
    private readonly List<CheckResult> _checks = [];

    /// <param name="dollMods">Installed plugins, original and translations.</param>
    /// <param name="gameDataDirectory">Folder of the game masters.</param>
    public VerificationResult Verify(IReadOnlyList<string> dollMods, string gameDataDirectory)
    {
        var files = ShippedFile.In(modDirectory);
        Check("Fichiers du mod", $"{ModLayout.Files.Count} fichiers", FileProblems(files));
        if (!_checks[0].Passed)
        {
            return new VerificationResult(_checks, files);
        }

        using var plugin = SkyrimMod.CreateFromBinaryOverlay(ModLayout.PathIn(modDirectory, ModInfo.PluginFileName), SkyrimRelease.SkyrimSE);
        var quests = plugin.Quests.ToDictionary(q => q.FormKey);
        Check("En-tête et enregistrements", $"{ModRecords.All(table).Count} enregistrements, tous ajoutés", RecordProblems(plugin));
        Check("Suivi, menu et accueil", "quêtes lancées avec la partie, scripts sur l'alias du joueur, message en notification", ServiceProblems(plugin, quests));
        Check("Quêtes de poupées", $"{table.Themes.Count} quêtes, {table.Dolls.Count} objectifs et cibles", table.Themes.SelectMany((t, i) => ThemeProblems(quests, t, i)));
        Check("Aucun verrou d'inventaire", "aucun alias « objet de quête »", LockProblems(plugin));
        Check("Textes du journal", $"{GameLanguage.All.Count} langues", TextProblems(plugin));
        Check("Textes du menu", $"{GameLanguage.All.Count} langues, clés du script", MenuProblems());
        Check("Scripts", $"{ModScripts.All.Count} scripts, sources et version", ScriptProblems());
        Check("Propriétés des scripts", "toutes liées, types du script compilé, valeurs de la table", PropertyProblems(plugin, quests));
        foreach (var path in dollMods)
        {
            using var original = SkyrimMod.CreateFromBinaryOverlay(path, SkyrimRelease.SkyrimSE);
            Check(
                $"Correspondance avec {DollMod.PluginFileName}",
                $"« {Path.GetFileName(Path.GetDirectoryName(path))} », SHA-256 `{FileHash.Sha256(path)}`",
                DollMod.Problems(original, table));
        }

        using var game = SkyrimMod.CreateFromBinaryOverlay(Path.Combine(gameDataDirectory, "Skyrim.esm"), SkyrimRelease.SkyrimSE);
        using var dolls = SkyrimMod.CreateFromBinaryOverlay(dollMods[0], SkyrimRelease.SkyrimSE);
        var surroundings = new DollSurroundings(table, dolls, game);
        Check("Lieux", "nom du lieu, lieu des cellules intérieures ou lieu qui le contient", surroundings.PlaceProblems());
        Check("Ancrages", $"{table.Dolls.Count} références persistantes du jeu, dans la cellule ou le monde de leur poupée", surroundings.AnchorProblems());
        return new VerificationResult(_checks, files);
    }

    private void Check(string name, string scope, IEnumerable<string> problems) => _checks.Add(new CheckResult(name, scope, [.. problems]));

    private static IEnumerable<string> FileProblems(IReadOnlyList<ShippedFile> files)
    {
        var present = files.Select(f => f.RelativePath).ToList();
        return
        [
            .. ModLayout.Files.Except(present, StringComparer.Ordinal).Select(f => $"{f} : manquant"),
            .. present.Except(ModLayout.Files, StringComparer.Ordinal).Select(f => $"{f} : ne fait pas partie du mod"),
            .. files.Where(f => f.Size == 0).Select(f => $"{f.RelativePath} : vide"),
        ];
    }

    private IEnumerable<string> RecordProblems(ISkyrimModGetter plugin)
    {
        const SkyrimModHeader.HeaderFlag Flags = SkyrimModHeader.HeaderFlag.Small | SkyrimModHeader.HeaderFlag.Localized;
        if (plugin.ModHeader.Flags != Flags)
        {
            yield return $"drapeaux {plugin.ModHeader.Flags} au lieu de {Flags}";
        }

        if (plugin.ModHeader.Stats.Version != PluginBuilder.HeaderVersion)
        {
            yield return $"version d'en-tête {plugin.ModHeader.Stats.Version} au lieu de {PluginBuilder.HeaderVersion}";
        }

        if (!plugin.ModHeader.MasterReferences.Select(m => m.Master).SequenceEqual(PluginBuilder.Masters))
        {
            yield return $"masters {string.Join(", ", plugin.ModHeader.MasterReferences.Select(m => m.Master))}";
        }

        if (plugin.ModHeader.Description?.StartsWith(ModInfo.VersionStamp, StringComparison.Ordinal) != true)
        {
            yield return $"description sans « {ModInfo.VersionStamp} »";
        }

        var expected = ModRecords.All(table);
        var actual = plugin.EnumerateMajorRecords().ToDictionary(r => r.FormKey, r => r.EditorID);
        foreach (var record in expected.Where(e => actual.GetValueOrDefault(e.Key) != e.Value))
        {
            yield return $"{record.Key} {record.Value} : absent ou renommé";
        }

        foreach (var record in actual.Where(a => !expected.ContainsKey(a.Key)))
        {
            yield return $"{record.Key} {record.Value} : enregistrement inattendu";
        }

        foreach (var key in actual.Keys.Where(k => k.ID is < 0x800 or > 0xFFF))
        {
            yield return $"{key} hors de la plage des plugins légers";
        }
    }

    /// <summary>The quests running from the start: without them, no doll is counted and no menu appears.</summary>
    private static IEnumerable<string> ServiceProblems(ISkyrimModGetter plugin, Dictionary<FormKey, IQuestGetter> quests)
    {
        (FormKey Key, string PlayerScript)[] services =
        [
            (ModRecords.TrackerQuest, ModScripts.PlayerAlias.Name),
            (ModRecords.MenuQuest, ModScripts.SkyUiPlayerLoadGameAlias),
        ];
        foreach (var (key, playerScript) in services)
        {
            if (!quests.TryGetValue(key, out var quest))
            {
                yield return $"{key} : quête absente";
                continue;
            }

            if (quest.Flags != PluginBuilder.AlwaysOn || quest.Type != Quest.TypeEnum.None || quest.Event is not null)
            {
                yield return $"{quest.EditorID} : drapeaux {quest.Flags}, type {quest.Type}, événement {quest.Event}";
            }

            if (quest.Aliases.Count != 1 || quest.Aliases[0].ID != Aliases.PlayerId || quest.Aliases[0].ForcedReference.FormKey != Aliases.PlayerRef)
            {
                yield return $"{quest.EditorID} : alias du joueur absent ou posé sur une autre référence";
            }

            var scripts = quest.VirtualMachineAdapter?.Aliases ?? [];
            if (scripts.Count != 1
                || scripts[0].Property.Alias != Aliases.PlayerId
                || scripts[0].Property.Object.FormKey != key
                || !scripts[0].Scripts.Select(s => s.Name).SequenceEqual([playerScript]))
            {
                yield return $"{quest.EditorID} : {playerScript} absent de l'alias du joueur";
            }
        }

        if (plugin.Messages.Any(m => m.Flags.HasFlag(Message.Flag.MessageBox)))
        {
            yield return "message d'accueil dans une fenêtre qui bloque le jeu";
        }
    }

    private IEnumerable<string> ThemeProblems(Dictionary<FormKey, IQuestGetter> quests, string theme, int index)
    {
        if (!quests.TryGetValue(ModRecords.ThemeQuest(index), out var quest))
        {
            yield return $"{theme} : quête absente";
            yield break;
        }

        if (quest.Flags != 0 || quest.Type != Quest.TypeEnum.SideQuest || quest.Event is not null)
        {
            yield return $"{theme} : drapeaux {quest.Flags}, type {quest.Type}, événement {quest.Event}";
        }

        var stages = quest.Stages.Select(s => (s.Index, Completes: s.LogEntries.Any(l => l.Flags == QuestLogEntry.Flag.CompleteQuest))).ToList();
        if (!stages.SequenceEqual([(PluginBuilder.StartedStage, false), (PluginBuilder.CompletedStage, true)]))
        {
            yield return $"{theme} : étapes {string.Join(", ", stages)}";
        }

        var aliases = quest.Aliases.ToDictionary(a => a.ID);
        var dolls = table.Of(theme).ToList();
        if (quest.Objectives.Count != dolls.Count || aliases.Count != dolls.Count * 2 || quest.Aliases.Select(a => a.Name).Distinct().Count() != aliases.Count)
        {
            yield return $"{theme} : {quest.Objectives.Count} objectifs et {aliases.Count} alias";
            yield break;
        }

        foreach (var (doll, objective) in dolls.Zip(quest.Objectives))
        {
            var target = objective.Targets.Count == 1 ? aliases.GetValueOrDefault((uint)objective.Targets[0].AliasID) : null;
            var place = aliases.Values.FirstOrDefault(a => a.Name == PluginBuilder.PlaceAlias(doll.Slot));
            if (objective.Index != doll.Objective || target?.ForcedReference.FormKey != doll.Anchor || target.Name != PluginBuilder.DollAlias(doll.Slot))
            {
                yield return $"{theme} : l'objectif {objective.Index} ne part pas de l'ancrage de {doll}";
            }

            if ((objective.Flags ?? 0) != 0 || objective.Targets.Any(t => t.Flags != 0 || t.Conditions.Count > 0))
            {
                yield return $"{theme} : l'objectif {objective.Index} est lié à un autre ou à une condition";
            }

            if (place?.Type != QuestAlias.TypeEnum.Location || place.SpecificLocation.FormKey != doll.Place)
            {
                yield return $"{theme} : lieu de {doll} différent de la table";
            }

            if (target?.ID != doll.Slot - 1 || target.Flags != Aliases.Lenient || place?.Flags != Aliases.NamedInText)
            {
                yield return $"{theme} : numéro ou drapeaux des alias de {doll}";
            }
        }
    }

    private static IEnumerable<string> LockProblems(ISkyrimModGetter plugin) =>
        from quest in plugin.Quests
        from alias in quest.Aliases
        where alias.Flags is { } flags && flags.HasFlag(QuestAlias.Flag.QuestObject)
        select $"{quest.EditorID} : {alias.Name}";

    /// <summary>Looks up every text of the plugin in the tables of every language, with a reader of its own.</summary>
    private List<string> TextProblems(ISkyrimModGetter plugin)
    {
        var problems = new List<string>();
        foreach (var language in GameLanguage.All)
        {
            var expected = texts[language.TextsName];
            var strings = Table(language, "STRINGS");
            var logs = Table(language, "DLSTRINGS");
            void Expect(IReadOnlyDictionary<uint, string> source, ITranslatedStringGetter? text, string value, string what)
            {
                if ((text as TranslatedString)?.StringsKey is not { } key || source.GetValueOrDefault(key) != value)
                {
                    problems.Add($"{language.Name}, {what} : texte absent ou différent");
                }
            }

            foreach (var (theme, index) in table.Themes.Select((t, i) => (t, i)))
            {
                var quest = plugin.Quests[ModRecords.ThemeQuest(index)];
                Expect(strings, quest.Name, expected.Themes[theme].Title, $"{theme}, titre");
                Expect(logs, quest.Stages[0].LogEntries[0].Entry, expected.Themes[theme].Started, $"{theme}, début");
                Expect(logs, quest.Stages[1].LogEntries[0].Entry, expected.Themes[theme].Completed, $"{theme}, fin");
                foreach (var (doll, objective) in table.Of(theme).Zip(quest.Objectives))
                {
                    var pattern = doll.PlaceKind == PlaceKind.In ? expected.Objectives.In : expected.Objectives.Near;
                    var value = pattern
                        .Replace(ObjectiveTexts.DollSlot, expected.Dolls[doll.Key], StringComparison.Ordinal)
                        .Replace(ObjectiveTexts.PlaceSlot, $"<Alias=Place{doll.Slot}>", StringComparison.Ordinal);
                    Expect(strings, objective.DisplayText, value, $"{doll}");
                }
            }

            Expect(logs, plugin.Messages.First().Description, expected.Welcome, "message d'accueil");
        }

        return problems;
    }

    private IReadOnlyDictionary<uint, string> Table(GameLanguage language, string extension) =>
        StringTableFile.Read(File.ReadAllBytes(ModLayout.PathIn(modDirectory, ModLayout.StringTable(language, extension))), extension != "STRINGS");

    private IEnumerable<string> MenuProblems()
    {
        var used = PscFile.Keys(File.ReadAllText(sources.PathOf(ModScripts.Config)), MenuTranslations.KeyPrefix);
        foreach (var language in GameLanguage.All)
        {
            var shipped = MenuTranslations.Read(File.ReadAllBytes(ModLayout.PathIn(modDirectory, ModLayout.MenuTranslation(language))));
            foreach (var key in used.Except(shipped.Keys))
            {
                yield return $"{language.Name} : {key} sans texte";
            }

            foreach (var key in shipped.Keys.Except(used))
            {
                yield return $"{language.Name} : {key} jamais affiché";
            }

            foreach (var entry in texts[language.TextsName].Menu.Where(e => shipped.GetValueOrDefault(MenuTranslations.KeyPrefix + e.Key) != e.Value))
            {
                yield return $"{language.Name} : {entry.Key} différent de la source";
            }
        }
    }

    private IEnumerable<string> ScriptProblems()
    {
        foreach (var script in ModScripts.All)
        {
            var compiled = Pex(script);
            var source = File.ReadAllText(sources.PathOf(script));
            var declared = PscFile.Parse(source);
            if (!compiled.IsNormalizedFor(script))
            {
                yield return $"{script} : trace de la machine de compilation dans le fichier compilé";
            }

            if (compiled.Object.Name != script.Name || compiled.Object.Parent != script.Parent || declared.Parent != script.Parent)
            {
                yield return $"{script} : compilé comme {compiled.Object.Name} extends {compiled.Object.Parent}";
            }

            if (!SameProperties(declared.AutoProperties, compiled.Object.AutoProperties))
            {
                yield return $"{script} : propriétés compilées différentes de la source";
            }

            if (!File.ReadAllBytes(ModLayout.PathIn(modDirectory, ModLayout.ShippedSource(script))).AsSpan().SequenceEqual(ModLayout.CrlfText(sources.PathOf(script))))
            {
                yield return $"{script} : source livrée différente de src/Papyrus";
            }
        }

        var version = PscFile.ReturnedLiteral(File.ReadAllText(sources.PathOf(ModScripts.Tracker)), ModScripts.VersionFunction);
        if (version != ModInfo.Version)
        {
            yield return $"version {version ?? "illisible"} dans {ModScripts.Tracker} au lieu de {ModInfo.Version}";
        }
    }

    private static bool SameProperties(IReadOnlyList<PapyrusProperty> left, IReadOnlyList<PapyrusProperty> right) =>
        left.Count == right.Count && left.All(l => right.Any(l.Matches));

    private List<string> PropertyProblems(ISkyrimModGetter plugin, Dictionary<FormKey, IQuestGetter> quests)
    {
        var tracker = quests[ModRecords.TrackerQuest].VirtualMachineAdapter!;
        var menu = quests[ModRecords.MenuQuest].VirtualMachineAdapter!;
        var markers = table.Themes.Select((_, i) => quests[ModRecords.ThemeQuest(i)].VirtualMachineAdapter?.Aliases ?? []).ToList();
        List<string> problems =
        [
            .. BindingProblems(ModScripts.Tracker, tracker.Scripts),
            .. BindingProblems(ModScripts.PlayerAlias, tracker.Aliases.SelectMany(a => a.Scripts).ToList()),
            .. BindingProblems(ModScripts.Config, menu.Scripts),
            .. markers.SelectMany(aliases => aliases).SelectMany(alias => BindingProblems(ModScripts.MarkerAlias, alias.Scripts)),
        ];
        problems.AddRange(table.Themes.Zip(markers)
            .Where(m => !m.Second.Select(a => (int)a.Property.Alias).SequenceEqual(table.Of(m.First).Select(d => d.Slot - 1)))
            .Select(m => $"{m.First} : poupées sans script de marqueur"));
        return problems.Count > 0 ? problems : [.. ValueProblems(plugin, tracker.Scripts[0]), .. SingleValueProblems(plugin)];
    }

    /// <summary>The arrays of the tracker script and the list of the dolls: same rank, same doll.</summary>
    private IEnumerable<string> ValueProblems(ISkyrimModGetter plugin, IScriptEntryGetter script)
    {
        IEnumerable<FormKey> Objects(string name) => script.Properties.OfType<IScriptObjectListPropertyGetter>().Single(p => p.Name == name).Objects.Select(o => o.Object.FormKey);
        IEnumerable<int> Ints(string name) => script.Properties.OfType<IScriptIntListPropertyGetter>().Single(p => p.Name == name).Data;
        (string What, bool Same)[] comparisons =
        [
            ("liste des poupées", plugin.FormLists.Single().Items.Select(i => i.FormKey).SequenceEqual(table.Dolls.Select(d => d.Item))),
            ("quêtes", Objects(ModScripts.TrackerProperties.ThemeQuests).SequenceEqual(table.Themes.Select((_, i) => ModRecords.ThemeQuest(i)))),
            ("premières poupées", Ints(ModScripts.TrackerProperties.FirstDolls).SequenceEqual([.. table.Themes.Select(t => table.Dolls.ToList().FindIndex(d => d.Theme == t)), table.Dolls.Count])),
            ("références", Ints(ModScripts.TrackerProperties.DollRefs).SequenceEqual(table.Dolls.Select(d => (int)d.Reference.ID))),
            ("ancrages", Objects(ModScripts.TrackerProperties.Anchors).SequenceEqual(table.Dolls.Select(d => d.Anchor))),
            ("lieux", Objects(ModScripts.TrackerProperties.Places).SequenceEqual(table.Dolls.Select(d => d.Place))),
        ];
        return comparisons.Where(c => !c.Same).Select(c => $"{c.What} : ordre ou valeurs différents");
    }

    /// <summary>The properties holding one record: the same name means the same record in every script.</summary>
    private static IEnumerable<string> SingleValueProblems(ISkyrimModGetter plugin)
    {
        var expected = new Dictionary<string, FormKey>
        {
            [ModScripts.TrackerProperty] = ModRecords.TrackerQuest,
            [ModScripts.DollListProperty] = ModRecords.DollList,
            [ModScripts.TrackerProperties.WelcomeMessage] = ModRecords.WelcomeMessage,
        };
        return
            from quest in plugin.Quests
            let adapter = quest.VirtualMachineAdapter
            where adapter is not null
            from script in adapter.Scripts.Concat(adapter.Aliases.SelectMany(a => a.Scripts))
            from property in script.Properties.OfType<IScriptObjectPropertyGetter>()
            where property.Object.FormKey != expected.GetValueOrDefault(property.Name)
            select $"{quest.EditorID}, {script.Name}.{property.Name} : {property.Object.FormKey}";
    }

    private IEnumerable<string> BindingProblems(ShippedScript script, IReadOnlyList<IScriptEntryGetter> attached)
    {
        if (attached.Count != 1 || attached[0].Name != script.Name)
        {
            return [$"{script} non attaché"];
        }

        var bound = attached[0].Properties.ToDictionary(p => p.Name, TypeOf);
        var declared = Pex(script).Object.AutoProperties.Where(p => !p.Hidden).ToDictionary(p => p.Name, p => p.IsArray ? Kind(p.ElementType) + "[]" : Kind(p.Type));
        return
        [
            .. declared.Where(d => bound.GetValueOrDefault(d.Key) != d.Value).Select(d => $"{script}.{d.Key} : {d.Value} attendu, {bound.GetValueOrDefault(d.Key) ?? "non liée"}"),
            .. bound.Keys.Except(declared.Keys).Select(name => $"{script}.{name} inconnue du script"),
        ];
    }

    private static string Kind(string papyrusType) => papyrusType.Equals("Int", StringComparison.OrdinalIgnoreCase) ? "int" : "objet";

    private static string TypeOf(IScriptPropertyGetter property) => property switch
    {
        IScriptObjectPropertyGetter => "objet",
        IScriptObjectListPropertyGetter => "objet[]",
        IScriptIntListPropertyGetter => "int[]",
        _ => property.GetType().Name,
    };

    private PexFile Pex(ShippedScript script) => PexFile.Read(ModLayout.PathIn(modDirectory, ModLayout.CompiledScript(script)));
}
