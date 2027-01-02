<p align="center"><img src="docs/images/banner.png" alt="Hearthfire Dolls Quest Markers: journal quests and markers for the 41 dolls of Additional Hearthfire Dolls" width="100%"></p>

# <img src="docs/images/logo.png" alt="" width="48" align="top"> Hearthfire Dolls Quest Markers

**English** | [Français](README.fr.md)

[![License: GPL-3.0-or-later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)

Journal quests for [Additional Hearthfire Dolls](https://www.nexusmods.com/skyrimspecialedition/mods/46930) by Kelretu, for
Skyrim Special Edition. Its 41 dolls are split into 11 quests of 3 or 4 dolls, by theme. Find any doll: the quest of its
group enters your journal, with a map and compass marker on each doll left to find.

> **Version 0.2.0, not yet tested in game.** Its files are checked, its behaviour in a playthrough is not. Keep a save from
> before the installation. Version 1.0.0 will follow those tests.

## Features

- 11 quests, each unlocked by the first doll you find in its group.
- One objective and one marker per doll. Both are done as soon as you pick the doll up.
- One box per quest: tick it to have the quest now, untick it to hide it. The unlock by the first doll can be turned off.
- Markers can be switched off for one quest or for all. The journal still tells where each doll is.
- One switch takes every doll quest out of the journal. Your dolls are still counted.
- A page listing the 41 dolls, where you can tick those you found before installing this mod.

<p align="center"><img src="docs/images/dolls-by-quest.png" alt="The 11 quests and their dolls" width="100%"></p>

## Requirements

- Skyrim Special Edition or Anniversary Edition.
- [Additional Hearthfire Dolls](https://www.nexusmods.com/skyrimspecialedition/mods/46930).
- [SKSE64](https://www.nexusmods.com/skyrimspecialedition/mods/30379) and
  [SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604).

The plugin is light (ESL flag): it takes no regular plugin slot.

## Installation

1. Install Additional Hearthfire Dolls, then the archive of the
   [latest release](https://github.com/LINDECKER-Charles/skyrim-hearthfire-dolls-questmarker/releases/latest), with MO2 or
   Vortex.
2. Enable `HearthfireDollsQuestMarkers.esp` and load it **after** `AdditionalHearthfireDolls.esp`, its master. LOOT sorts it
   that way.
3. In game, find a doll. Its quest appears a moment later.

It can be added to a save in progress. The dolls you carry are counted at once, and so are those on display in
[Better Skystone Castle](https://github.com/LINDECKER-Charles/Skyrim-Better-Skystone-Castle). Those you have already
stored anywhere else are not: tick them in the **Dolls** page of the menu. A group you have already completed reads
*Completed* in the menu and adds nothing to the journal.

## The menu

In the mod configuration menu, **Hearthfire Dolls Quest Markers**. Changes apply when you close the menu and are saved with
your game.

| Quests page | Effect |
|---|---|
| Quests in the journal | On by default. Off: the doll quests leave the journal, with their markers. Your choices are kept. |
| Unlock with the first doll | On by default. The first doll you find in a group starts its quest. Off: only the quests you tick are shown. |
| Follow new quests | On by default. A doll quest that appears is set active, so its markers show at once. |
| Show all quests, Hide all quests | Ticks or unticks the 11 quests. |
| Forget my choices | The quests ticked or unticked by hand follow your finds again. |
| Quests shown | One box per quest. Tick it to unlock the quest now, untick it to hide it: it stays so, whatever you find next. A finished quest reads *Completed*. |

| Markers page | Effect |
|---|---|
| Map and compass markers | On by default. Off: no marker at all, the quests stay in the journal. |
| Markers of each quest | The same, quest by quest. |

The **Dolls** page lists the 41 dolls by quest. A doll reads *Found*, or the place where it waits, or *???* as long as its
quest is not unlocked. Select a doll to mark it as found or not found. One you mark as not found stays so until you pick it up
again.

<p align="center"><img src="docs/images/illustration-mcm-quests.png" alt="The Quests page of the menu" width="49%"> <img src="docs/images/illustration-journal.png" alt="A doll quest in the journal" width="49%"></p>

## Languages

The texts of this mod, names of the dolls included, are in English and French. The other languages of the game get the
English ones, except for the names of the places, which come from the game. To add one:
[CONTRIBUTING](.github/CONTRIBUTING.md).

## Compatibility

- **Additional Hearthfire Dolls is not edited**: no record of it, nor of the game, is overridden. Its passive effects patch
  and its translations work as long as they keep its FormIDs.
- **Mods that move a doll**: the marker follows the doll once its area is loaded. Until then it may point to the old place.
- **Mods that add other dolls**: these dolls have no quest here and change nothing.
- **[Better Skystone Castle](https://github.com/LINDECKER-Charles/Skyrim-Better-Skystone-Castle)** (optional): the dolls on
  display in its collection hall are counted on each save load.

## Limitations

- The game only knows the exact position of a doll once it has loaded the area. Until then, the marker stands on a fixed
  spot close to it. It moves to the doll when you get there.
- Some dolls belong to someone: picking them up is stealing, as in the original mod.
- The compass shows at most 16 quest markers at once, an engine limit. The map shows them all.
- A finished quest cannot be opened again from the menu.
- As with any mod that has scripts, uninstalling in the middle of a playthrough is not recommended.

## Uninstalling

Turn *Quests in the journal* off, close the menu, wait a few seconds and save: nothing unfinished is left in the journal.
Then remove the mod. Your dolls stay yours.

## Troubleshooting

1. The menu says it is counting the dolls: close it and come back a few seconds later.
2. A quest has no marker: check the *Markers* page, then open the journal and check that the quest is active.
3. The menu is missing: SkyUI or SKSE is not running.
4. Otherwise, [open an issue](https://github.com/LINDECKER-Charles/skyrim-hearthfire-dolls-questmarker/issues/new/choose) with
   the lines of your Papyrus log that contain `HFDQM`.

## How it works

The plugin adds 13 quests, a message and a list, generated by a C# program built on
[Mutagen](https://github.com/Mutagen-Modding/Mutagen) from [`data/dolls.csv`](data/dolls.csv) and
[`data/texts/`](data/texts), then checked against the installed Additional Hearthfire Dolls before it is published in
`dist/`. The four Papyrus scripts are in [`src/Papyrus`](src/Papyrus). Details: [docs/TECHNICAL.md](docs/TECHNICAL.md).

## License and credits

[GPL-3.0-or-later](LICENSE) for this repository. Additional Hearthfire Dolls is the work of Kelretu; none of its files are
here. The pictures show content of Skyrim and of that mod: it stays their authors', see
[docs/images/CREDITS.md](docs/images/CREDITS.md).
