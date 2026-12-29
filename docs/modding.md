# Making a code mod for Vinculum Core 1.1.3

This guide is for modders. It covers how a code mod is laid out, built, started and shipped, and the API.
The exact members and their docs are in `Vinculum.API.xml` and `Vinculum.Hooks.xml` (Vinculum SDK);
the SDK's `TemplateMod` (a DLL mod) and `TemplateScript` (a C# Script mod, nothing to build) are working starting
points.

Vinculum Core is proprietary (© 2026 BiasNil). You may build and publish mods that use it and reference its API;
you may not ship any of its files. See `LICENSE.txt`.

## 1. What a code mod is

A code mod is a normal Terra Invicta mod with C# code: a DLL that you build (sections 2 to 10), or C# source files that
the mod Vinculum Script compiles when the game starts (section 12). It shows in the game's Mods list and is turned on and off
there, like any mod.

All logic is C# in a code mod, as in RimWorld. Everything else is data: template
files, `.vjson` and text files.

Vinculum Core also contains a library of ready calls, in the same DLL (`Vinculum.API`) and the same
`using Vinculum;`: `Actions` (change game state, each call returns an `ActionResult`), `GameEvents`, `Content`, `UI`,
`Query` (null-safe reads) and `Features` (what works in this session: `Features.IsAvailable("Actions.Time.Pause")`).
`GameEvents` adds game events for all factions (mission phases, trait changes, control points, objectives), Before
events that can change a value before the game uses it (`GameEvents.BeforeMissionOutcome`), and named timers in game
time (`GameEvents.Timers`, kept in Vinculum's side file, never in the game's save).
`Actions` changes game state through the game's own methods: faction resources (`Actions.Resources.Add`, `Spend`,
`Set`, with a ledger label), control points, councilors (recruit, kill, retire, dismiss, attributes, XP, traits),
nation GDP and stats, research (finish a tech, grant a project, add research points) and game speed. Each action has a
`Can*` twin (`Actions.Resources.CanSpend(...)`) that runs the same checks and changes nothing. Call actions on the main
thread while a campaign is ready, for example in a `NewDay` or `Tick` handler; read the result's `Reason` when `Ok` is
false.
`UI` gives mods a native-looking UI without the game's canvas code: `UI.Window(id, title, panel => ...)` (a draggable
window with labels, buttons, toggles, sliders, dropdowns, text fields and scroll lists), `UI.Dialog.Confirm`,
`UI.Toast`, `UI.Notify.Alert` (a real game alert box, save-safe), `UI.Settings.For(mod)` (your settings on the
"Mod settings" screen, stored in your ini), `UI.MainMenu.AddButton`, `UI.PauseMenu.AddButton`, `UI.Hotkeys.Register`
(rebindable, with clash checks) and `UI.Tooltip.Add`. Register these in your Start; the library builds them in every
scene (`UI.MainMenuReady`, `UI.CampaignUIReady`). Texts may be loc keys of your mod's .en file.
`Content` adds and changes game templates through the game's own template load, on every load (the game builds all
templates again for each campaign): `Content.Register("TITraitTemplate", json)` (new templates from JSON text, also
from EarlyStart), `Content.Register("MyTrait", () => ...)` (built in code), `Content.Clone<T>(source, newName, change)`,
`Content.Patch<T>(dataName, change)`, the path helpers `Content.Set`, `Scale`, `Add`, `AddToList`, `RemoveFromList` and
`Clear` (for example `Content.Set("TITraitTemplate", "Affluent", "statMods[0].strValue", "2")`), `Content.Text.Set`,
`SetMany` and `LoadFile`, `Content.Conditions.Register` (named conditions for JSON, section 9),
`Content.Effects.RegisterInstant` (custom instant effects), `Content.Find<T>`, `Find(Type, name)`, `FindAnyType`,
`Content.All<T>`, `Count<T>`, `Where<T>` and `Content.Validate` (the registration checks, without registering). Each
entry is checked before the game sees it; a bad one is dropped with one log line (`Content.Registrations` lists the
reason). Changes never stack, and Content writes no template while a campaign runs. In 1.0 `Content.Register` and
`Content.Clone` take only traits, effects, narrative events, orgs, projects, objectives and your mod's own template
classes. `Content.Patch`, `Set` and the path helpers change every template type except ship designs and priority
presets (the save stores them). Content cannot turn a game effect off. The Save Guard keeps a save loadable without
your mod, without the Content part and without Vinculum for the templates you add through Content and in your
`.vjson` files (`Content.SaveGuard.Report`).
Templates in a plain `.json` file are the game's own: the guard does not cover them.
Section 11 tells how to use the library. `Vinculum.API.xml` documents every call with an example, and `FEATURES.md`
lists every feature id with its availability rule.

```
Mods\Enabled\MyMod\
  ModInfo.json                    the game's mod file plus the Vinculum fields (section 2)
  Version\MyMod.v1.0.65.dll       your DLL, one file per game version (section 6)
  Vinculum\Scripts\*.cs           C# source files, in place of a DLL or next to it (section 12)
  Localization\MyMod.en, …        text, one file per language (optional, section 9; the mod root works too)
  TITraitTemplate.json            plain template data (optional)
  TITraitTemplate.vjson           template entries that name your classes (optional, section 9)
```

Your mod's settings and data do not live in this folder (Workshop updates replace it): settings go to
`Mods\VinculumData\config\<VinculumId>.ini`, per-save data next to the save (section 5).

## 2. ModInfo.json

The game reads `ModInfo.json` with Newtonsoft and ignores fields it does not know, so the Vinculum fields live there.
**Never add another `.json` file for Vinculum:** the game reads every `.json` in a mod folder (subfolders too) as
a template file and refuses anything else.

```json
{
	"title": "My Mod",
	"author": "You",
	"description": "What it does. Needs Vinculum Core 1.1.3 or later.",
	"mod url": "",
	"LoadOrder": 10,
	"VinculumId": "you.mymod",
	"VinculumEntry": "MyMod.Main",
	"VinculumMinVersion": "1.1.3",
	"VinculumRequires": ["vinculum.core>=1.1.3", "someone.basemod>=1.2.0"],
	"TemplatesToConcatArrays": [],
	"TemplatesToReplaceArrays": [],
	"TemplatesToReplace": []
}
```

| Field | Meaning |
|---|---|
| `VinculumId` | Your mod's id, unique and stable (`author.modname`). Names your log lines, config file and save data. If two enabled mods have the same id (a Workshop copy and a manual copy), only the first starts. |
| `VinculumEntry` | Full name of the class that implements `Vinculum.IVinculumMod` (public, constructor without arguments). A mod with scripts only does not need it (section 12). |
| `VinculumMinVersion` | Oldest Vinculum Core your mod works with ("1.0.0" or ">=1.0.0"). On an older Core the mod is not started and the player sees why. Set it to the Core version you built against. |
| `VinculumRequires` | Optional: code mods that must be enabled, as a JSON array or a comma-separated string. Each entry is `id` or `id>=version`. `id>=version` also needs that version or newer: the other mod's ModInfo `version`, or its DLL version if it has none. `vinculum.core>=x` checks Vinculum Core itself (the same as `VinculumMinVersion`), and `vinculum.script>=x` checks the Vinculum Script mod. If an entry is not met, or has another form, your mod is not started and the player sees why. Required mods start before yours. If a required mod fails its start (`EarlyStart` or `Start`), your mod is not started, or is removed. Vinculum does not stop your mod when a required mod is removed after the start; use `Api.OwnerRemoved` for that. |
| `VinculumAfter` | Optional, since version 1.1.3: code mods that start before yours when they are enabled, as a JSON array or a comma-separated string. Ids only, no versions. It never stops your mod: a mod that is missing, or that does not start, is ignored. When two mods wait for each other, one of them starts first and the log has a WARN line. Use it when your `Start` looks for the other mod but can work without it. It does not change the order of the template files (that is `LoadOrder`). |
| `LoadOrder` | The game's own field. Vinculum starts code mods by `VinculumRequires` and `VinculumAfter`, then `LoadOrder`, then title, so the player sets one order for templates and code. |

## 3. Building

Use the SDK's `TemplateMod` (or copy its csproj settings):

- Target `net472` (Unity 2020.3 Mono), x64, C# 9 or older features that Mono supports.
- Reference, all with `Private=false` (the game and Vinculum Core provide them):
  `Version\Vinculum.API.v<game>.dll` and `Core\Vinculum.Hooks.dll` from the installed Vinculum Core,
  and `Assembly-CSharp.dll`, `UnityEngine.CoreModule.dll`, `netstandard.dll` from `TerraInvicta_Data\Managed`
  (add other Unity modules when you use them).
