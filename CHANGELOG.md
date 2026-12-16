# Changelog

Each version of Vinculum Core and of this SDK. The SDK version is the same as the Vinculum Core version.

## 1.0.1

Works with Harmony mods (Unity Mod Manager, BepInEx).

**Vinculum Core**

- The Harmony bridge: when Harmony is in the game (Unity Mod Manager or BepInEx is on), Vinculum installs its hooks
  as Harmony patches. Vinculum mods and Harmony mods can now change the same game method, in any load order. Before,
  a Harmony mod that patched a method after Vinculum (for example CataTweaks on `GameControl.CompleteInit`) stopped
  Vinculum's hooks there with no error: no `GameReady`, no `AfterLoad`, and the mods' campaign parts did not start.
- Harmony order: the Harmony mods' prefixes run before all Vinculum hooks of the method, their postfixes after. A
  Harmony prefix that skips the original also skips the Vinculum hooks. Vinculum's patch: Harmony id
  `vinculum.core`, one transpiler per method, priority `Priority.Last`.
- Without Harmony, Vinculum's own engine runs, as in 1.0.0.
- The switch `hooks.harmonyBridge = auto|on|off` in `vinculum.core.ini` (default `auto`), and one log line
  "Hook engine: ..." that says which engine runs and why.
- Early warning: Core checks for overwritten hooks at the main menu, when a campaign is built and at each
  `GameReady` (before, only at `GameReady`, which did not come when its own hook was overwritten). Each one gets a
  WARN line with the other mod's Harmony id when known, and the main-menu line shows a red problem.
- `GameReady` watchdog: when a campaign is built but `GameReady` does not come in 15 seconds, one ERROR line says so.
- `Hook.FindOverwritten()` entries now end with the cause (for example "Harmony patches of <id> replaced
  Vinculum's own detour").
- No API change. Code mods built for 1.0.0 work without a rebuild. The `version.dll` stub is the same (stub
  version 2): players do not copy it again.

## 1.0.0

The first public version, for Terra Invicta 1.0.65.

**Vinculum Core**

- Start-up: the `version.dll` stub (the player copies it once), the boot part and the loader inside the mod.
  Start the game with `-novinculum` to start without Vinculum.
- Code mods: the `ModInfo.json` fields `VinculumId`, `VinculumEntry`, `VinculumMinVersion` and `VinculumRequires`;
  `IVinculumMod.Start` and `IVinculumEarly.EarlyStart`; one DLL for each game version
  (`Version\<Name>.v<game version>.dll`).
- 13 game events on the game's main thread: `GameReady`, `NewDay`, `NewMonth`, `BeforeSave`, `AfterLoad`,
  `CampaignUnloaded`, `TemplatesLoaded`, `Tick`, `MissionResolved`, `TechCompleted`, `ProjectCompleted`,
  `CouncilorRecruited` and `CouncilorDied`.
- `Config` (an ini file for each mod, shown on the "Mod settings" screen), `SaveData` (data for each save, in the
  side file next to the save), `Game`, `MainThread`, `Status` (the line in the main menu) and `Api`.
- Its own x64 hook engine: `Hook.Find`, `Hook.Install`, `Original`, chains of hooks from many mods, and
  `Hook.ErrorLimit` (a hook that fails 20 times turns off).
- Your own `$type` classes in templates, `.vjson` files, named conditions for JSON, custom instant effects and text
  files.
- Safety: handlers that throw are caught and logged, safe mode after two failed starts, save-safe numbers, and
  nothing new in the game's save.

**The library**

- `Actions`: 34 actions in 7 groups (Resources, ControlPoints, Councilors, Factions, Nations, Research, Time), each
  with a `Can*` twin.
- `GameEvents`: 12 game events, the Before event `BeforeMissionOutcome`, events between mods, and timers in game
  time.
- `Content`: add, clone and change templates, fields by path, text, conditions, effects, and the Save Guard.
- `UI`: windows and widgets, dialogs, toasts, game alerts, the "Mod settings" screen with profiles, main-menu and
  pause-menu buttons, hotkeys, tooltips and the game's theme.
- `Query` and `Features`: null-safe reads of the game, and 103 features that the player can turn off one by one.

**YAML**

- Data files in a mod's `Vinculum\` folder with 10 sections: `add`, `clone`, `patch`, `disable`, `text`,
  `settings`, `hotkeys`, `buttons`, `alerts` and `timers`.

**The SDK**

- `reference/Vinculum.API.xml` and `reference/Vinculum.Hooks.xml`, `TemplateMod/`, `docs/modding.md`,
  `docs/YAML.md`, `docs/FEATURES.md`, and the Vinculum Guide as a page and as a PDF.
