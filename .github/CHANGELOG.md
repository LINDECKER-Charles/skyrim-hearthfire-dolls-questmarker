# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog 1.1.0](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.2.0] - 2027-01-02

Checked against the installed files, **not yet tested in game**. A save made with 0.1.0 keeps its quests, dolls and settings.

### Added

- The dolls on display in Better Skystone Castle are counted on each save load. That mod stays optional.
- "Unlock with the first doll" can be turned off: only the quests you tick are then shown.
- "Hide all quests" and "Forget my choices".

### Changed

- Quests page of the menu: one box per quest, ticked to show it and unticked to hide it, replaces the choice between "On
  discovery", "Always" and "Never". "Always" becomes ticked, "Never" unticked, and "On discovery" still follows your finds.
- Dolls page: the places of a group show once its quest is unlocked, and hide again when you untick the quest.
- A doll you mark as not found stays so until you pick it up again, even if you carry it.

## [0.1.0] - 2027-01-01

First public version. Checked against the installed Additional Hearthfire Dolls and game files, **not yet tested in game**:
1.0.0 will follow those tests.

### Added

- 11 journal quests of 3 or 4 dolls each, by theme, for the 41 dolls of Additional Hearthfire Dolls.
- Finding any doll unlocks the whole quest of its group.
- Map and compass marker on each doll left to find.
- SkyUI menu, Quests page: show each quest on discovery, always or never, and take all of them out of the journal.
- Menu, Markers page: switch the markers of one quest or all markers off and on.
- Menu, Dolls page: the 41 dolls with their place or "Found", each of which can be ticked by hand.
- Works on a save in progress: the dolls carried are counted.
- Texts in English and French. Place names come from the game.

[0.2.0]: https://github.com/LINDECKER-Charles/skyrim-hearthfire-dolls-questmarker/releases/tag/v0.2.0
[0.1.0]: https://github.com/LINDECKER-Charles/skyrim-hearthfire-dolls-questmarker/releases/tag/v0.1.0
