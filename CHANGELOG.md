# Changelog

Each version of Vinculum Core and of this SDK. An SDK has the same version number as the Vinculum Core that it is for.
Not every Vinculum Core version has its own SDK.

## 1.1.3

New: mods can work together without a hard requirement. This SDK covers 1.1.2 and 1.1.3.

**Vinculum Core**

- New: `.ifExists` in template files (`.json` and `.vjson`): a tech or project of another mod if it exists, else the normal
  one. For example `"requiredTechName": "Biotechnology"` and `"requiredTechName.ifExists": "TM_BetterClinics"`. Without
  Vinculum Core, the normal line counts.
- New: `ifMod` in template files, for other fields: other values while another mod is on.
- New: `Api.IsEnabled(mod)` tells if a mod is on, also a mod with data files only. For example
  `Api.IsEnabled("someone.techmod") ? NewCost(org) : NormalCost(org)`.
- New: `VinculumAfter` in `ModInfo.json`: your mod starts after another code mod when that mod is there. It is never a
  reason to refuse your mod.
- New: a WARN line in the log when a template field that needs a global tech has the name of an Engineering project, or
  the other way round, or a name that does not exist. The game itself mostly says nothing about it.
- Changed: `vinculum.log` is short for players. It has the versions, the mods that started, the campaign, warnings and errors.
  `mod.Log.Info` lines are kept back. **To see your lines, set `log.details = true` in `Mods\VinculumData\config\vinculum.core.ini`** and
  restart the game.
- Changed: an error now says what failed, where, what happens now, and which steps came before it. The same error is not
  written again and again.
- New: a warning where something could get lost without a word, for example a settings file that cannot be read.
- Mods built for 1.0.0 or newer work without a rebuild. No member changed or went away.

**The SDK**

- `TemplateMod/` and `TemplateScript/` now ask for Core 1.1.3. A mod that uses nothing new can ask for an older version.
- New in the guide and in `docs/modding.md`: ".ifExists", "ifMod", "Global tech or Engineering project".

## 1.1.2

Fix: with BepInEx 5, some hooked game methods ran the wrong code. Fix: an old copy of a game DLL could stop script mods.
New: a clear reason when the player's game is another version or has a changed game file. There is no SDK 1.1.2: the SDK 1.1.3 covers
this version. Your mod can still ask for version 1.1.1.

**Vinculum Core**

- Fix: the Harmony of BepInEx 5 (HarmonyX 2.9) loses some jumps when it copies a method, for example the jump from a
  `foreach` at the end of an `if` over the `else`. `Original` runs such a copy, so it ran both parts. Players saw a
  `NullReferenceException` in a new campaign, or wrong effects of events. Vinculum now keeps these jumps. Your mod needs
  no change. The Harmony of Unity Mod Manager does not have this problem.
- Fix: with BepInEx 5, a hook on a constructor broke the game, because that Harmony makes no copy of a constructor and gives
  no error. Vinculum now makes the copy itself.
- Fix: with Unity Mod Manager or BepInEx, a hook on a method that asks for its own name (`MethodBase.GetCurrentMethod()`)
  lost its result. The game's notifications work this way (`TINotificationQueueState.Log...`), so a hooked one did not
  show. `Original` now gives the game's own name.
- Fix: on the first start after BepInEx was installed, no Vinculum mod started (`Could not load file or assembly
  'Vinculum.API'`). The second start worked.
- When a code mod does not start on a game version that Vinculum Core is not made for, the reason is now
  `wrong game version: your game is <version>, but this Vinculum Core is made for <version>.` and what the player can
  do. The main menu, the mod list and `CodeModInfo.Reason` show it. It replaces the reason for scripts that do not
  compile, for classes that cannot load, and for an `EarlyStart` or `Start` that fails on a missing game member.
- Fix: a renamed copy of a game DLL in the game's `Managed` folder (for example `Assembly-CSharp_old.dll`) took the
  place of the real one when scripts compile. The result was compile errors for members that the running game has.
  Such copies are now ignored, with one WARN line.
- When the game version is right but `Assembly-CSharp.dll` is not the public one, the reason is `wrong game files: ...`
  and tells the player to verify the game files in Steam. `vinculum.log` has a new line `Game code:` with the size
  and the date of that file.
- `vinculum.log` still has every compile error and exception below that line.
- `vinculum.log` is shorter at the start. The kit writes one line for all features of a mod ("Kit: 84 of 84 features on")
  and no longer "id on" for each. One line has the hook counts of all mods, and one line has the guards. The lines "Event
  ...: hook installed" are gone. A part that is off, or works only in part, still has its own line.
- On the right game version, nothing changes.

## 1.1.1

Fix: a Workshop update no longer closes the game. This SDK covers 1.1.0 and 1.1.1.

**Why the SDK goes from 1.0.1 to 1.1.1**

There is no SDK 1.1.0. Core 1.1.0 and Core 1.1.1 came out on the same day. In 1.1.0 and older, a Workshop update of
Vinculum Core or of a code mod could close the game at every start. 1.1.1 is the fix. An SDK for 1.1.0 would tell you to
build for a version that your players must not stay on. The API is the same in both versions, so you miss nothing:
everything new in 1.1.0 is in this SDK. In your mod, ask for Core 1.1.1 or newer.

**Vinculum Core**

- When the game updates a subscribed mod in the main menu, it overwrites the mod's files in `Mods\Enabled`. Vinculum
  keeps its own DLLs and every code mod's DLL open, so Windows refused the overwrite, and the game closed (at every
  start, until the update was done). Now Vinculum renames each DLL that the game is about to overwrite, so the game
  writes the new file without an error. The renamed old file is deleted at once, or at the next start when it is in
  use. This covers Vinculum Core, Vinculum Script and every code mod. The new files work from the next start.
