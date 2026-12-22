# YAML data files for Vinculum Core 1.1.1

This guide is for modders. It tells how to change and add game content with YAML files, with no code. For code
mods and the C# side, see `modding.md`.

YAML is data only. It never runs code. Logic ("when", "if", "every") is C# in a code mod (a DLL or C# scripts). A YAML file can only name a handler, a timer or a condition that a code mod registered.

## 1. Where the files go

- Put the files in a folder named `Vinculum` inside your mod folder: `Mods\Enabled\MyMod\Vinculum\traits.yaml`.
  Subfolders are allowed. Core reads no YAML outside this folder.
- The extension is `.yaml`. A `.yml` file gets one WARN ("rename to .yaml") and is not read.
- The encoding is UTF-8, with or without a byte order mark. Line ends are LF or CRLF.
- A path must not contain `.json`, `.manifest`, `.bank`, `CouncilorName.csv`, `OrgName.csv` or
  `SpaceAssetName.csv`. The game reads files by these names, so Core refuses such a YAML file (ERROR, file skipped).
- Limits per file: 1 MiB, 32 nesting levels, 100,000 nodes.
- The game itself never reads `.yaml` files. When Vinculum Core is off or not installed, your YAML files do nothing.
  They cannot break the game.

**Code mod or data mod.** A code mod has `VinculumEntry` in its `ModInfo.json`. Its YAML belongs to its `VinculumId`
(or to the folder name when it has no `VinculumId`), and it applies only when Core starts the mod. A data mod is a
normal mod folder with a `ModInfo.json` and a `Vinculum` folder. It has no `VinculumEntry`; a `VinculumId` in it is
not used. Its owner id is `data:` plus the folder name in lower case, with each character that is not a-z or 0-9
changed to `-` (folder "My Mod" gives `data:my-mod`). Write "Needs Vinculum Core" in the description of a data mod.
A mod with C# scripts and YAML files needs `"VinculumEntry": ""` (an empty value). Without it, Core reads its YAML as the
YAML of a data mod.

## 2. When Core reads the files, and in which order

- Core reads every YAML file once per game start, in the game's first template load (before the main menu). A
  changed, new or deleted file applies at the next game start.
- If the game's "Use Mods" switch is off, Core reads no YAML. Core reads only `Mods\Enabled`.
- Mod order: code mods in Core's start order (`VinculumRequires` first, then `LoadOrder`, title and folder name).
  Data mods take part with `LoadOrder`, then title, then folder name.
- Inside one mod: files by their path inside `Vinculum\` (ignoring case), then top to bottom in each file.
- A mod's YAML comes before its code: code in `Start` can change its own YAML content again. One exception: if your
  mod has `EarlyStart` (`IVinculumEarly`), its `settings`, `hotkeys` and `buttons` are declared after `EarlyStart`
  (and before `Start`). Declare them again in `Start` if you need them in code.
- If a player switch turns off a part or a feature that a section needs (for example `feature.Content.Register = false`),
  the section is skipped with one WARN line. That is not an error of your file.

## 3. The file format

Every file starts with the format version. Then come an optional `requires` and the sections, in any order. Each
section is at most once in a file.

```yaml
vinculum: 1                 # required, the first key
requires:                   # optional: skip this file when one of these does not run
  - vinculum.core>=1.1.1
  - other.mod
add: ...
patch: ...
```

- A file without `vinculum: 1` as its first key is skipped with an ERROR.
- An unknown top-level key is an ERROR. The file is skipped.
- `requires` takes code-mod ids and `vinculum.core`, each with an optional `>=version` (the same form as
  `VinculumRequires`). When a need is not met, the file is skipped with one INFO line. This is not an error. Use
  it for optional files: "apply this file only when OtherMod runs".

## 4. The YAML that Core reads

Core has its own strict reader. A form that it does not support is an error that names the form and the fix. Every
file that it accepts is also valid YAML 1.2.

You can use:

| Form | Example |
|---|---|
| Mapping | `key: value`, or `key:` with the value on the next lines, indented. |
| List | `- item` lines. A list under a key may have the same indent as the key. |
| Flow list of values | `tags: [a, 'b c', "d"]`, and `[]` for an empty list. |
| Plain text | `name: Brave`. It ends at ` #` (a comment). |
| Quoted text | `'it''s'` and `"line\nbreak"` (escapes `\\ \" \/ \n \r \t \uXXXX`). |
| Comments | `# ...` on its own line, or after a space. `a#b` is text. |
| null | `null` (no quotes) for no value. |
| Paths as keys | `statMods[0].strValue: "2"`. |

