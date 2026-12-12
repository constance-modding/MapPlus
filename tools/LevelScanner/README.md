# LevelScanner

Dev tool. Reads the game's Addressables scene bundles offline and writes
`src/MapPlus/Resources/native-content.json`, the native content used by Map+ (completion
entries with exact persistence ids and world positions, plus levers, doors, shrines, elevators, NPCs and
merchants).

## Run

```powershell
dotnet run -c Release --project tools/LevelScanner -- "<gameDir>" [outputJson]
```

`<gameDir>` is the Constance install folder. The default output is the embedded resource of the plugin.
A full scan takes about 75 seconds. Rebuild the plugin afterwards.

Environment variables: `ENTITY_DUMP=<file>` writes one line per extracted entity (kind, level, name,
hierarchy); `CENSUS=<file>` writes a count of every script class found in the scenes.

## Level inventory mode

`dotnet run -c Release --project tools/LevelScanner -- --list-levels "<gameDir>" [outputJson]` writes every SConLevelInfo
(flags, tags, transitions), every scene file (class census, checkpoint ids), the string references to level and checkpoint ids found in
scenes and core assets, and the serialized files of `data.unity3d`. Used for the unreachable-level research.

## Output

- `entries`: completion entries (`levelId`, `persistenceId`, `category`, `kind`, `name`, `x`, `y`,
  `counts`, `bounds` for secret walls). `counts` is false for light stones, which the game leaves out of
  the completion percentage. Non-completion currency deposits are not written.
- `entities`: `Lever`, `LockedDoor` (every door), `Elevator`, `NPC`, `Merchant`, `Shrine` with an optional
  `persistenceId` (levers).
- `game`: size and modification time of `CONSTANCE_Data/data.unity3d`. The plugin compares the size at
  startup and logs a warning when it differs, meaning the scan may be stale.

At the end the scanner checks the extracted persistence ids against `SConLevelInfo`
(`completionEntriesGenerated/Manual`) and prints the missing/extra ids. The three `ps_VoidClosed_VD0x` manual
entries are expected to be missing (they are not scene objects).

Rerun after every game update.