- If an update still cannot finish (for example, another program holds a file), the game keeps running: Vinculum
  writes one WARN line and a red problem in the main-menu line, and shows a message that says what to do.
- Updating from 1.1.0 or older: that version has no such guard. If the game closes in the main menu after this
  update, start it once with `-novinculum` (Steam: Terra Invicta > Properties > Launch options), wait for the main
  menu, quit, remove `-novinculum` and start normally. You do not need to copy version.dll again.
- No API change. Code mods built for 1.0.0 or newer work without a rebuild.

**The SDK**

- New: `TemplateScript/`, a script mod that works, with nothing to build.
- New in the guide: "C# Script" (concept and reference), "The kit" (reference), and the recipes "11. A script mod (nothing
  to build)" and "12. A mod with parts that turn off alone".
- For a DLL mod that moves to scripts: the steps, names that clash (error `CS0104`), and `#if` in scripts.
- New in `docs/modding.md`: section 12 (C# Script) and section 13 (the kit).
- The reference has the namespace `Vinculum.Kit` and the new `ModLog` members.
- `TemplateMod/` and the examples now ask for Core 1.1.1.
- Correction: the guide said that a Vinculum hook and a Harmony patch on the same method do not combine. They do, since
  1.0.1.
- Known limit: a mod with scripts and no `VinculumEntry` that also has YAML files needs `"VinculumEntry": ""` in its
  `ModInfo.json`. Without it, `settings`, `hotkeys`, `buttons` and `timers` in YAML do not work.

## 1.1.0

C# Script: mods can ship C# source files instead of a DLL. Needs the new mod Vinculum Script 1.0.0.

There is no SDK 1.1.0: the SDK 1.1.1 covers this version. The part 1.1.1 says why.

**Vinculum Core**

- C# Script: a code mod can have `.cs` files in `Vinculum\Scripts\`. The Vinculum Script mod compiles them when the
  game starts, and Core starts them like a DLL mod (same owner, settings, safe mode, load order and rollback). Such a
  mod needs no `VinculumEntry` and no DLL. Top-level statements are the start code; `Mod` is the mod's `ModContext`.
  Static methods with `[EarlyStart]` run where `IVinculumEarly.EarlyStart` runs.
- A DLL mod can also have scripts: they start right after its entry class.
- `"VinculumRequires": ["vinculum.script>=1.0.0"]` checks the Vinculum Script mod and its version. The ids
  `vinculum.core` and `vinculum.script` are reserved.
- The kit (namespace `Vinculum.Kit`), for DLL mods and scripts:
  - `ModFeature` and `ModFeatures.Start`: parts of a mod with an ini switch, a probe of the game members they need,
    an install, safe hooks and a safe "off". Options: `Requires` (features that need other features), `ActiveWhen()`
    and `RefreshActive()`, a degraded state (`GameProbe.Optional`, `Degrade`, `Degrade(key, why)`), part hooks
    (`InstallPartHook`, `PartWorks`), an error limit (`ErrorLimit`, `Error`), a test switch, and the event methods
    `OnGameReady`, `OnCampaignUi`, `OnProjectCompleted`, `OnLeaving` and `OnActiveChanged`.
  - `FeatureSet`: `BeforeGameReady`, `BeforeProjectCompleted`, `RequestRefresh()`.
  - `GameProbe` (exact checks of game members), `Reflect` (compiled field and property accessors), `ModTexts`,
    `KitSettings` (settings with labels from text files, one check box per feature switch, `applies:`).
  - `ModLog.WarnOnce`, `InfoOnce`, and `Verbose` with `VerboseOn` (also in the Release build).
- The Mods menu no longer closes the game when a mod folder cannot be moved: when another program holds the folder
  open, Disable and Enable show the game's warning dialog ("The mod folder is in use") and write one WARN line.
- `UI.Settings`: when a description is a text key of the mod, the ini comment gets the mod's English text.
- vinculum.log is shorter: the hooks installed during the start give one line per mod ("Hooks: 17 for biasnil.mod
  (all as Harmony patches)") in place of one line per hook. A hook on top of another mod's hook, and a hook installed
  later, keep their own line. The Debug build still lists every hook.

**Vinculum Script 1.0.0 (new mod)**

- The compiler: Roslyn 5.13 (MIT, (c) .NET Foundation), in the mod's `Compiler` folder. It runs in its own AppDomain,
  so Roslyn never loads into the game; its memory goes back about 2 seconds after the last compile.
- Scripts compile against the player's own game, so one mod works for each game version.
- A cache in `Mods\VinculumData\cache\scripts`: a mod compiles once per change (about one to three seconds), later starts load
  the saved build. A new game, Core, compiler or referenced mod builds again.
- Compile errors with file, line and column in vinculum.log, and a red problem in the main-menu line.
- The newest C#: 24 newer features work on the game's runtime (records, `required` members, index and range on
  strings, lists and spans, list patterns, `Span`, raw strings, primary constructors, collection expressions, the
  C# 14 features and others). Vinculum Script adds the helper types that the game's runtime lacks. Not possible on
  this runtime, with a clear compile error: default interface methods, static abstract interface members, array
  slices (`a[1..]`), async streams, module initializers (use `[EarlyStart]`).
- Default `using` lines: `System`, `System.Collections.Generic`, `System.Linq`, `PavonisInteractive.TerraInvicta`,
  `Vinculum`, `Vinculum.Hooks`, `Vinculum.Kit`, `Vinculum.Library`.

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