- Output: the DLL renamed to `Version\<Name>.v<game>.dll`. The template's build step does it
  (properties `GameDir`, `GameManaged`, `VinculumDir`, `GameVersion`, `ModOut`; `-p:InstallMod=true` installs).
- **Never ship `Vinculum.*.dll`** with your mod. Vinculum ignores such copies; they only confuse players.
- Your mod may ship other DLLs of its own in `Version\` (same naming). Two mods with a DLL of the same name are
  reported in the log; give your DLLs your mod's prefix.

## 4. Start-up and threads

```csharp
public sealed class Main : IVinculumMod
{
    public void Start(ModContext mod) { … }
}
```

| When | Thread | What to do there |
|---|---|---|
| `IVinculumEarly.EarlyStart(mod)` (optional, implement it on the same class) | Vinculum's start thread, before the game's start-up template load | Install hooks that must catch the start-up (template loading, main-menu building), subscribe to events and register Content that must catch the start-up. Read nothing from the game: it is not up yet. |
| `IVinculumMod.Start(mod)` | Vinculum's start thread, once the game is up (main menu) | Read config, subscribe to events, install hooks. |
| Event handlers | The game's main thread | Read and change game objects. |
| Hook replacements | The thread that calls the game method: usually the main thread, but some game methods run on a worker thread (the AI mission planner) | Check `MainThread.IsMain` before you change game state or touch Unity. |
| `MainThread.Run(action)` | Main thread, next frame (at once if already on it) | Anything that touches Unity, `TemplateManager`, `Loc` from `Start`. `MainThread.IsMain` tells where you are. |
| `MainThread.Post(action)` | Main thread, after the current call returns (never at once, also on the main thread) | Change game state from inside an event handler or a hook after the game's own call is done. |

`Start` runs off the main thread: do not touch Unity objects there, queue that work with `MainThread.Run`.

Change game state only while a campaign is fully loaded: from `GameReady` until the campaign closes (exit to the
menu, or loading another save). `MainThread.Post` keeps to this rule for you:

- Queued while the game still builds the campaign (for example in `AfterLoad`): it waits, and runs right after
  `GameReady`.
- Queued in a campaign that closes before it runs (for example in `BeforeSave` of the save made on exit to the
  menu), or while the campaign closes: it is dropped. vinculum.log gets one WARN line.
- Queued in the main menu: it runs in the next frame.

`MainThread.Run` does not wait and is not dropped. Do not use it to change game state from an event handler.

If `Start` (or `EarlyStart`) throws, Vinculum removes everything that your mod set up (in `EarlyStart` and `Start`):
its hooks, event handlers, queued `MainThread` actions and library registrations. It reports the error, and goes on
with the other mods.

Vinculum does not start code mods when:
- the game's **Use Mods** is off, or the game turned mods off after a mod failed to load
  (`Game.UseMods == false`; the game then loads no JSON mods either). Vinculum does not call `Start`. When a mod
  has an `EarlyStart`, it has already run: Vinculum removes what `EarlyStart` set up, and `Api.OwnerRemoved` comes
  for the mod;
- **safe mode**: the game closed twice in a row during start-up or in the first minute of the main menu. Vinculum
  runs no code of a code mod (not `EarlyStart` and not `Start`);
- the mod's `VinculumMinVersion` is newer than the installed Core, or a `VinculumRequires` entry is not met (the
  mod is missing, does not start, or is older than the `>=` version);
- a class in the mod's DLL cannot load (`GetTypes()` fails, usually a DLL built for another game version).

When a mod fails on a game version that Vinculum Core is not made for, the reason since version 1.1.2 is
`wrong game version: ...` with both versions and what the player can do. When the version is right but the player's
`Assembly-CSharp.dll` is not the public one (a Beta branch, or a mod that replaced it), it is `wrong game files: ...`.
The details stay in vinculum.log.

Mods enabled or disabled in the Mods menu while the game runs change at the next start; Vinculum tells the player.

## 5. ModContext: what each mod gets

| Member | What |
|---|---|
| `Id`, `Title`, `Folder` | From ModInfo.json; `Folder` is the mod's folder (read-only use: updates replace it). |
| `GameVersion` | The running game's version (for example 1.0.65), or null if unknown. |
| `Log` | `Info`, `Warn`, `Error`: lines in `Mods\VinculumData\logs\vinculum.log` with your id in front. `Error` also adds an entry to `Status`, so the player sees it as a problem in the main-menu line. `Info` and `Warn` go to the log only. **The players' log is short** (since version 1.1.3): `Info` lines are kept back and shown only with an error that comes soon after them; the same warning is written one time. While you make a mod, set `log.details = true` in `Mods\VinculumData\config\vinculum.core.ini` and restart: then the log has every line. The log stops at 5 MB. `Debug`: a test line that only a Debug build of Vinculum Core writes (see "Debug lines" below). |
| `Config` | `Mods\VinculumData\config\<VinculumId>.ini`, kept across mod updates. `Get(key, default, description)` for `bool`, `int`, `long`, `float`, `double`, `string` (and `GetEnum`): a missing key is written with its default and the description as a `# comment`. Player comments and unknown keys are kept when the file is saved. Booleans accept true/false, 1/0, yes/no, on/off. `Set(key, value)` and `Save()` write values. `Entries()` lists the keys; `Changed` tells you when `Set` (or the settings screen) changed a value. The player can change every key in the game: see "Settings in the game" below. |
| `SaveData` | Text key/value pairs stored with the current save game in `<save file>.vinculum` next to the save (for example `Save 3.json.vinculum`; not `.json`, because the game's Load menu lists every `.json` file there as a save). Written right after the game writes the save (after the `BeforeSave` handlers, so values that they set are saved), read before the `AfterLoad` handlers run, and emptied before the `CampaignUnloaded` handlers run (a campaign is unloaded, or a new one starts). Use it for counters, flags and cooldowns that belong to one campaign. The file records the save's length and write time: when the game rotates its autosaves (Autosave → Autosave2 → Autosave3) the data moves with them, and a `.vinculum` left next to a save that was replaced while Vinculum was off is ignored (that save loads with empty `SaveData`). A skirmish saves nothing, so it writes no `SaveData` either. |

Vinculum also records which code mods (id and version) a save used, and warns at load if one is missing.
`SaveData.Set(key, value)` takes text, numbers and bools and writes numbers with a dot. Read them with the typed
`Get(key, default)` overloads (`string`, `int`, `long`, `float`, `double`, `bool`). Its members are listed in
`Vinculum.API.xml`.

### Settings in the game

"Mod settings" in the main menu and in the pause menu opens one screen for every running code mod. The list on the
left has every running code mod (with "N changed" when values are not at their default); the player picks one, or
types in "Search all mods" to find settings in every mod. `UI.Settings.Open(mod.Id)` opens the screen with your mod
picked. The title, version, author and description on top come from your `ModInfo.json`. For the picked mod it shows:

1. The settings you declare with `UI.Settings.For(mod)` (C#) or a YAML `settings` section, in your sections: your
   label, a slider, check box, list, text field or "press a key" button. Your description shows in the help bar when
   the mouse is on the row.
2. In the folded "Advanced" group: every other key of your `mod.Config`, with its key as the label and the
   description you gave to `Get` as the help text. The row has the type of your last `Get` of the key: `bool` a check box; `int` and `long` a whole number;
   `float` and `double` a decimal number; an enum (`GetEnum`) a list of its names; `string` a text field (a
   `hotkey.<id>` key of `UI.Hotkeys.Register` gets a "press a key" button, and the hotkey follows at once). A key
   that your code did not read in this game session is shown, but the player cannot change it there.

A mod with neither shows "This mod has no settings." The screen reads a new value with the same rules as `Get` and
also refuses NaN and Infinity. It writes your ini at once (comments kept) and raises `UI.Settings.Changed` and
`Config.Changed`. `Config.Get` itself can return NaN or Infinity from a hand-edited file: check the value, or use a
declared setting (`UI.Settings.For`), which keeps it between min and max.

**How to make a setting live (no restart).** `Config.Get` and `ModSetting<T>.Value` only read memory, and the screen
changes memory at once. So read the value when you use it, not once in `Start`:

```csharp
// Live: the player changes "reportEveryDays" on the screen, and the next day uses the new value.
Events.NewDay += () =>
{
    int every = mod.Config.Get("reportEveryDays", 7, "Days between two reports.");
    ...
};

// Not live: the value is read once; a change applies only after the next game start.
int every = mod.Config.Get("reportEveryDays", 7, "Days between two reports.");
```

When your mod must rebuild something after a change, react to it: the callback of a declared setting
(`s.Toggle("markers", true, "Markers", onChanged: on => Redraw())`), `UI.Settings.Changed`, or
`mod.Config.Changed` (on the thread that made the change; use `MainThread.Run` for Unity work).

**When a change applies (the tags).** Each row has a tag that says when a change takes effect. The rule is:

| Your code reads the value ... | `ModSetting.Applies` | Tag on the row |
|---|---|---|
| when it uses it (an event handler, a hook, a button) | `SettingApplies.Now` (the default) | none |
| at `TemplatesLoaded`, `AfterLoad` or `GameReady` | `SettingApplies.OnLoad` | ON LOAD |
| only in `Start` (or `EarlyStart`) | `SettingApplies.OnRestart` | RESTART |

For a declared setting, set it yourself: `s.Int("mapSize", 3, 1, 5, "Map size").Applies = SettingApplies.OnRestart;`,
or `applies: now`, `applies: load` or `applies: restart` in the YAML setting. For a key that is not declared, Core sees
when your code reads it in this game session and picks the tag with the same rule: a read during play gives no tag;
else a read at a load gives ON LOAD; else a read only during the start gives RESTART. The value is saved at once in
every case. The footer of the screen counts the changes that wait for a load or a restart; in a campaign, "SAVE AND
RELOAD" applies the ON LOAD changes.

**Sections, defaults and profiles.** `s.Section("Combat")` puts the settings that you declare after it under the header
"COMBAT", until the next `Section` call (YAML: `section: Combat` on each setting). Settings with no section come first.
The keys that you did not declare are in the folded "Advanced" group (`ModSetting.IsAdvanced`). A row whose value is
not its default (`ModSetting.IsChanged`) has an orange dot and a reset button (`ResetToDefault()`; for a key that is not
declared, the default is the one your last `Get` gave). `UI.Settings.ResetAll(mod.Id)` is "Reset all to default". The
player can save the values of all mods as a named profile and load it again (`UI.Settings.Profiles`; files in
`Mods\VinculumData\config\profiles\`). A load changes each value as the screen does, so your callbacks and `Changed`
handlers run.

**Save and reload.** A setting with the "ON LOAD" tag applies when a save loads (for example a value that your
`TemplatesLoaded` or `GameReady` code uses). In a campaign, the screen's "SAVE AND RELOAD" button applies such changes
at once: it saves the campaign with the game's own save into one save of its own, "Vinculum - settings reload"
(written again each time; never the player's Quicksave or Autosaves), with its mod data file, then loads it with the
game's own load. The player continues at the same date, paused. The button refuses (with the reason in red in the footer)
outside a campaign, in a skirmish, during space combat, while the game does not allow a save (a decision that blocks
saving), and while the AI factions plan their missions. If the save fails, nothing is loaded. Code mods cannot start
it; `UI.Settings.CanSaveAndReload()` tells whether it can run now.

Vinculum Core's own file (`vinculum.core.ini`, with the `part.*` and `feature.*` keys) is not on
the screen: its switches apply only at the next start and can turn off what other mods need. The player edits that
file by hand.

A player can also edit a mod's ini by hand while the game runs. The edit is kept: before Core writes the file (a
change on the screen, `Save`, a new key), it reads the file again if it changed on disk and writes only the keys
that the game changed. The edit is sure to apply at the next start.

## 6. Game versions

Vinculum reads the game's version (Unity's `Application.version`, for example 1.0.65) and loads
`Version\<Name>.v<that version>.dll`; with no exact file, the nearest older one (one INFO line in the log; for
Vinculum Core's own API file it is a warning).

- After a game update, build your mod again against the new `Assembly-CSharp.dll` and **add** the new file;
  keep the old ones for players who have not updated (or play a beta branch).
- Vinculum Core does the same for its API, so your `Vinculum.API` reference for game X is
  `Version\Vinculum.API.vX.dll`.
- Check `Api.Version` (a `System.Version`, the **installed** Core version, read at run time) or `Api.VersionText`
  if you use something newer than your `VinculumMinVersion`.

## 7. The API (namespace `Vinculum`)

### Events

Subscribe in `Start` (or later). Handlers run on the main thread; an exception in a handler is caught and
logged, and does not stop other handlers or the game.

| Event | When |
|---|---|
| `GameReady(bool loaded)` | A campaign is ready to play (every init stage has run, `Game.Player` is set): `true` after loading a save, `false` for a new campaign **and for a skirmish** (check `Game.IsSkirmish` to skip skirmishes). |
| `NewDay`, `NewMonth` | Game time passed a day / a month. |
| `BeforeSave(string path)` | Just before the game writes a save. |
| `AfterLoad(string path)` | The save's raw game states were just deserialized; `SaveData` already holds the save's data. No init stage has run: templates are not resolved for the scenario, `Game.Player` is null, `Game.InCampaign` is false, `Game.Factions` is empty. Only read `SaveData` (and raw states) here; do campaign work at `GameReady(true)`. |
| `MissionResolved(TIMissionState, MissionResult)` | A councilor mission got its final result, raised once. A mission ended by its councilor's death or removal reports outcome `None` (`Attempted` false), not `Aborted`. If the councilor died on the mission, `mission.councilor.faction` is null: `Events.MissionFaction` gives the faction it served while the handler runs. |
| `CampaignUnloaded` | The campaign's game states are cleared (exit to menu, or before a new campaign, a load or a skirmish). Loading from inside a campaign raises it twice: make the handler safe to repeat. Drop every reference to game objects and per-campaign state here. |
| `TemplatesLoaded` | After each real template rebuild: start-up, the start of every new or loaded campaign (not a skirmish, which keeps the menu's templates), and every exit to the main menu. On exit it comes one frame **before** `CampaignUnloaded`, while the old campaign still exists (`Game.InCampaign` true): do not touch campaign state there. It runs before `TemplateManager.ResolveScenarioTemplates`, which can still remove templates or swap duplicates; change scenario-tagged or duplicated templates in a hook after that method or at `GameReady`. Re-apply code-side template changes here. |
| `Tick` | Every frame, main thread. Keep it cheap. |
| `TechCompleted(TITechTemplate)` | A global research tech was finished. |
| `ProjectCompleted(TIFactionState, TIProjectTemplate)` | A faction finished a project, raised once per project (not when a loaded save re-applies old projects, and not for the starting projects of a new campaign). |
| `CouncilorRecruited(TIFactionState, TICouncilorState)` | A councilor joined a faction. Not raised for the councilors every faction starts with (the first two of each human-race faction, AI ones too, and the aliens'); at campaign start only for the extra councilors the AI hires and debug starting councils. Read `faction.councilors` at `GameReady` for the full starting council. |
| `CouncilorDied(TICouncilorState, TIFactionState faction, TIFactionState killer)` | A councilor died; faction and killer may be null. |

Order of a load: `CampaignUnloaded` (once, or twice from inside a campaign), `TemplatesLoaded`, `AfterLoad`,
`GameReady(true)`. A new campaign: `CampaignUnloaded`, `TemplatesLoaded`, `GameReady(false)`. Exit to the main
menu: `BeforeSave` (if the exit saves), `TemplatesLoaded`, then `CampaignUnloaded` on the next frame.

Each event is installed on its own: if a game update renames the method behind one event, only that event is off.
`Events.IsAvailable("NewDay")` tells whether an event works in this session, and `Api.EventsAvailable` is false
when the game never finished starting (events are off, mods still start). More game events (mission phases,
traits, control points, objectives, new quarter and year) are in `GameEvents` (section 11).

When Vinculum removes your mod (see `Api.OwnerRemoved` below for when), it removes all the handlers that are recorded
under your mod id, also the handlers that your mod added after its start.

### Other code mods

| Member | What |
|---|---|
| `Api.CodeMods` | Every code mod Vinculum found this session, in start order (refused mods last). Each `CodeModInfo` has `Id`, `Title`, `Version`, `Folder`, `LoadOrder`, `Requires`, `State` (`Waiting`, `Running`, `NotRunning`) and `Reason` (why it does not run). A read-only snapshot: read it again for the newest. |
| `Api.IsRunning(id)` | True for `"vinculum.core"`, and for a code mod whose `Start` has returned and that was not removed. In your `Start`, the mods you require already run; your own mod does not yet. |
| `Api.IsEnabled(mod)` | Since version 1.1.3. True when a mod is on, also a mod with data files only: its folder is in `Mods\Enabled`, and a code mod did not fail to start. Takes the `VinculumId`, or the `title` of a mod without one; also `"id>=1.2.0"`. |
| `Api.OwnerRemoved` | Raised once with a mod's id after Vinculum removed it: its start failed, a mod it requires failed its start, "Use Mods" is off (after its `EarlyStart` ran), or a mod called `Api.RemoveOwner` with its id. Drop what you hold for that mod. When it comes, `Api.CodeMods` already shows the mod as `NotRunning` with a reason. It runs on the thread that removes the mod, usually Vinculum's start thread, not the main thread. The removed mod's own handlers are called too, then removed. What they register there (handlers, hooks, queued actions) is removed again at once and never runs. |

Use `VinculumRequires` when your mod cannot work without another mod. Use `Api.IsRunning` for optional use of
another mod, without a requirement:

```csharp
if (Api.IsRunning("someone.basemod")) UseBaseMod();
Api.OwnerRemoved += id => { if (id == "someone.basemod") StopUsingBaseMod(); };
```

Your `Start` can run before the other mod's `Start`. Add `"VinculumAfter": ["someone.basemod"]` to your `ModInfo.json`, and
the other mod starts first when it is there.

**Another function while another mod is on (since version 1.1.3):**

```csharp
int cost = Api.IsEnabled("someone.techmod") ? NewCost(org) : NormalCost(org);
```

This line means: is Tech Mod on? Then use `NewCost`, else use `NormalCost`. Both functions are in your mod.

For another tech or other values in template files, see `.ifExists` and `ifMod` in section 9.

### Game state

`Game.Player`, `Game.InCampaign`, `Game.IsSkirmish`, `Game.Factions`, `Game.PlayerCouncilors`,
`Game.IsPlayer(faction|councilor)`, `Game.UseMods`. `Game.InCampaign` is also true in a skirmish; `Game.IsSkirmish`
tells them apart. These are the game's own live objects. Numbers you write into game state must stay save-safe:
the game saves floats through `System.Decimal` (max about 7.9e28); clamp with `Game.SaveSafe(value)`.

### Status

Vinculum's problems (a mod not started, an event not available, a hook turned off) are counted in `Status`
(`Errors`, `Warnings`, `Problems`) and shown in the main-menu line
"Vinculum Core 1.1.3 · N code mods · M problems". `Status.Add(level, text)` adds your own short entry; use it
only for something the player must act on.

### Debug lines

Vinculum Core has two builds. Players always get the Release build. The Debug build is Vinculum's own test build:
it writes extra `DEBUG` lines and is never shared.

- `mod.Log.Debug(text)` writes a line with the level `DEBUG` and your id in front, but only when the installed
  Core is a Debug build. In the Release build it does nothing, so you can leave the calls in your mod.
- `Api.IsDebugBuild` is true in a Debug build. It is read at run time from the installed Core, so the same mod
  DLL works with both builds.
- Your code builds the text before `Log.Debug` is called. In code that runs often (for example `Tick`), check
  `Api.IsDebugBuild` first.
- Never make your mod behave differently in a Debug build: players never have one.

```csharp
mod.Log.Debug($"chance before: {chance}");                      // only written by a Debug build of Core
if (Api.IsDebugBuild) mod.Log.Debug("factions: " + Describe());  // skip costly text in Release
```

## 8. Hooks (namespace `Vinculum.Hooks`)

A hook replaces a game method; your replacement can call the game's code through `Original`.

```csharp
private static Hook<Func<TIMissionResolution_Contested, TIMissionTemplate, TICouncilorState, TIGameState, float, bool, float>> _chance;

var target = Hook.Find(typeof(TIMissionResolution_Contested), "GetSuccessChance",
    typeof(TIMissionTemplate), typeof(TICouncilorState), typeof(TIGameState), typeof(float), typeof(bool));
Hook.Install(target, (self, mission, councilor, state, spent, revalidate) =>
{
    float chance = _chance.Original(self, mission, councilor, state, spent, revalidate);
    return Game.IsPlayer(councilor) ? Math.Min(1f, chance + 0.1f) : chance;
}, out _chance);
```

- **Use the `out` form.** `Install(target, replacement, out field)` stores the hook in your field before the patch
  goes live, so the replacement can call `field.Original` from the very first call (the game may call the method
  on the main thread while `Start` is still running). The old `field = Hook.Install(target, replacement)` form is
  obsolete because of that race.
- **Delegate shape:** the target's parameters; for an instance method the object comes first. For a method of a
  struct, the object is `ref`, which needs your own delegate type (`Func` cannot say `ref`). The return type must
  match. A reference-type parameter may be declared as a base type (`object`).
- **Any delegate works:** a static method, an instance method or a lambda (closures included).
- **`Hook.Find(type, name, params Type[])`** finds public and private methods, static or instance, on the type and
  its bases. With parameter types it picks the overload. With no parameter types it takes the only method with that
  name, or the overload without parameters. When nothing matches, it throws `MissingMethodException`, and the
  message lists the overloads that exist.
- **Guard:** if your replacement throws, the error is logged with your mod id (`Hook.Error` event) and the caller
  gets the original's result. The original runs once only: if your `Original` call returned before the throw, the
  caller gets that result; if the throw came first, the guard runs the original then (a method that returns by `ref`
  runs it again). After `Hook.ErrorLimit` (20) errors the hook turns itself off (`Disabled`).
- **Other tools (Harmony, Unity Mod Manager, BepInEx), since version 1.0.1:** see "Hooks and Harmony mods"
  below. In short: when Harmony is in the game, your hooks and the Harmony mods' patches on the same method work
  together, in any load order. Your code does not change.
- **Owner:** hooks installed during your `Start`/`EarlyStart` are owned by your mod id (`Hook.CurrentOwner`).
  `Dispose()` removes one hook; two mods can hook the same method (a chain), and removal keeps the others working.
- **Refused targets** (`NotSupportedException`, the game is left unchanged): abstract methods; generic methods;
  methods of generic types (also closed ones such as `List<string>.Add`, and types nested in a generic type); an
  instance method of a struct that returns a struct whose size is not 1, 2, 4 or 8 bytes. Vinculum's own engine
  (no Harmony in the game) also refuses: a method that another tool (Harmony, UMM, MonoMod) has already detoured;
  machine code too short to patch (a `ret`, `int3`, `jmp` or `ud2` within the first 12 bytes); an unknown
  instruction, or a RIP-relative or branch instruction, in the first 12 bytes.
- Methods the JIT inlines into their callers cannot be hooked reliably (small getters); hook the caller instead.

### Hooks and Harmony mods (since version 1.0.1)

Unity Mod Manager (`winhttp.dll`) and BepInEx bring Harmony; Vinculum uses `version.dll`. All can be installed
together. Vinculum has two hook engines behind the same `Hook` API:

| Harmony in the game? | Engine | What happens on a method that a Harmony mod also patches |
|---|---|---|
| Yes (UMM or BepInEx is on, or Harmony is loaded) | **Harmony bridge**: each Vinculum hook is a Harmony patch | Both work, in any load order. |
| No | Vinculum's own x64 engine (as in 1.0.0) | There is no Harmony mod. |

The rules of the Harmony bridge:

- **Order:** a Harmony mod's prefixes run before all Vinculum hooks of the method, its postfixes after them, and
  its finalizers around everything. Inside Vinculum nothing changes: the newest hook runs first, and `Original`
  calls the hook below it.
- **The game's code:** the oldest hook's `Original` runs the game's method with the Harmony mods' transpilers
  applied (not their prefixes and postfixes: those run around Vinculum's hooks). When a Harmony mod adds or removes
  a patch later, Vinculum's copy of the method follows at the next call.
- **Skipping:** a Harmony prefix that skips the original (returns `false`) also skips every Vinculum hook of the
  method. For Harmony, Vinculum's hooks are part of the original.
- **Vinculum's patch:** Harmony id `vinculum.core`, one transpiler per hooked method, priority `Priority.Last` (0).
  It replaces the method's body with one call into Vinculum's chain. A Harmony transpiler of another mod that runs
  after it (also priority `Last`, installed later) sees only that call, so its change may not apply; Vinculum's
  hooks still run, and Vinculum writes a log line about it. Harmony 2.4's inner patches (they look for calls inside
  the method's body) may not find their calls either; Vinculum writes a log line about them too.
- **Same API, no rebuild:** `Hook.Install`, `Original`, owners, `Dispose`, `RemoveOwner`, `Hook.Find`, the error
  guard and `Hook.ErrorLimit` work the same. Mods built for 1.0.0 work without a rebuild. `Dispose` removes only
  Vinculum's patch; the Harmony mods' patches stay. Methods that the own engine refuses as too short can be hooked
  through Harmony. Do not depend on this: without Harmony in the game, the same hook is refused.
- **BepInEx 5** needs Vinculum Core version 1.1.2 or newer. Before that, `Original` could run the wrong code in a game
  method that jumps out of a `try` block (also a `foreach`).
- **Speed:** Vinculum's part of a hooked call through the bridge allocates no memory.
- **The switch:** `hooks.harmonyBridge = auto|on|off` in `Mods/VinculumData/config/vinculum.core.ini`, read at
  game start. `auto` (the default) uses the bridge when Doorstop starts UMM or BepInEx (`doorstop_config.ini`,
  `enabled = true`) or when Harmony is already loaded. `on` also uses an installed UMM or BepInEx Harmony when
  Doorstop is off. `off` always uses the own engine. The log has one line `Hook engine: ...` that says which engine
  runs and why. Vinculum ships no Harmony: it uses the one of UMM or BepInEx.
- **When it does not work:** Core checks its hooks at the main menu (after the other loaders started their mods),
  when a campaign is built, and at each `GameReady` (`Hook.FindOverwritten()`). Each hook that does not run gets
  one WARN line that names the method and, when Harmony knows it, the other mod's Harmony id. The main-menu line
  then shows a red problem: "Vinculum Core: N hooks overwritten by another mod, see vinculum.log". Typical causes:
  the bridge is off while a Harmony mod patches the same method, or a Harmony mod called `UnpatchAll()` without its
  own id (that removes every mod's patches). When a campaign is built but `GameReady` does not come within 15
  seconds, Core writes one ERROR line (a diagnostic only: Core does not raise `GameReady` itself).

## 9. JSON: new classes, `.vjson` and text

**New classes for templates.** Terra Invicta's templates name C# classes with `"$type"`. The game's reader
(FullSerializer) finds types in every loaded assembly, and Vinculum loads code-mod DLLs before the game reads any
template, so JSON can use your classes by full name:

```csharp
namespace MyMod
{
    public class TICouncilorCondition_bRich : TICouncilorCondition
    {
        public override bool PassesCondition(TIGameState state) => state is TICouncilorState c && c.XP >= int.Parse(strValue);
    }
}
```
```json
"condition": { "$type": "MyMod.TICouncilorCondition_bRich", "strValue": "100" }
```

**`.vjson` files.** A `.json` template that names a code-mod class breaks the game's template load when that class
is missing (Vinculum Core or your mod turned off). Put such entries in `<TemplateType>.vjson`
(for example `TITraitTemplate.vjson`) instead. The game never reads `.vjson`; Vinculum adds each one to the game's
template load where a `.json` at that path would be, so it merges the same way. Entries without a text `dataName`
and entries whose `"$type"` class is not loaded are dropped with an ERROR in the log; the rest still loads.
A `.vjson` only adds and merges (`TemplatesToReplace` is ignored for it). With Use Mods off it is not loaded.
Rule: plain data in `.json`, anything that names a code-mod class in `.vjson`.

**A tech of another mod, if it exists (`.ifExists`, since version 1.1.3).** Add one line to your entry, with `.ifExists` after the name of the field:

```json
{
  "dataName": "MyOrg",
  "requiredTechName": "Biotechnology",
  "requiredTechName.ifExists": "TM_BetterClinics"
}
```

If the tech `TM_BetterClinics` is in the game, the org needs it. If not, the org needs `Biotechnology`. So your mod uses
the tech of another mod when the player has that mod, and it works without that mod too.

- It works in each field that takes one tech or one project: see the table in "Global tech or Engineering project".
- It works in `.json` and `.vjson` files, in the entry itself (not deeper inside it).
- **Without Vinculum Core**, the game ignores the line in a `.json` file and uses the normal value. So always write the
  normal line too.
- **When the name does not exist**, the line is skipped and the log says so, for example
  `.ifExists: skipped, does not exist: TM_BeterClinics. Its mod is not on, the name is wrong, or a mod adds it later. The normal value stays.`
  So you also see a typing mistake.
- **The normal value stays, with a WARN line,** when the name is a project and the field needs a tech, when the tech is turned
  off, or when it is not in each scenario that your entry is in (for example a tech of the 2003 scenario in an org for all
  scenarios). A wrong form gives an ERROR line.
- A tech that a mod makes with `Content.Clone` or with `clone` in YAML comes later, so it counts as missing.

For other fields, such as a cost or a bonus, use `ifMod` (below).

**Other values while another mod is on (`ifMod`, since version 1.1.3).** Use `ifMod` for fields that `.ifExists` cannot do, such as a cost, or for more than one field.
The values in the block count while the other mod is on:

```json
{
  "dataName": "MyOrg",
  "costMoney": 600,
  "ifMod": {
    "someone.techmod": { "costMoney": 900, "science": 2 }
  }
}
```

With Tech Mod, the org costs 900 money and gives 2 science. Without Tech Mod, it costs 600 money.

- It works in `.json` and `.vjson` files, in the entry itself (not deeper inside it).
- **The key** is the other mod's `VinculumId`. For a mod without one, use its `title`. You can ask for a version:
  `"someone.techmod>=1.2.0"`. Upper and lower case are the same.
- **A mod is on** when its folder is in `Mods\Enabled` and, for a code mod, when it did not fail to start. This also works for
  mods that have only data files. A code mod that the player enables while the game runs is on from the next start. `vinculum.core` is always on.
- **Each field in the block replaces the whole field** of your entry, also a list. The game then merges your entry as
  usual. `null` takes the field out of your entry. `dataName` cannot change.
- **More than one block** can apply. They apply from top to bottom, so the last one wins.
- **An entry with only `dataName` and `ifMod`** is used only while the other mod is on. Put such an entry in a `.vjson` file:
  without Vinculum, the game would make an empty template from it.
- **Without Vinculum Core**, the game ignores `ifMod` in a `.json` file, and your entry keeps its normal values. So
  give it values that work with the plain game.
- It does not work in a new template type (a file name that the game does not have). The log then has a WARN line.
- When the mod is not on, the log says `ifMod: skipped: someone.techmod (not enabled). The normal value stays.` A wrong form gives an
  ERROR line with the file and the entry.

In code, `Api.IsEnabled("someone.techmod")` gives the same answer.

**Global tech or Engineering project?** The game has two kinds of research: **global techs** (`TITechTemplate`, for example `Biotechnology`) and **Engineering
projects** (`TIProjectTemplate`). The names of the game's projects start with `Project_`. A field takes only one kind:

| The field takes | Fields |
|---|---|
| a global tech | `requiredTechName` (orgs), `reqTechDataName` (narrative events), `unlockingTechName` (councilor types), `targetTechTemplateName` (objectives) |
| an Engineering project | `requiredProjectName` (hab modules, ship parts), `unlocksProjectName` (hab modules), `projectGrantedName` (orgs), `projectUnlockName` (bilateral templates), `targetProjectTemplateName` (objectives), `knowledgeProject` (missions) |
| both | `prereqs` (techs and projects) |

With the wrong kind, the game mostly says nothing: an org with a project in `requiredTechName` needs no research at
all. Since version 1.1.3, the log has a WARN line for it, for example `TIOrgTemplate 'MyOrg': requiredTechName needs a global
tech, but "Project_Clinics" is an Engineering project.` It also tells you about a name that does not exist, after
the first campaign starts or loads.

**Named conditions without a class.** `Content.Conditions.Register("mymod:veteran", ConditionTargetType.councilor,
s => s is TICouncilorState c && c.XP >= 100)` gives JSON a condition by id. Use the bridge class of the target type
and the id in `strValue`, in a `.vjson` file (the bridge class is in Vinculum):

```json
"condition": { "$type": "Vinculum.Library.TICouncilorCondition_Vinculum", "sign": "EqualTo", "strValue": "mymod:veteran" }
```

There is one bridge class per condition base: `TICouncilorCondition_Vinculum`, `TIFactionCondition_Vinculum`,
`TINationCondition_Vinculum`, `TIRegionCondition_Vinculum`, `TIGlobalCondition_Vinculum`, `TIHabCondition_Vinculum`,
`TIArmyCondition_Vinculum`, `TISpaceShipCondition_Vinculum`, `TIOfficerCondition_Vinculum`, `TIFleetCondition_Vinculum`,
`TIHabSiteCondition_Vinculum`, `TISpaceBodyCondition_Vinculum`, `TINaturalSpaceObjectCondition_Vinculum` (all in
`Vinculum.Library`). `"sign": "NotEqualTo"` or `"DoesNotHave"` gives the opposite answer. A trait stat modifier uses
a condition only when `sign` is set and `strValue` is not empty.

**Custom instant effects.** `Content.Effects.RegisterInstant("mymod.bonus", e => ...)` runs your code when the game
applies an effect with `"instantEffect": "DummyInstantEffect", "effectDuration": "instant", "strValue":
"vinculum:mymod.bonus"`. This is safe in a plain `.json`: without Vinculum, `DummyInstantEffect` does nothing.

**Rules for your own `$type` classes.** Open bases: `TICondition` and the 13 bases above (override
`PassesCondition`, optionally `TargetPassesCondition`, `GetDescriptionPath`, `descriptionParams`), and the mission parts
`TIMissionCondition`, `TIMissionModifier`, `TIMissionEffect`, `TIMissionCost`, `TIMissionResolution` (Content refuses
new missions in 1.0, but a mod may still subclass these for its own JSON). The rules:

- A public class with a public constructor without parameters. Data in public fields of simple types (the game's
  reader fills them).
- Conditions can run on the game's AI thread (the mission planner reads councilor stats, which test trait conditions):
  keep them pure and fast, with no Unity calls and no changes to game state.
- The game sometimes checks the exact class (`GetType() ==`), for example for contested missions: a subclass of a game
  class is not treated like its parent there.
- `GetNumericComparisonString(percent: true)` changes `strValue`; do not call it in a test.
- Never put a code-mod class into a template that the save stores (ship designs, priority presets): the save would not
  load without your mod.

**YAML data files (no code).** Put `.yaml` files in a `Vinculum\` folder of your mod
(`Mods\Enabled\MyMod\Vinculum\traits.yaml`). They add, clone, patch and turn off templates, set text per language,
and declare settings, hotkeys, main-menu and pause-menu buttons, alerts and timers. Each file starts with
`vinculum: 1`. A data mod (no code) can use `add`, `clone`, `patch`, `disable`, `text` and `alerts`; `settings`,
`hotkeys`, `buttons` and `timers` need a code mod. YAML is data only: a hotkey, a button or a timer calls a handler
that your code registered by name with `Content.Yaml.RegisterHandler("openWindow", ...)`. The game never reads `.yaml`
files, so they do nothing without Vinculum Core. Errors name the file, line and column. The full guide is
`YAML.md` in the Vinculum SDK.

```yaml
vinculum: 1
patch:
  TITraitTemplate:
    Affluent:
      set:
        XPModifier: 0.5
```

**Text.** One file per language, named after the mod: `MyMod.en`, `MyMod.fr`, `MyMod.deu` …, with
`key=value` lines. The files can be at the mod root or in any subfolder, for example `Localization\MyMod.en`: the
game reads every `*.<language>` file under `Mods\Enabled`, in all subfolders (LocalizationManager, SearchOption
AllDirectories), and Vinculum's UI text fallback reads `*.en` in the mod folder and below. The language codes are the
game's language folder names: `en`, `fr`, `deu`, `esp`, `ita`, `pol`, `por`, `rus`, `ukr`, `cze`, `chs`, `cht`, `jpn`, `kor`. Keys must be unique across all mods: the game puts the texts of all mods in
one table. Template keys are `<TemplateType>.<field>.<dataName>`; condition keys are the class's full name
plus the suffix the game adds. In code, `Loc.T(key)` returns the text.

## 10. Shipping

- Upload with the game's Mods menu. "Upload New Mod" creates a new item from a folder the game makes itself
  (`%USERPROFILE%\AppData\LocalLow\Pavonis Interactive\TerraInvicta\DummyItemContentFolder<number>`, a new one
  each session; "Open Mod Folder" opens it). Copy your mod's files into it, replacing its sample `ModInfo.json`.
  Mod Name must match your `<Mod Name>.png`. Add **Vinculum Core as a Required item** on your Workshop page and
  say "needs Vinculum Core 1.1.3 or later" in the description. A mod with C# scripts also needs **Vinculum Script** as
  a Required item.
- Updates: subscribe to your own item, copy the new files into
  `<library>\steamapps\workshop\content\1176470\<your item id>` and use "Update existing Mod". A second
  "Upload New Mod" creates a second item, and subscribers stay on the old one.
- Players get an update when the game copies it to `Mods\Enabled` in the main menu. Vinculum keeps the DLLs of code mods
  open, and before version 1.1.1 this copy closed the game. Now the old DLLs are moved out of the way, and the new files
  work from the next start. So set `VinculumMinVersion` to 1.1.3 or newer, or have
  `vinculum.core>=1.1.3` in `VinculumRequires`. A player who updates from an older version
  starts the game once with `-novinculum`, quits in the main menu, and removes the option.
- Every upload from the game makes the item public.
- Do not include `Vinculum.*.dll`, logs, or config files in your upload.
- Test with Use Mods on and off, and with Vinculum Core disabled: your `.json` files must still load without it.
- Bug reports from players: ask for `Mods\VinculumData\logs\vinculum.log`, `vinculum-prev.log`, `boot.log`,
  `boot-prev.log` and the game's `Player.log`.

## 11. The library: how to use it

The library is a part of Vinculum Core. It is in the same DLL as the rest of the API (`Version\Vinculum.API.v<game>.dll`),
so you reference nothing more and players install nothing more. `using Vinculum;` gives the six facades:

| Facade | What it does | Returns |
|---|---|---|
| `Actions` | Changes game state through the game's own methods: resources, control points, councilors, nations, research, time. | `ActionResult` (`Ok`, `Reason`, `Value`; true when it worked) |
| `GameEvents` | More game events (mission phases, traits, control points, objectives, new quarter and year), Before events, custom events between mods, named timers in game time. | `LibraryHandle` from `On*` and `Subscribe` |
| `Content` | New and changed templates (JSON text or code), text per language, named conditions and instant effects for JSON, the Save Guard, YAML. | `LibraryHandle` |
| `UI` | Windows and widgets, dialogs, toasts, game alerts, the "Mod settings" screen, menu buttons, hotkeys, tooltips. | `LibraryHandle`, `UiWindow`, `bool` |
| `Query` | Null-safe reads: the player, factions, councilors, nations, regions, the date, the campaign id. | a value, or null or empty |
| `Features` | What works in this session: `Features.IsAvailable(id, out reason)`, `Features.Parts`, `Features.All`. | `bool` |

Support types (`LibraryHandle`, `StateRef<T>`, `SafeNumber`, the event argument classes, `HotkeyScope`, `UiPanel` and
the others) are in `Vinculum.Library`. `ActionResult` is in `Vinculum`.

```csharp
using PavonisInteractive.TerraInvicta;
using Vinculum;
using Vinculum.Library;

public void Start(ModContext mod)
{
    // Registrations work in Start (any thread). The library keeps them for every scene and campaign.
    UiWindow window = UI.Window("main", "My Mod", panel => panel.Label("Hello from My Mod."));
    UI.Hotkeys.Register("open", "Ctrl+M", HotkeyScope.Strategy, () => window.Toggle(), "Open My Mod");

    // Events come on the game's main thread, so actions can run there.
    GameEvents.NewQuarter += e =>
    {
        ActionResult r = Actions.Resources.Add(Query.Player, FactionResource.Money, 50, "My Mod quarterly bonus");
        if (!r) mod.Log.Warn($"no bonus in Q{e.Quarter}: {r.Reason}");
    };

    // A template change from code: applied again at every template load, never stacked.
    Content.Scale("TITraitTemplate", "Affluent", "incomeMoney", 1.1);
}
```

The rules:

- **Nothing throws.** A call that cannot work returns `Ok = false` with a `Reason`, a dead handle (`IsAlive` false,
  `Reason`), null or an empty list. A refused action writes its reason to the log once. A `Can*` call writes
  nothing, except an ERROR line when it is called off the main thread. Read the reason; do not catch exceptions.
- **Threads.** Registrations (`Register`, `Add*Button`, `On*`, `+=`, `UI.Window`, `Content.Register`, `Content.Set`)
  work on any thread, also in `Start` (`UI.Toast` too: it is queued). Actions, reads and calls that show something
  now (`window.Show()`, `UI.Dialog.Confirm`) need the game's main thread: an event handler, a hook on a method that
  the game calls on the main thread, `MainThread.Run` or `MainThread.Post`. From another thread
  they are refused with one ERROR line in the log.
- **Campaign.** Actions run only while a campaign is ready: from `GameReady` until the campaign closes. `AfterLoad` is
  too early.
- **Owner.** Every registration belongs to your mod. When Core removes your mod (a failed Start, a failed
  requirement, "Use Mods" off), the library removes all your registrations. Disposing a handle removes one. In a hook
  replacement or a Unity callback there is no owner on the thread: use an overload with your `ModContext` where
  there is one, or `using (mod.AsOwner()) { ... }`.
- **Save safety.** Actions write only vanilla game data, and every number is checked (`SafeNumber`: NaN and Infinity
  refused, floats limited to `Game.SaveSafeMax`). The library puts nothing new into the game save; its own data
  (timers, the Save Guard records) goes into the side file `<save>.vinculum`. A save that used the library still loads
  without your mod, with the library turned off, and without Vinculum Core.
- **Game updates and player switches.** Each feature can turn off alone: when a game update removes a member it uses,
  or when the player sets `part.<Part> = false` or `feature.<id> = false` in
  `Mods\VinculumData\config\vinculum.core.ini`. Check `Features.IsAvailable("Actions.Resources.Add")` when your mod
  can do without a feature. `FEATURES.md` lists every id with its rule.
- **Names.** Template names, timer names and custom event names start with your mod's prefix or id
  (`"mymod.weekly"`). Timer and custom event names must start with your `VinculumId` and a dot.

**YAML** is the way to use the library with no code (section 9 and `YAML.md`). A file in your mod's `Vinculum\`
folder can add, clone, patch and turn off templates, set text, declare settings, hotkeys and menu buttons, show
alerts and start named timers. A hotkey, a button or a timer can call a handler that your code registered by name:

```csharp
Content.Yaml.RegisterHandler("openWindow", () => window.Toggle());
```

```yaml
vinculum: 1
hotkeys:
  - id: open
    key: Ctrl+M
    handler: openWindow
```

The SDK's `TemplateMod` has both: `Main.cs` (C#) and `Mod\Vinculum\templatemod.yaml` (YAML).

## 12. C# Script (needs the mod Vinculum Script; since version 1.1.0)

A code mod can ship C# source files instead of a compiled DLL. The separate mod **Vinculum Script** compiles them
when the game starts, and Core starts them like any code mod. You need no Visual Studio, no project file, no build
script and no DLL for each game version: a text editor is enough.

**The files:**

```
Mods\Enabled\MyMod\
  ModInfo.json            "VinculumId": "you.mymod", "VinculumRequires": ["vinculum.core>=1.1.3", "vinculum.script>=1.0.0"]
  Vinculum\Scripts\Main.cs
  Vinculum\Scripts\Council.cs  (more files and subfolders are fine)
```

A mod with scripts needs no `VinculumEntry`. It also needs no `VinculumMinVersion`: `vinculum.core>=1.1.3` in
`VinculumRequires` does the same check. All `.cs` files in `Vinculum\Scripts\` (also in subfolders) become
one assembly. The SDK's `TemplateScript` is such a mod: copy the folder to `Mods\Enabled\` and change it.

> With YAML files in the same mod, add `"VinculumEntry": ""` (an empty value). Without it, Vinculum Core 1.1.3 reads the
> YAML as the YAML of a data mod: `settings`, `hotkeys`, `buttons` and `timers` do not work.

**The start code:** top-level statements (code outside any class, in one file) run where `IVinculumMod.Start` runs:
on the start thread, once the game is up, with your mod id as the owner of hooks and handlers.

```csharp
int bonus = Mod.Config.Get("bonus", 50, "Money for the player each month.");

Events.NewMonth += () =>
{
    if (Game.Player != null) Mod.Log.Info($"A new month. The bonus is {bonus}.");
};
```

- **`Mod`** is your mod's `ModContext` (section 5): `Mod.Id`, `Mod.Folder`, `Mod.Config`, `Mod.Log`, save data.
- **No `using` lines needed** for `System`, `System.Collections.Generic`, `System.Linq`,
  `PavonisInteractive.TerraInvicta`, `Vinculum`, `Vinculum.Hooks`, `Vinculum.Kit` and `Vinculum.Library`. Add others yourself (for example
  `using UnityEngine;`).
- **Names that clash:** see "Names that clash" below.
- **`#if`:** A script has no build settings, so no symbol is set, not even `DEBUG`. Code in `#if MY_DEV` is left out, unless the same
  file starts with `#define MY_DEV`. For a switch, use a setting (`Mod.Config`).
- **Everything a DLL mod can do works:** the full API, the library, hooks, classes, records. Other files can hold
  classes only.
- **C# versions:** scripts compile with the newest C# (14). Tested on the game's runtime:

  | Works | Does not work (clear compile error) |
  |---|---|
  | records, `init`, `with`, record structs; target-typed `new`, `and`/`or`/`not` patterns, static lambdas | default interface methods (CS8701) and static abstract interface members (CS8919): the runtime cannot run them |
  | `required` members; index `^1`; ranges on strings, lists and `Span<T>`; list patterns, also with `..` | array slices `a[1..]` (CS0656: the runtime lacks `RuntimeHelpers.GetSubArray`); use `a.Skip(1).ToArray()` or a `Span` |
  | `Span<T>`, `stackalloc`, UTF-8 strings `"ab"u8`, function pointers | async streams `IAsyncEnumerable` (CS0234) |
  | raw strings, generic attributes, file-scoped namespaces, lambda types | module initializers (CS0234): use `[EarlyStart]`, which runs with your mod as the owner and catches errors |
  | primary constructors, collection expressions, `params` lists, `using` aliases for any type | |
  | C# 14 `field`, null-conditional assignment `a?.B = c`, extension members | |
  | tuples, `async`/`await` in methods, nullable annotations | |

  The game's runtime lacks some helper types that the compiler needs (`Index`, `Range`, and the attributes for
  `required`). Vinculum Script adds them to your mod when the game does not have them.
- **EarlyStart:** a static method with `[EarlyStart]` (namespace `Vinculum.Kit`) runs where `IVinculumEarly.EarlyStart`
  runs: on the start thread, after the game's code is loaded and before the game is up. It takes no parameter or
  the `ModContext`. Install hooks and subscribe events there only. Several methods run in the order of their class
  name, then their method name. A mod with a DLL and scripts runs the DLL's `EarlyStart` first.

```csharp
static class StartUp
{
    [EarlyStart]
    static void Early(ModContext mod) => Events.TemplatesLoaded += () => mod.Log.Info("templates loaded");
}
```
- The start code cannot use `await` (error `VS0001`): Vinculum runs it as one call on the start thread. Use `await`
  in a method or an event handler.

**Names that clash:** The namespaces that need no `using` line are open in every file, so a class of your own can have the same name as one of theirs. When a
`using` line brings your class in, the compiler cannot choose (error `CS0104`). Examples are `Log` (the game has one), and
`Reflect`, `FeatureState` and `FieldAccess<,>` (in `Vinculum.Kit`). Code in the same namespace as your class has no
problem. To repair it, do one of these:

- Rename your class. A generic class such as `FieldAccess<,>` needs this, because an alias cannot name an open generic
  type.
- Name your class for one file: `using Log = MyMod.Log;`.
- Name your class for all files, with one line in one file: `global using FeatureState = MyMod.FeatureState;`.

**Move a DLL mod to scripts:**

1. Copy the `.cs` files to `Vinculum\Scripts\`. Do not copy the project file or generated files.
2. Remove the DLL from the mod folder.
3. In `ModInfo.json`, remove `VinculumEntry` (with YAML files in the mod, set it to `""`). Set `version`, and add
   `vinculum.script>=1.0.0` to `VinculumRequires`.
4. Keep `VinculumId`. The settings and the save data of your players belong to this id.
5. Keep your entry class as a normal class, and call it from the start code: `new MyMod.Main().Start(Mod);`. For
   `EarlyStart`, use a static method with `[EarlyStart]`.
6. On the Workshop, add Vinculum Script as a Required item, and tell your subscribers in the change note. Steam does not
   subscribe them to it.

**DLL and scripts in one mod:** a code mod with `VinculumEntry` and a DLL can also have scripts. The scripts can use
the DLL's classes. They start right after the entry class's `Start`, with the same `Mod`.

**What can reference what:** a script can use the game's assemblies, Vinculum's, your mod's own DLL, and the DLLs and
scripts of the mods in your `VinculumRequires`.

**Compile errors:** the mod does not start. vinculum.log has each error with file, line and column, for example
`Vinculum\Scripts\Main.cs(12,5): error CS0103: The name 'Foo' does not exist in the current context`. The main-menu
line shows a red problem. Compiler warnings are INFO lines.

**The cache:** Vinculum Script compiles a mod once for each change (about one to three seconds). The build goes to
`Mods\VinculumData\cache\scripts\<id>\` (characters that a file name cannot have become `_`, with a short hash
added). The compiler runs in its own AppDomain, so it adds nothing to the game's memory. It is built again when a script, the game, Vinculum Core, Vinculum Script
or a referenced mod changes. You can delete the folder when the game is closed.

**Game updates:** your source is compiled against the player's game. When a game update renames a member that your
script uses, the player gets a compile error with the file and line, not a crash. All scripts of a mod compile together,
so one missing member stops the whole mod. For a part that can turn off alone, get a member that may be missing by its
name (`Reflect`) and check it with `GameProbe` (section 13).

**Shipping:** ship the `.cs` files; never ship the cache. On the Workshop, add both **Vinculum Core** and **Vinculum
Script** as Required items. A script is full C# code with the same rights as a DLL mod: it is not a sandbox.

## 13. The kit (namespace `Vinculum.Kit`; since version 1.1.0)

The kit is the small framework that bigger mods build again and again: parts of a mod that turn on and off alone, a
check of the game members they need, and safe hooks. It works in DLL mods and in C# scripts (scripts have
`using Vinculum.Kit;` already).

**A feature** is one part of your mod. It turns itself off when something fails, and the rest of the mod keeps working.

```csharp
FeatureSet features = ModFeatures.Start(Mod, masterSwitch: "general.enabled");   // in Start, or a script's start code

class SeventhSeat : ModFeature
{
    public override string Id => "council.seventhSeat";
    public override string Switch => "council.seventhSeat";   // true/false in your ini, read live
    static Hook<Func<TIFactionState, int>> _h;

    protected override bool Probe(GameProbe p) => p.Getter(typeof(TIFactionState), "maxCouncilSize") != null;

    protected override void Install() =>
        InstallHook(typeof(TIFactionState), "get_maxCouncilSize", Type.EmptyTypes,
                    (Func<TIFactionState, int>)(f => Active ? Math.Max(7, _h.Original(f)) : _h.Original(f)), out _h);
}
```

- **`ModFeatures.Start(mod, masterSwitch, assembly)`** finds every `ModFeature` class (default: in the calling
  assembly), makes one object each, orders them (`Order`, then `Id`) and starts them: switch, `Probe`, `Install`. It
  writes "Kit: 3 of 4 features on (off: ...)" (before version 1.1.2 also "id on" per feature). It returns a `FeatureSet` (`All`, `Get(id)`,
  `OnCount`). Call it once per assembly: a mod with a DLL and scripts can call it in both.
- **Off:** an exception in `Probe` or `Install`, a failed probe check, a hook that cannot be installed, or a hook that
  Vinculum turned off after 20 errors turns the feature off with one WARN line: "id off: reason". The first reason
  counts. `Fail(why, e)` does it yourself.
- **`Active`** is true when the feature is on, the master switch and its own `Switch` are on, its `Needs` are met
  (`Nothing`, `Campaign` (the default) or `CampaignUi`) and, in a skirmish, `InSkirmish` is true. Read it in every
  hook: a feature that goes off keeps its hooks, so each hook must then only call `Original`.
- **Event methods** (main thread): `OnGameReady(loaded)`, `OnCampaignUi()`, `OnLeaving()`, `OnActiveChanged(active)`.
  An exception in the first two (or in `OnActiveChanged(true)`) turns the feature off. In a campaign the order is
  `OnCampaignUi`, then `OnGameReady`; every feature gets the event method before any `OnActiveChanged` of that event.
  When the library's UI part is off, GameReady stands in for the campaign UI and CampaignUnloaded for scene leaving
  (`OnLeaving` can then come twice in a row).
- **Helpers in a feature:** `InstallHook(type, method, args, replacement, out hook)` (the mod is the owner; false and
  off when it fails), `Guard(work)` / `Guard(work, fallback)`, `Note(key, text)` (one INFO line per key).

**`GameProbe`**: `Method`, `MethodNoArgs`, `Constructor`, `Field` (optional exact type), `Property`, `Getter`,
`GameType(fullName)`, `EnumMember`, `Check(ok, what)`. Each returns what it found or null, and records what is missing.
`Ok` and `Missing` ("missing TIFactionState.foo (field)"). A missing method lists the overloads that exist.

**`Reflect`**: `FindType` (cached), `FindMethod`, `FindField`, `FindProperty`, `FindConstructor`, and compiled
accessors that allocate nothing: `Field<TOwner, T>(name)` (`Get`, `Set`), `Property<TOwner, T>(name)` (a getter
delegate), `Method<TDelegate>(type, name, args)`.

**`ModTexts`**: `new ModTexts(Mod, "MyMod.")`, then `T("Window.Title", args)`. A missing text gives the key and one WARN
line per key (no WARN line when the library's UI part is off). `Has(key)`.

**`ModLog.WarnOnce(key, text)` / `InfoOnce(key, text)`**: one line per key for the session.

**More feature options** (all optional):

- **`Requires`** (feature ids of the same assembly): the feature starts after them. When one of them is off at start,
  or turns off later, this feature turns off too: "needs X, which is off". An unknown id or a cycle turns it off.
- **Degraded:** `using (p.Optional()) { ... }` in `Probe` (or `p.Optional(ok, what)`): a missing member there does not
  turn the feature off; the feature works only in part. `Degrade(why)` does the same from your code. `Degraded` and
  `DegradedReasons` tell it; the start line says "id on (works only in part)", and `FeatureSet.ToString()` lists it.
- **Error limit:** `ErrorLimit` (default 0: no limit) and `Error(what, e)`. For errors that your own code catches
  (for example in a hook): the first one writes a WARN line; at the limit the feature turns off. `ErrorCount` counts.
- **`ActiveWhen()`:** an extra condition for `Active`, for example your own settings. The event methods still come
  when it gives false, so the feature can prepare. A settings change makes the kit check `Active` again; for another
  reason, call `RefreshActive()`. An exception in it turns the feature off.
- **Part hooks:** `InstallPartHook(part, type, method, args, replacement, out hook)`. When the hook cannot go in (or
  Vinculum turns it off after 20 errors), only that part turns off: the feature stays on and is degraded.
  `PartWorks(part)` tells if the part still works. `Degrade(key, why)` writes one line per key.
- **More event methods:** `OnProjectCompleted(faction, project)` (in a campaign). `OnLeaving` also comes for a
  feature that turned off after its `Install` ran, so it can put back what it changed.
- **Before the features:** `FeatureSet.BeforeGameReady` and `FeatureSet.BeforeProjectCompleted` run your mod code
  before any feature sees the event (for example a scan that the features need). `FeatureSet.RequestRefresh()` asks
  for a check of every feature's `Active`.
- **Test switch:** `ModFeatures.Start(Mod, testSwitch: "test.offFeatures")`: the feature ids in that ini key (comma
  list) turn off at start, before their probe. For your own tests.
- **Fast switches:** `Active` reads the switch values from a cache; a settings change clears it. So `Active` takes no
  lock, and a bad ini value gives one WARN line, not one per read.
- **`Note(key, text)`** is public: other classes of the mod can write a note for a feature.
- **`Mod.Log.Verbose(text)`:** a "[verbose]" INFO line, written only while `Mod.Log.VerboseOn` is true. Set it from a
  dev setting of your mod. Unlike `Mod.Log.Debug`, it also works in the players' Release build.

**`KitSettings`**: declares settings on the "Mod settings" screen (`UI.Settings`) with labels from your text files.

```csharp
var settings = new KitSettings(Mod, new ModTexts(Mod, "MyMod."));
settings.Section("General");                                 // text "MyMod.Section.General", else "General"
ModSetting<bool> on = settings.Toggle("general.enabled", true); // label "MyMod.Setting.general.enabled" (+ ".Desc")
settings.FeatureSwitches(features, "Features");             // one check box per feature with a Switch
```

`Toggle`, `Int`, `Float`, `Choice`, `Text` and `Hotkey` match `UI.Settings`; a missing label text shows the key, a
missing description shows none. Each one takes an optional `applies:` value (`SettingApplies.OnLoad` or `OnRestart`)
for the tag on the screen. `Settings` gives the `ModSettings` underneath.
