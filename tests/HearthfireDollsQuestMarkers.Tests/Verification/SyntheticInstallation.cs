using HearthfireDollsQuestMarkers.Dolls;
using HearthfireDollsQuestMarkers.Generation;
using HearthfireDollsQuestMarkers.Papyrus;
using HearthfireDollsQuestMarkers.Tests.Papyrus;
using HearthfireDollsQuestMarkers.Texts;
using HearthfireDollsQuestMarkers.Verification;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Skyrim;

namespace HearthfireDollsQuestMarkers.Tests.Verification;

/// <summary>
/// A game and an Additional Hearthfire Dolls reduced to what the build reads, and a mod folder built from them: the
/// tests run without the game. Each doll stands in a cell of its own, or in the world when it is only near its place.
/// </summary>
internal sealed class SyntheticInstallation : IDisposable
{
    private static readonly ModKey GameKey = ModKey.FromFileName("Skyrim.esm");
    private static readonly FormKey World = new(GameKey, 0x3C);

    private readonly string _root = Directory.CreateTempSubdirectory("hfdqm-verify-").FullName;
    private readonly Workspace _repository = Workspace.Locate();
    private readonly SkyrimMod _game = new(GameKey, SkyrimRelease.SkyrimSE);
    private readonly List<PlacedObject> _placed = [];
    private readonly List<PlacedObject> _anchors = [];
    private readonly List<Cell> _dollCells = [];
    private readonly List<Cell> _gameCells = [];

    public SyntheticInstallation()
    {
        Table = DollTable.Load(_repository.DollTable);
        Texts = ModTexts.LoadAll(_repository.TextsDirectory, Table);
        foreach (var place in Table.Dolls.DistinctBy(d => d.Place))
        {
            _game.Locations.Add(new Location(place.Place, SkyrimRelease.SkyrimSE) { Name = place.PlaceName });
        }

        var (dollWorld, dollInteriors) = (AddWorld(Original), AddInteriors(Original));
        var (gameWorld, gameInteriors) = (AddWorld(_game), AddInteriors(_game));
        foreach (var (doll, index) in Table.Dolls.Select((d, i) => (d, i)))
        {
            Original.MiscItems.Add(new MiscItem(doll.Item, SkyrimRelease.SkyrimSE) { EditorID = doll.EditorId });
            var (dollCell, gameCell) = (dollWorld, gameWorld);
            if (doll.PlaceKind == PlaceKind.In)
            {
                var key = new FormKey(GameKey, 0xF00000 + (uint)index);
                dollCell = new Cell(key, SkyrimRelease.SkyrimSE) { Flags = Cell.Flag.IsInteriorCell };
                gameCell = new Cell(key, SkyrimRelease.SkyrimSE) { Flags = Cell.Flag.IsInteriorCell };
                gameCell.Location.SetTo(doll.Place);
                dollInteriors.Cells.Add(dollCell);
                gameInteriors.Cells.Add(gameCell);
            }

            var reference = new PlacedObject(doll.Reference, SkyrimRelease.SkyrimSE);
            reference.Base.SetTo(doll.Item);
            dollCell.Temporary.Add(reference);
            var anchor = new PlacedObject(doll.Anchor, SkyrimRelease.SkyrimSE) { MajorRecordFlagsRaw = 0x400 };
            gameCell.Persistent.Add(anchor);

            _placed.Add(reference);
            _anchors.Add(anchor);
            _dollCells.Add(dollCell);
            _gameCells.Add(gameCell);
        }
    }

    public DollTable Table { get; }

    public IReadOnlyDictionary<string, ModTexts> Texts { get; }

    /// <summary>Additional Hearthfire Dolls, before it is written.</summary>
    public SkyrimMod Original { get; } = new(DollMod.PluginKey, SkyrimRelease.SkyrimSE);

    public string ModDirectory => Path.Combine(_root, "mod");

    private string OriginalPath => Path.Combine(_root, "Additional Hearthfire Dolls", DollMod.PluginFileName);

    private string GameData => Path.Combine(_root, "Data");

    public PlacedObject Placed(int doll) => _placed[doll];

    public PlacedObject Anchor(int doll) => _anchors[doll];

    public Cell DollCell(int doll) => _dollCells[doll];

    public Cell GameCell(int doll) => _gameCells[doll];

    public FormKey AddLocationInside(FormKey parent)
    {
        var location = new Location(new FormKey(GameKey, 0xF10000), SkyrimRelease.SkyrimSE);
        location.ParentLocation.SetTo(parent);
        _game.Locations.Add(location);
        return location.FormKey;
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    public void BuildMod(Action<SkyrimMod>? mutate = null)
    {
        var mod = new PluginBuilder(Table, Texts).Build();
        mutate?.Invoke(mod);
        StringTables.WritePlugin(mod, ModDirectory, Path.Combine(_root, "strings"));
        ModLayout.AddMenuTranslations(ModDirectory, Texts);

        var sources = ScriptSources.Of(_repository);
        var compiled = Directory.CreateDirectory(Path.Combine(_root, "pex")).FullName;
        foreach (var script in ModScripts.All)
        {
            File.WriteAllBytes(Path.Combine(compiled, script.CompiledFileName), PexBuilder.Build(PscFile.Parse(File.ReadAllText(sources.PathOf(script)))));
        }

        ModLayout.AddScripts(ModDirectory, new CompiledScripts(compiled, string.Empty), sources);
    }

    public VerificationResult Verify()
    {
        Write(Original, OriginalPath);
        Write(_game, Path.Combine(GameData, GameKey.FileName));
        return new ModVerifier(Table, Texts, ScriptSources.Of(_repository), ModDirectory).Verify([OriginalPath], GameData);
    }

    /// <returns>Cell holding what stands in the world.</returns>
    private static Cell AddWorld(SkyrimMod mod)
    {
        var outside = new Cell(new FormKey(GameKey, 0xD74), SkyrimRelease.SkyrimSE);
        mod.Worldspaces.Add(new Worldspace(World, SkyrimRelease.SkyrimSE) { TopCell = outside });
        return outside;
    }

    private static CellSubBlock AddInteriors(SkyrimMod mod)
    {
        var interiors = new CellSubBlock();
        var block = new CellBlock();
        block.SubBlocks.Add(interiors);
        mod.Cells.Records.Add(block);
        return interiors;
    }

    private static void Write(SkyrimMod mod, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        mod.WriteToBinary(path, new BinaryWriteParameters { LowerRangeDisallowedHandler = new NoCheckIfLowerRangeDisallowed() });
    }
}