You cannot use (each one is an error with a fix): anchors and aliases (`&a`, `*a`), tags (`!!float`), merge keys
(`<<`), directives (`%YAML`), a second document (`---`) or `...`, complex keys (`? key`), block scalars (`|`, `>`),
flow mappings (`{a: 1}`), lists inside flow lists (`[[1, 2]]`), values that go on to the next line, tabs in the
indentation, and empty values (write `""`, `[]` or `null`).

## 5. Values

- The reader gives every value as text. It never decides a type by itself. So `no`, `on`, `NO` and `1.10` stay text
  until a field needs a type. The field decides.
- **Numbers:** digits, an optional `-`, an optional fraction and an optional exponent (`-1.5e3`). No `+`, no hex, no
  `_`, no `,`. NaN and Infinity are refused. A float or double above 1e27 is refused (the game could not save it).
  Core never clamps a YAML number: a wrong number is an error. One exception: the default and the value of an `int`
  or `float` setting are kept between its `min` and `max` (no error). A whole-number field refuses a fraction.
- **true and false:** only `true` or `false`, in lower case.
- **Enums:** the exact member name, with the same case (`Additive`). Numbers are refused. A flags enum takes a list
  of names. The error gives the nearest name.
- **null:** only for a field that can be empty.
- **Fields:** the names the game's JSON uses (case-sensitive). An unknown field is an error with the nearest name:
  `TITraitTemplate has no field "XPModifer". Did you mean "XPModifier"?`
- **`$type`:** a mapping may name its class with `$type`, as in the game's JSON (the full class name). The class must
  be loaded (from the game or a running code mod), fit the field, and have a public constructor without parameters.

## 6. The sections

### add: new templates (Content.Register)

```yaml
add:
  TITraitTemplate:
    - dataName: MyModBrave
      XPModifier: 0.1
      baseChance: 0
      statMods:
        - stat: Command
          operation: Additive
          strValue: "1"
      tags: [MyMod]
```

`dataName` is required. A name that exists already (from the game, a mod or Content) is refused: change existing
templates with `patch`. The Content type policy applies. Only these types: `TITraitTemplate`, `TIEffectTemplate`,
`TINarrativeEventTemplate`, `TIOrgTemplate`, `TIProjectTemplate`, `TIObjectiveTemplate`, and a code mod's own
template classes. Other types (for example techs, missions, councilor types, hab modules, ship parts, nations and
regions) are refused in 1.0. The same types apply to `clone`.

### clone: a copy of a template (Content.Clone)

```yaml
clone:
  TITraitTemplate:
    MyModRich:            # the new dataName
      from: Affluent      # required
      copyText: true      # optional, default true: the copy gets the source's text
      set:
        XPModifier: 0.25
```

The operations of `patch` (below) change the copy. A copy with a wrong operation is dropped whole.

### patch: change loaded templates (Content.Set and the path helpers)

```yaml
patch:
  TITraitTemplate:
    Affluent:
      set:
        XPModifier: 0.5
        statMods[0].strValue: "2"
      scale:
        incomeMoney: 1.1
      addToList:
        tags: [MyMod]
  TIGlobalConfig:
    globalConfig:
      scale:
        ExcessMCToMoneyConversion_Day: 1.5
```

| Operation | Value |
|---|---|
| `set` | path: value |
| `add` | path: number (a number field) |
| `scale` | path: factor (a number field) |
| `addToList` | path: list of items |
| `removeFromList` | path: list of items |
| `clear` | list of paths |

