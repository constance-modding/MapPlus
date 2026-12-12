# Map+

Adds collectible and point-of-interest markers to the journal map of Constance, and lets you teleport
to a room straight from the map. Built on [ConstanceKit](https://github.com/constance-modding/ConstanceKit);
all options live on the journal **Mods** page (French and English).

## Features

- Markers for 70+ categories (bosses, shrines, glimmers, lightstones, levers, breakable walls, hidden
  paths, inspirations, key items...), toggled per group.
- Vanilla map icons (shrine, elevator, merchant, NPC, milkshake, boss) can be moved onto the real
  position of the matching marker instead of the bottom of the room.
- Teleport to a room from the micro map: close the journal and travel to the transition checkpoint of
  the room closest to the cursor.

## Marker source

`Marker source` selects where markers come from:

- **Native** (default): read from the game's own level scenes by `tools/LevelScanner` (heart pieces, paint
  flasks, erasers, light stones, glimmer chests, secret walls, milkshakes, inspirations, brush techniques,
  levers, doors). Positions are computed with the game's own map calibration (`CConMapManager.CalcMapPos`).
  The vanilla shrine, elevator, merchant, NPC and milkshake icons are moved onto the real objects.
- **Community**: the hand-placed community map data (`markers.json`).
- **Native + community**: native markers, plus community markers only for categories the scan does not
  cover (bosses, objectives, puzzles, combat challenges, hidden paths, traversal hints, key items, quest items,
  favours, tears, snapshots, achievements, misc).

Collected items (their persistence flag is set in the save) are hidden, dimmed or shown according to
`Collected items`. A `collected/total` counter is shown on the micro map for the room under the cursor and
next to the completion percentage of each biome on the world map.

## Settings

| Setting | Values | Default |
|---|---|---|
| Show markers | on / off | on |
| Marker source | community / native / native + community | native |
| Collected items | hidden / dimmed / shown | hidden |
| Show item counters | on / off | on |
| Marker visibility | discovered rooms / everywhere | discovered rooms |
| Marker scale | 0.5 - 2 (step 0.25) | 1 |
| Reposition vanilla icons | on / off | on |
| Visible groups (toggle grid, 2 columns, icon + name per cell) | Points of interest, Collectibles, Key items, Brush techniques, Inspirations, Quest items, Favours, Traversal, Misc | all on |
| Teleport from the map | off / discovered rooms / anywhere | discovered rooms |
| Explorer (off-map levels, curiosity only) | on / off | off |
| Developer: dump map layout | on / off | off |

## Controls

Teleport works only while the journal is open on the **micro map** page (zoomed in):

- Keyboard: `T`
- Mouse: middle click (targets the room under the pointer, else the room under the map cursor)
- Gamepad: Select

The target is the room containing the map cursor (screen center), otherwise the closest room. The
destination is the transition checkpoint of that room nearest to the cursor. Teleport is refused
while the player is dead or transitioning, during dialogue, and during a boss fight.

The destination only considers map links currently shown, not one-way, and (in discovered-rooms mode) seen on the checkpoint side; if none qualifies it falls back to the room marker checkpoint, which the game resolves to a fallback checkpoint. Teleport is also refused outside normal gameplay and in flashback levels.

Markers of a category whose vanilla icon exists (and was matched) follow the vanilla visibility rules:
vanilla icons only show once the Map Icons item is collected.

## Explorer

Off by default (setting **Explorer**). When enabled, the micro map page shows an "Explorer" hint (bottom left) and opens a list of every level that is not drawn as its own room on the vanilla map:

- Keyboard: `L`; gamepad: right stick click (R3); mouse: click the hint.
- Up/down (or mouse wheel) to browse, confirm to select, cancel to go back. Each entry has a risk tag (Safe, Caution, Dangerous). Selecting one opens a confirmation with a warning.

The list is built at runtime from the game's level infos: levels that are not visible on the map, are combined into another room, or have no map room. It currently contains the seven flashback scenes (Violin, Painting, Photoshop, Photoalbum, IntroCutscene, Cinematic, Credits), the Nemesis chase, the Void Glimpse, the Carnival tents and encore rooms (C90, C91, C93 to C96) and F03. Metadata (names, risks, notes) comes from an embedded table; unknown levels default to Caution.

Visiting a level marks it as visited in the save and can change the completion percentage. Dangerous entries can softlock the game, restart the prologue or start the end credits. Save at a shrine first. Starting an Explorer warp is refused during flashbacks, the Void Glimpse, dialogue, boss fights, transitions and while dead.

## Calibration

Markers come from a community map of the Inner World, defined in an image space; they must be fitted
onto the game's room layout once.

1. Enable **Developer: dump map layout** in the Mods page (the dump also runs automatically when the
   shipped `markers.json` is empty).
2. Start a game and open the journal map once.
3. Copy `<game>/BepInEx/config/MapPlus/map-dump.json` to `data/map-dump.json`.
4. Run the builder: `dotnet run --project tools/MapDataBuilder`. It prints the fit statistics and
   the anchor misses (shrines, elevators, merchants, bosses, NPCs and milkshakes that do not land in a
   room with the matching map icon), and writes `src/MapPlus/Resources/markers.json`.
5. Rebuild the mod.

## Icons

Icons are resolved in order: the game's own map icon sprite, a game sprite found by name, then the
bundled icons. The bundled icons are drawn as SVG in `art/icons/*.svg` and rasterized to the
embedded PNGs with `tools/render-icons` (`npm install` then `npm run render`, uses
`@resvg/resvg-js`, development only).

## Build

```powershell
dotnet build src/MapPlus/MapPlus.csproj
dotnet test tests/MapDataBuilder.Tests
```

Set `ConstancePath` (or pass `-p:ConstancePath=...`) if the game is not at the default Steam path. A Debug
build with a local game install deploys into `BepInEx/plugins/net.itsthesky.ConstanceMapPlus`. Without a
local game the build uses the `Constance.GameLibs` package (CI).

## Credits

Marker positions and categories: the [Gamer Guides Inner World map](https://www.gamerguides.com/constance/maps/inner-world).
Icons and mod art are original.

## License

MIT. See [LICENSE](LICENSE).
