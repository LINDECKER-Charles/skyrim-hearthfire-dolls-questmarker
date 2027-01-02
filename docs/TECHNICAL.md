# How Hearthfire Dolls Quest Markers works

For contributors. The player-facing description is in the [README](../README.md), the reasons behind the choices in
[DESIGN.md](DESIGN.md) (in French). Paths are relative to the repository root.

## What is shipped

`dist/` is the mod folder, identical in the archive and in MO2 (`src/HearthfireDollsQuestMarkers/ModLayout.cs`).

| File | Role |
|---|---|
| `HearthfireDollsQuestMarkers.esp` | generated plugin, light and localized: 13 quests, a message and a form list, no override |
| `Strings/*` | quest texts, one set of tables per language of the game |
| `Interface/translations/*` | menu texts, same languages |
| `Scripts/*.pex`, `Source/Scripts/*` | the 4 scripts, their sources and the license |

Masters: `Skyrim.esm` and `AdditionalHearthfireDolls.esp`.

## Records

| FormID | Record | Content |
|---|---|---|
| `0x800` | `HFDQM_TrackerQuest` | always running, script `HFDQM_Tracker`. Its only alias is the player, whose script reports the dolls picked up |
| `0x801` | `HFDQM_MenuQuest` | the SkyUI menu |
| `0x802` | `HFDQM_WelcomeMessage` | tells once how the quests appear |
| `0x803` | `HFDQM_DollList` | the 41 doll items, in the order of `data/dolls.csv` |
| `0x810` to `0x81A` | `HFDQM_Quest_<Theme>` | the 11 doll quests: 3 or 4 objectives (10, 20, 30, 40), stage 10 to start, stage 100 to complete |

These FormIDs, and the order of `data/dolls.csv`, are stored in saves: they never change between releases.

A doll quest has two aliases per doll: `Doll1` to `Doll4`, which hold what the markers point to, and `Place1` to `Place4`, on
locations. An objective reads `Find the Chef Doll (<Alias=Place1>)`, so the name of the place comes from the game. None of
these aliases is a *quest object*: the mod never adds a lock.

## Where a marker points

The dolls are placed as temporary references, in a plugin that is not a master file. The game may not have them in memory
until it loads their cell, so an alias or a property cannot rely on them. Each doll therefore has an **anchor** in
`data/dolls.csv`: a persistent reference of `Skyrim.esm`, in the same cell or worldspace, close to the doll.

`HFDQM_Tracker.TargetOf` returns the doll when `Game.GetFormFromFile` finds it enabled, its anchor otherwise. It is asked
again at every pass, and a pass runs when a save is loaded, when a doll is picked up, and when the cell of a marker loads
(`HFDQM_MarkerAlias`). Switching markers off empties the alias: the objective stays, without a marker.

## When a doll is found

The player alias filters its inventory events on `HFDQM_DollList`. What counts is the item, not the placed reference: a doll
taken from a chest, moved by another mod or given by an actor counts too. A doll found stays found, wherever it goes next.

On every save load, `ScanDolls` counts once more the dolls carried, and those in the chest of Better Skystone Castle. A doll
stored anywhere else before the mod was installed leaves nothing to read: the player ticks it in the menu. A doll unticked
there is skipped by the scan until it is picked up again.

### Better Skystone Castle

An optional mod: no master, no property. Its hall displays the dolls held by one persistent chest, `000800` of
`BetterSkystoneCastle-HearthfireDolls.esp`, which takes the original items of Additional Hearthfire Dolls. `CastleChest`
asks `Game.IsPluginInstalled` first: SKSE answers for light plugins too, and only when they are active. `Game.GetFormFromFile`
alone would write an error to the Papyrus log without that plugin. One scan per load is enough: a doll put on display later
went through the inventory, and was counted there.

## Which quests are shown

A quest is shown when quests are on and its box is ticked. Until the player touches it, a box follows the finds: ticked once
a doll of the group is found, unless *Unlock with the first doll* is off. A box changed by hand keeps its value until
*Forget my choices*.

## Saves made with 0.1.0

- `modes` holds, for each quest, 0 to follow the finds, 1 for shown, 2 for hidden. 0.1.0 wrote these values for *On
  discovery*, *Always* and *Never*: a save keeps them because the variable keeps its name. **Never rename it.**
- `unlockByHand` is new. It is stored as a negation: a save starts a new variable at `False`.
- `unticked` is new too, and an array: `OnInit` does not run again, so `Prepare` creates it on load.
- The menu lost one variable: the game may log one warning about it on the first load, then forgets it.

## One pass for everything

Menu choices and pick-ups only record a fact and ask for an update. `OnUpdate`, which the engine does not run while a menu
is open, then compares each quest with what it should be and changes what differs. It can run at any time, in any order, as
often as needed.

A quest that must no longer be shown is stopped after its objectives are hidden. Shown again, it starts afresh, and the
dolls found in the meantime are completed at once. A group complete before its quest was ever shown starts no quest.

An objective no longer completed goes dormant in the engine: a doll unticked in the menu has its objective displayed again.

The menu only reads values computed outside it, names included: native calls made while a menu is open wait for the next
frame, and a page of 41 lines would open slowly.

## Build and verification

```
dotnet run --project src/HearthfireDollsQuestMarkers -- build
```

1. `Dolls/` reads `data/dolls.csv` and resolves each line in the installed `AdditionalHearthfireDolls.esp`: item, placed
   reference, cell.
2. `Generation/` writes the plugin and its text tables to `work/build/`.
3. `Papyrus/` compiles the scripts, or takes those of `dist/` when they come from the current sources: the compiler never
   produces the same bytes twice.
4. `Verification/` reads the folder back from disk and compares it with the table, the texts, the sources, the game and every
   installed `AdditionalHearthfireDolls.esp`. Each anchor must be a persistent reference, at most
   2,000 units (about 30 metres) from its doll.
5. Only a folder that passes replaces `dist/`, with its report, [verification.md](verification.md).

`package` and `deploy` verify `dist/` again first. `package --from-dist`, for a machine without the game, only accepts the
files listed in the committed report.

The tests need neither the game nor Additional Hearthfire Dolls: they build a small equivalent of both, then break one file
at a time and expect the matching check, and only that one, to fail.

Nothing here runs the game: behaviour in game is checked by hand.
