using HearthfireDollsQuestMarkers.Dolls;
using HearthfireDollsQuestMarkers.Generation;
using HearthfireDollsQuestMarkers.Papyrus;
using HearthfireDollsQuestMarkers.Texts;
using HearthfireDollsQuestMarkers.Verification;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace HearthfireDollsQuestMarkers.Tests.Verification;

/// <summary>The mod passes as built; each alteration of one file is caught by the check meant for it, and by it alone.</summary>
public sealed class ModVerifierTests : IDisposable
{
    private readonly SyntheticInstallation _installation = new();

    public void Dispose() => _installation.Dispose();

    [Fact]
    public void TheModAsBuiltPassesEveryCheck()
    {
        _installation.BuildMod();

        var result = _installation.Verify();

        Assert.Empty(result.Checks.SelectMany(c => c.Problems));
        Assert.Equal(11, result.Checks.Count);
        Assert.Equal(ModLayout.Files, result.Files.Select(f => f.RelativePath));
    }

    [Fact]
    public void ACopyOfTheModIsBuiltByteForByte()
    {
        using var other = new SyntheticInstallation();
        _installation.BuildMod();
        other.BuildMod();

        Assert.Equal(ShippedFile.In(_installation.ModDirectory), ShippedFile.In(other.ModDirectory));
    }

    [Fact]
    public void CatchesAMissingFile()
    {
        _installation.BuildMod();
        File.Delete(Built(ModLayout.MenuTranslation(GameLanguage.All[1])));

        AssertOnlyFailure("Fichiers du mod");
    }

    [Fact]
    public void CatchesAnObjectiveFollowingTheWrongDoll()
    {
        _installation.BuildMod(mod => Theme(mod).Objectives[0].Targets[0].AliasID = 1);

        AssertOnlyFailure("Quêtes de poupées");
    }

    [Fact]
    public void CatchesAQuestThatCouldNotBeStartedAgain()
    {
        _installation.BuildMod(mod => Theme(mod).Flags = Quest.Flag.RunOnce);

        AssertOnlyFailure("Quêtes de poupées");
    }

    [Fact]
    public void CatchesAnAliasLockingADoll()
    {
        _installation.BuildMod(mod => mod.Quests[ModRecords.TrackerQuest].Aliases[0].Flags |= QuestAlias.Flag.QuestObject);

        AssertOnlyFailure("Aucun verrou d'inventaire");
    }

    [Fact]
    public void CatchesARecordThatDoesNotBelongToTheMod()
    {
        _installation.BuildMod(mod => mod.MiscItems.GetOrAddAsOverride(_installation.Original.MiscItems.First()));

        AssertOnlyFailure("En-tête et enregistrements");
    }

    [Fact]
    public void CatchesATextTableOfAnotherLanguage()
    {
        _installation.BuildMod();
        File.Copy(Built(ModLayout.StringTable(GameLanguage.All[0], "STRINGS")), Built(ModLayout.StringTable(GameLanguage.All[1], "STRINGS")), overwrite: true);

        AssertOnlyFailure("Textes du journal");
    }

    [Fact]
    public void CatchesAMenuTextMissingFromALanguage()
    {
        _installation.BuildMod();
        var english = _installation.Texts[GameLanguage.English];
        ModLayout.Write(
            _installation.ModDirectory,
            ModLayout.MenuTranslation(GameLanguage.All[0]),
            MenuTranslations.Write(english with { Menu = english.Menu.Skip(1).ToDictionary() }));

        AssertOnlyFailure("Textes du menu");
    }

    [Fact]
    public void CatchesAnUnboundScriptProperty()
    {
        _installation.BuildMod(mod => TrackerProperties(mod).RemoveAll(p => p.Name == ModScripts.TrackerProperties.WelcomeMessage));

        AssertOnlyFailure("Propriétés des scripts");
    }

    [Fact]
    public void CatchesAMarkerThatWouldNeverReachItsDoll()
    {
        _installation.BuildMod(mod => ((QuestAdapter)Theme(mod).VirtualMachineAdapter!).Aliases.RemoveAt(0));

        AssertOnlyFailure("Propriétés des scripts");
    }

    [Fact]
    public void CatchesShiftedScriptArrays()
    {
        _installation.BuildMod(mod =>
            TrackerProperties(mod).OfType<ScriptObjectListProperty>().Single(p => p.Name == ModScripts.TrackerProperties.Anchors).Objects.Reverse());

        AssertOnlyFailure("Propriétés des scripts");
    }

    [Fact]
    public void CatchesAListInAnotherOrder()
    {
        _installation.BuildMod(mod => mod.FormLists.First().Items.Reverse());

        AssertOnlyFailure("Propriétés des scripts");
    }

    [Fact]
    public void CatchesASourceOfAnotherVersion()
    {
        _installation.BuildMod();
        File.AppendAllText(Built(ModLayout.ShippedSource(ModScripts.Tracker)), "; edited\r\n");

        AssertOnlyFailure("Scripts");
    }

    [Fact]
    public void CatchesADollModThatPlacesAnotherDoll()
    {
        _installation.BuildMod();
        _installation.Placed(0).Base.SetTo(_installation.Table.Dolls[1].Item);

        AssertOnlyFailure($"Correspondance avec {DollMod.PluginFileName}");
    }

    [Fact]
    public void CatchesADollModWithADollMissingFromTheTable()
    {
        _installation.BuildMod();
        var extra = new PlacedObject(new FormKey(DollMod.PluginKey, 0xF00), SkyrimRelease.SkyrimSE);
        extra.Base.SetTo(_installation.Table.Dolls[0].Item);
        _installation.DollCell(0).Temporary.Add(extra);

        AssertOnlyFailure($"Correspondance avec {DollMod.PluginFileName}");
    }

    [Fact]
    public void CatchesADollInTheCellOfAnotherPlace()
    {
        _installation.BuildMod();
        _installation.GameCell(0).Location.SetTo(_installation.Table.Dolls[^1].Place);

        AssertOnlyFailure("Lieux");
    }

    [Fact]
    public void AcceptsACellInsideThePlaceOfTheTable()
    {
        _installation.BuildMod();
        _installation.GameCell(0).Location.SetTo(_installation.AddLocationInside(_installation.Table.Dolls[0].Place));

        Assert.True(_installation.Verify().Passed);
    }

    [Fact]
    public void CatchesAnAnchorThatCouldBeDisabled()
    {
        _installation.BuildMod();
        _installation.Anchor(0).EnableParent = new EnableParent { Reference = new FormLink<IPlacedGetter>(_installation.Anchor(1).FormKey) };

        AssertOnlyFailure("Ancrages");
    }

    [Fact]
    public void CatchesAnAnchorInAnotherCell()
    {
        _installation.BuildMod();
        var anchor = _installation.Anchor(0);
        _installation.GameCell(0).Persistent.Remove(anchor);
        _installation.GameCell(1).Persistent.Add(anchor);

        AssertOnlyFailure("Ancrages");
    }

    private static Quest Theme(SkyrimMod mod) => mod.Quests[ModRecords.ThemeQuest(0)];

    private static Noggog.ExtendedList<ScriptProperty> TrackerProperties(SkyrimMod mod) =>
        mod.Quests[ModRecords.TrackerQuest].VirtualMachineAdapter!.Scripts[0].Properties;

    private string Built(string relativePath) => ModLayout.PathIn(_installation.ModDirectory, relativePath);

    private void AssertOnlyFailure(string check) =>
        Assert.Equal([check], _installation.Verify().Checks.Where(c => !c.Passed).Select(c => c.Name));
}