A path is field names joined by `.`, with list indexes in `[]`. Core keeps the original value and applies the
changes again at every template load. So `scale` and `add` never stack. Each operation is one entry: a wrong one
drops only itself.

`patch` accepts every template type except `TISpaceShipTemplate` and `TIPriorityPresetTemplate` (the save stores
them).

### disable: turn templates off

```yaml
disable:
  TITraitTemplate: [OtherModTrait]
```

Only for traits, objectives, narrative events and orgs. A save that names a turned-off template of these types still
loads. Other types are refused.

Only templates from mods (a `.json` or `.vjson` file of a mod). The game's own templates are refused: the game's code
finds many of them by name (for example the org of a faction, or the trait "Marked"), and a missing one can crash the
game. If you turn off a template of another mod, make sure that nothing else names it.

### text: text per language (Content.Text.SetMany)

```yaml
text:
  en:
    TITraitTemplate.displayName.MyModBrave: Brave
  deu:
    TITraitTemplate.displayName.MyModBrave: Tapfer
```

The codes are the game's language folders: chs, cht, cze, deu, en, esp, fr, ita, jpn, kor, pol, por, rus, ukr. An
unknown code is a WARN. The text goes in from the main menu on. A key that only English has shows its English text in
other languages.

### settings: the settings screen of a code mod (UI.Settings)

```yaml
settings:
  - key: bonus
    type: float           # bool, int, float, choice, text, hotkey
    default: 1.0
    min: 0                # int and float: required
    max: 5
    label: MyMod.Settings.Bonus      # text or a loc key (optional)
    description: The bonus for each month.
    section: Economy      # optional: a header on the screen ("ECONOMY")
    applies: load         # optional: now (default), load (tag "ON LOAD") or restart (tag "RESTART")
  - key: mode
    type: choice
    default: Normal
    choices: [Easy, Normal, Hard]
    applies: restart
```

