# Visuals

One command renders the images of `docs/images/` from the installed Skyrim Special Edition and Additional Hearthfire Dolls:

    python -I tools/visuals/build.py --game "<Skyrim Special Edition>" --doll-mod "<Additional Hearthfire Dolls>"
    python -I tools/visuals/build.py --game … --doll-mod … --keep    # reuse what work/game-assets/ holds

`--game` is the folder that holds `Data/`, `--doll-mod` the mod folder that holds `AdditionalHearthfireDolls.esp`, `meshes/`
and `textures/`. Both are only read. `-I` because the scripts parse files of the game and of the mod.

Needs: the .NET SDK of `global.json` (on the `PATH`, or the folder in `DOTNET_ROOT`), Python 3.13, Pillow and numpy.
Nothing is downloaded. A full run takes a few minutes, most of it for the dolls; four processes, under 3 GB in all.

| Image | Size | Content |
|---|---|---|
| `logo` | 1024x1024, transparent | a doll and its quest marker on a round badge |
| `banner` | 1280x400 | README header, FOMOD installer |
| `nexus-cover` | 1920x1080, JPEG | main image of the mod page |
| `nexus-header` | 1300x372, JPEG | wide picture behind the title of the mod page, its bottom left corner kept free |
| `dolls-by-quest` | 1920x1732 | the 41 dolls under their 11 quests |
| `dolls-map` | 1600x1200 | the 41 dolls on the map of the province, coloured by quest |
| `illustration-journal` | 1920x1080 | a quest in progress in the journal |
| `illustration-mcm-quests`, `-markers`, `-dolls` | 1600x900 | the three pages of the configuration menu |
| `illustration-compass` | 1240x230 | the compass with quest markers |

## Steps

1. **`GameAssets/`** (C# + Mutagen) writes to the gitignored `work/game-assets/`:
   - `world`: landscape heights, water levels and map markers of Tamriel, from `Skyrim.esm`;
   - `dolls`: reference, item, model and position of each doll, from `AdditionalHearthfireDolls.esp`. A doll inside a
     building, or underground in Blackreach, gets the position of the exterior door that leads to it, found by following the
     load doors of `Skyrim.esm`;
   - `extract`: the interface files and terrain textures of `game.ARCHIVE_PATTERNS`, and the game textures that the dolls
     wear, listed from their meshes.
2. **`data.py`** joins them with `data/dolls.csv` and `data/texts/english.json`, and holds the scenario of the
   illustrations. Names, places, titles, objectives and menu labels are never retyped.
3. **`doll.py`** renders the dolls from their meshes (`nif.py`, which reads the two mesh formats the mod uses) and textures,
   with numpy only. Renders are cached in `work/game-assets/renders/` by the hash of everything they depend on.
4. **`render.py`** composes the logo and the posters, **`illustrations.py`** the `illustration-*.png`; `game.py` and
   `swf.py` turn the game files into terrain, glyphs and text.

## The dolls

The meshes lie on their back: they are turned upright, feet on the ground. Perspective camera, rasterization at 3x3 samples
per pixel, deferred shading in linear light: diffuse, normal map and specular mask, environment map and its mask, glow map,
vertex colours, hair tint, alpha test. A key area light, a fill, a rim light and a sky dome have one shadow map per light,
hence the soft shadows and the ambient occlusion. It approximates the game's shaders, it emulates none. The ice of the frost
atronach is drawn without its inner layer.

## Illustrations

**They are illustrations, not screenshots**: `illustrations.stamp`, their only way out, writes it in a corner. The pieces
are the vector shapes of the game's interface movies, placed where the movies place them; what a menu fills in at run time is
laid out here. One scenario (`data.Scenario`) is shared by all of them and follows the rules of `HFDQM_Tracker`: seven dolls
found, "Everyday Folk" and "Fine Armor" unlocked, "Voice and Dragons" ticked and "War and Justice" unticked by hand, "Guards
of the South" completed, and the markers of "Fine Armor" switched off.

- **Journal**: objectives in index order; completed quests are left out of the list; the log entry is drawn smaller than in
  the movie to fit three lines.
- **Compass**: read from the last doll found, at the heading that shows the most markers.
- **MCM**: drawn plainly with the game's typefaces, **without any SkyUI file**. The Dolls page is longer than a screen: it is
  shown scrolled to its end.

## Checks

The build stops if:

- the dolls of `dolls.csv` and of `AdditionalHearthfireDolls.esp` differ (reference or item), or one stands far from the map
  marker of its place (24 dolls have one);
- a mesh block does not end where its header says, or a texture is missing;
- a marker or a name has no free room on the map, or a help text runs out of its panel;
- the scenario contradicts itself, or a label shown is no longer used by `HFDQM_Config.psc`.

The SHA-256 of each image is printed: the same inputs, with the same Pillow and numpy, give identical files.

Credits and licensing: [`docs/images/CREDITS.md`](../../docs/images/CREDITS.md).
