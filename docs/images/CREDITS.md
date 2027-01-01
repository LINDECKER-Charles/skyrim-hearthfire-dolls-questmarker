# Image credits

The images of this folder are rendered by [`tools/visuals/`](../../tools/visuals/README.md) from an installed copy of
**The Elder Scrolls V: Skyrim Special Edition**, from **Additional Hearthfire Dolls**, and from the data and texts of this
repository. No file of the game or of that mod is stored here, not even converted: what the generator reads stays in the
gitignored `work/`, only the rendered images are versioned.

**None of them is an in-game screenshot**, and each one says so, except the logo. The dolls are posed upright by the
generator; in the game they lie or sit where their author placed them. The `illustration-*.png` show pieces of the game's
interface laid out around one scenario.

## Additional Hearthfire Dolls

[Additional Hearthfire Dolls](https://www.nexusmods.com/skyrimspecialedition/mods/46930), created by **Kelretu**. The dolls
of `logo.png`, `banner.png`, `nexus-cover.jpg`, `nexus-header.jpg` and `dolls-by-quest.png` are rendered from its meshes
(`meshes/_byoh/clutter/doll/`) and textures (`textures/_byoh/clutter/doll/`); the positions of the dolls come from
`AdditionalHearthfireDolls.esp`. Its permissions allow the use of its assets.

## Skyrim Special Edition (ZeniMax Media / Bethesda Softworks)

| Game files | Used for |
|---|---|
| `Skyrim.esm`: landscape heights, water levels, map markers, load doors | relief and coastlines, hold capitals, position of the dolls inside buildings |
| `textures/terrain/tamriel/` (terrain LOD) | colour of the terrain |
| `textures/armor/`, `clothes/`, `actors/`, `clutter/`, `dungeons/`, `cubemaps/`, `_byoh/` | cloth of the dolls and what they wear (base game and Hearthfire) |
| `interface/map.swf` | the quest marker and the emblems of the hold capitals |
| `interface/hudmenu.swf`, `interface/quest_journal.swf`, `interface/translate_english.txt` | compass and journal |
| `interface/exported/hudmenu_i2e2.dds` | glow line under the titles |
| `interface/fonts_en.swf` | all the text, rasterized from the glyph outlines of its Futura Condensed faces |

Skyrim, The Elder Scrolls and Bethesda are trademarks of ZeniMax Media Inc. and its affiliates. This project is not
affiliated with them, and none of their logos appears in any image.

**No SkyUI file.** The pages of the configuration menu are a plain panel drawn here in the typefaces of the game.

## Colours

The colours of the quests are derived from the **Okabe-Ito** colour-blind-safe palette (Masataka Okabe and Kei Ito).

## License

The generator (`tools/visuals/`) is under the [GPL-3.0-or-later license](../../LICENSE) of this repository. The images are
**not** under GPL-3.0-or-later as a whole: they show content of Skyrim Special Edition (ZeniMax Media / Bethesda Softworks)
and of Additional Hearthfire Dolls (Kelretu), which remains theirs and appears here as mod-page material. What this
repository adds to them (layout, drawn elements) is under GPL-3.0-or-later.