The values go in your mod's ini (`Mods\VinculumData\config\<id>.ini`). Your code reads them with `mod.Config.Get`.
The player changes them in the game, on the "Mod settings" screen, and the ini is written at once. Read the value
with `mod.Config.Get` each time your code uses it, and a change applies at once (see "Settings in the game" in
`modding.md`). `applies` says when a change takes effect, and the row shows it as a tag (`ModSetting.Applies` in C#):
`now` when your code reads the value when it uses it, `load` when it reads it at TemplatesLoaded, AfterLoad or
GameReady ("ON LOAD"), `restart` when it reads it only in Start ("RESTART"). `section` puts the setting under that
header; settings with no section come first. When your code declared the same key first, the code's tag and section
stay.
A `hotkey` setting with the key of a YAML hotkey lets the player change that hotkey. Only `scope: game` (the default)
in 1.0. In a data mod, `settings` is an error (no code reads the values).

### hotkeys: mod hotkeys (UI.Hotkeys.Register)

```yaml
hotkeys:
  - id: open
    key: Ctrl+M           # modifiers and one key; not Escape, Tab, the console key or a mouse button
    scope: Strategy       # Strategy (default), MainMenu, Combat, Any
    handler: openWindow   # a handler of the same mod (Content.Yaml.RegisterHandler)
    label: Open my window # plain text (not a text key), shown in the ini comment and the clash log
```

### buttons: main-menu and pause-menu buttons (UI.MainMenu.AddButton, UI.PauseMenu.AddButton)

```yaml
buttons:
  - menu: main            # main or pause
    label: MyMod.UI.Open
    handler: openWindow
    order: 10             # optional; lower comes first
```

A hotkey, a button or a timer calls a handler that the same code mod registers by name in its `Start`:

```csharp
Content.Yaml.RegisterHandler("openWindow", () => myWindow.Toggle());
```

If no code registered the handler, Core writes one WARN line at the first campaign, and a press does nothing.
Hotkeys and buttons need a code mod.

### alerts: a toast or a game alert at a fixed moment (UI.Toast, UI.Notify.Alert)

```yaml
alerts:
  - when: newCampaign     # mainMenu, newCampaign, campaignLoaded, campaignReady, newMonth, newQuarter, newYear, timer
    text: MyMod.Welcome
    level: Success        # toast: Info (default), Success, Warning, Error
    seconds: 4            # toast: 1 to 30
  - when: timer
    timer: mymod.weekly   # a named timer (see timers)
    style: alert          # toast (default) or alert
    headline: MyMod.WeeklyHeadline
    text: MyMod.WeeklyText
```

A toast does not pause the game. An alert is the game's own alert box: it pauses the game and needs a campaign. Data
mods can use alerts.

Rules between the keys (a wrong one drops the alert): `timer` only with `when: timer`. `headline` only with
`style: alert`. `level` and `seconds` only with `style: toast`. `style: alert` is refused with `when: mainMenu`. The
text must not be empty.

### timers: named game-time timers (GameEvents.Timers)

```yaml
timers:
  - name: mymod.weekly    # must start with your mod id and a dot
    every: 7              # or: after: 30 (days), afterHours: 12, date: 2030-01-01
    handler: weeklyCheck  # optional: a handler of the same mod (Content.Yaml.RegisterHandler)
```

Give exactly one of `every`, `after`, `afterHours` and `date`. `every` and `after`: 1 to 36500 days.
`afterHours`: 1 to 876000 hours. `date`: year-month-day (`2030-01-31`). `exact: true` (only with `after`; default
`false`) fires at the exact hour, not at the start of the day; `afterHours` is always exact.

Core schedules the timers when a new campaign starts. A repeating timer is also scheduled at a load when the save does
not have it. When it fires, it calls the named handler (if given) and every `GameEvents.Timers.On(name, handler)` of
code; a YAML alert can use it too.
Timers are kept in Vinculum's side file, never in the game's save. Timers need a code mod.

## 7. Errors

Each message names the file, the line and the column, and says what to do:

```
MyMod/Vinculum/traits.yaml:12:7: ERROR: TITraitTemplate has no field "XPModifer". Did you mean "XPModifier"? Entry MyModBrave dropped.
```

- A syntax error (section 4) skips the whole file.
- A header error (section 3) skips the whole file.
- A value error drops one entry: one template, one operation, one text key, one setting. The rest of the file applies.
- The messages go to `Mods\VinculumData\logs\vinculum.log`, with the owner id. At most 20 per file, then one line
  "and N more". Each mod with YAML errors gets one problem (a warning) in Vinculum's status, counted in the main-menu
  line: "MyMod: 3 YAML error(s), see log".
- `Content.Yaml.Files` lists every file with its state (applied, skipped, needs not met), the entries applied and
  dropped, and its messages.

## 8. What YAML never does

It never runs code, hooks a method, or calls Actions. It never changes a running campaign: it changes templates, text
and declarations only. It never writes to the game save. It never reads files outside its own `Vinculum` folder,
never writes files, and never changes another mod's settings or `vinculum.core.ini`. A save that uses YAML content
loads without the YAML's mod, with the YAML and Content parts off, and without Core (the Content rules and the Save
Guard apply to YAML content as to code content).

## 9. Your own data files

A code mod can read its own YAML files with the same strict reader. Core applies nothing:

```csharp
YamlDocument doc = Content.Yaml.Load("Data/rules.yaml");     // a path inside your mod folder
if (!doc.Ok) foreach (YamlMessage m in doc.Messages) mod.Log.Warn(m.ToString());
string speed = doc.Root?.Get("speed")?.Text;                 // text: read numbers with invariant culture
```

`Content.Yaml.Parse(text, name)` reads text the same way. Do not put such files in the `Vinculum` folder: Core reads
that folder as Vinculum files.

## 10. Turning it off

`part.Yaml = false` in `Mods\VinculumData\config\vinculum.core.ini` turns the YAML layer off. The rest of Vinculum
Core and the code mods still run. `feature.Yaml.Add = false` (or another kind) turns one kind off.
