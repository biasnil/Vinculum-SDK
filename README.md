# Vinculum SDK

The SDK and the guide for Vinculum Core 1.1.3, the script extender for Terra Invicta 1.0.65 (single player).

## What Vinculum is

Terra Invicta loads data from mods: JSON templates, text and pictures. It does not load code. Vinculum Core is a mod
that lets mods run C# code in the game.

- **Code mods.** A code mod is a normal Terra Invicta mod with C# code. Vinculum Core starts it at the main menu and
  gives it events, settings, data for each save, hooks on game methods and a library of ready calls.
- **DLL or scripts.** The code is a DLL that you build, or C# source files that you do not build. The mod Vinculum Script
  compiles the source files when the game starts.
- **Data mods.** A data mod has no code. Its YAML files add, copy, change and turn off templates, set text and show
  messages.
- **The library.** `Actions`, `GameEvents`, `Content`, `UI`, `Query` and `Features` are in Vinculum Core, in the same
  DLL as the rest of the API.
- **What players install.** Players subscribe to Vinculum Core on the Steam Workshop and copy one file,
  `version.dll`, into the game folder once. For script mods, they also subscribe to Vinculum Script.
- **It changes nothing alone.** Vinculum Core on its own does not change the game. It only runs the mods that the
  player enables.

Vinculum Core is not affiliated with Pavonis Interactive or Hooded Horse.

## Links

| What | Where |
|---|---|
| Vinculum Core (the mod that players install) | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3855923101) |
| Vinculum Script (for mods with C# source files) | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3858774731) |
| The Vinculum Guide (quick start, concepts, cookbook, reference) | [biasnil.github.io/Vinculum-SDK](https://biasnil.github.io/Vinculum-SDK/) |
| The SDK zip and the guide as a PDF | [Releases](https://github.com/biasnil/Vinculum-SDK/releases/latest) |
| Questions and help | [Discord](https://discord.gg/2pH3xnXnfK) |
| Bug reports and requests | [Issues](https://github.com/biasnil/Vinculum-SDK/issues) (use the forms) |

## What is in this repository

| Folder or file | What |
|---|---|
| [`docs/modding.md`](docs/modding.md) | The code mod manual: how a code mod is built, started and shipped. Section 11: the library. Section 12: C# Script. Section 13: the kit. |
| [`docs/YAML.md`](docs/YAML.md) | The YAML data files: every section and key. |
| [`docs/FEATURES.md`](docs/FEATURES.md) | Every library feature id (103), with its part and its availability rule. |
| `docs/index.html` | The Vinculum Guide as one page. GitHub Pages shows it at the guide link above. |
| [`reference/`](reference/README.md) | `Vinculum.API.xml` and `Vinculum.Hooks.xml`: the docs of every public type and member, with an example for each library call. Your editor can show them (IntelliSense). |
| [`TemplateMod/`](TemplateMod/Main.cs) | A project that builds: `TemplateMod.csproj`, `Main.cs` (a setting, an event, a hook, the library), `Mod/ModInfo.json` and `Mod/Vinculum/templatemod.yaml`. |
| [`TemplateScript/`](TemplateScript/Vinculum/Scripts/Main.cs) | A script mod that works, with nothing to build: `ModInfo.json`, `TemplateScript.en`, and `Main.cs` and `MissionBonus.cs` in `Vinculum/Scripts/`. |
| [`CHANGELOG.md`](CHANGELOG.md) | What each version has. |
| [`LICENSE.txt`](LICENSE.txt) | The license. |

The SDK has no DLLs. You build against the DLLs of the Vinculum Core that you installed, so your mod always matches
what players run. The SDK zip on the Releases page has the docs, the reference and the template, for use without
Git.

## What you need

**Players:**

1. Terra Invicta 1.0.65 on Windows.
2. Vinculum Core from the Steam Workshop.
3. The file `version.dll` next to `TerraInvicta.exe`. It is in the folder `Copy to Game Folder` of Vinculum Core.
4. "Use Mods" on in the game's Mods menu.
5. Vinculum Script from the Steam Workshop, only for script mods.

**Modders** of a script mod need a text editor, and nothing more.

**Modders** of a DLL mod also need:

1. The .NET SDK, for the `dotnet build` command. The project is for .NET Framework 4.7.2 (`net472`). When Visual
   Studio's reference files for .NET Framework 4.7.2 are not on your PC, the first build downloads them from NuGet.
2. Vinculum Core installed as a player installs it, and started once. The build reads the game's DLLs from
   `<game folder>\TerraInvicta_Data\Managed` and Core's DLLs from its mod folder.

## Quick start: a script mod

1. Install Vinculum Core as in step 1 of the DLL mod below. Subscribe to Vinculum Script too.
2. Close the game. Copy the folder `TemplateScript/` to `<game folder>\Mods\Enabled\` and rename the copy.
3. In its `ModInfo.json`, set `title`, `author` and `VinculumId` (for example `you.mymod`).
4. Start the game. The line at the top left of the main menu shows
   `Vinculum Core 1.1.3 · 1 code mod · no problems`.
5. Open `<game folder>\Mods\VinculumData\logs\vinculum.log`. It says "Mods started" with your
   mod. When a file has an error, the log gives the file, the line and the column.
6. Change `Vinculum\Scripts\Main.cs`. The next start of the game compiles it again.

## Quick start: a DLL mod

1. Install Vinculum Core: subscribe on the Steam Workshop, start the game once, then close it. Copy
   `Mods\Enabled\Vinculum Core\Copy to Game Folder\version.dll` into the game folder, next to `TerraInvicta.exe`.
2. Copy the folder `TemplateMod/` to a folder of your own.
3. Rename the project. For example, use `MyMod` and the id `you.mymod`:
   - Rename `TemplateMod.csproj` to `MyMod.csproj`. In it, set `AssemblyName` and `RootNamespace` to `MyMod`.
   - In `Main.cs`, change `namespace TemplateMod` to `namespace MyMod`.
   - In `Mod/ModInfo.json`, set `title`, `author`, `VinculumId` (`you.mymod`) and `VinculumEntry` (`MyMod.Main`).
     `VinculumEntry` must be the full name of your class, or Vinculum Core cannot start your mod.
4. Close the game. In your project folder, run:

   ```text
   dotnet build -c Release -p:GameDir="<game folder>" -p:InstallMod=true
   ```

   `<game folder>` is the folder with `TerraInvicta.exe`. The build copies your mod to
   `<game folder>\Mods\Enabled\<your mod>\`.
5. Start the game. The line at the top left of the main menu shows
   `Vinculum Core 1.1.3 · 1 code mod · no problems`.
6. Open `<game folder>\Mods\VinculumData\logs\vinculum.log`. Your mod's lines have your id in front.
   The log is short for players: to see your INFO lines, set `log.details = true` in
   `Mods\VinculumData\config\vinculum.core.ini` and restart the game.

Next: read the [10-minute quick start](https://biasnil.github.io/Vinculum-SDK/#10-minute-quick-start) of the guide.

## IntelliSense

Your editor can show the docs of the API while you type. The steps are in
[`reference/README.md`](reference/README.md).

## Shipping your mod

- On the Steam Workshop, add Vinculum Core as a **Required item** of your mod. For a script mod, add Vinculum Script too.
- Never ship a file of Vinculum Core with your mod: no `Vinculum.*.dll`, no `version.dll`, no file from this SDK
  except your own copy of a template.
- Say "needs Vinculum Core 1.1.3 or later" in your mod's description.

## Help and bug reports

When something goes wrong, the logs tell why. They are in `<game folder>\Mods\VinculumData\logs\`:

| File | What |
|---|---|
| `boot.log` | The start-up of Vinculum Core. |
| `vinculum.log` | The loader, the events, the library and the code mods. |
| `boot-prev.log`, `vinculum-prev.log` | The same logs from the start before (send them after a crash). |
| `Player.log` | The game's own log, in `%USERPROFILE%\AppData\LocalLow\Pavonis Interactive\TerraInvicta\`. |

- A problem of Vinculum Core, or a mistake in the docs or the guide: open an issue with the
  [bug report form](https://github.com/biasnil/Vinculum-SDK/issues/new/choose). Attach the logs.
- A question: ask on [Discord](https://discord.gg/2pH3xnXnfK).
- A problem of another mod: report it on that mod's page.

The logs contain folder paths of your PC. They can contain your Windows user name. You can replace the name before
you upload the logs. More in [`CONTRIBUTING.md`](CONTRIBUTING.md).

## License

© 2026 BiasNil. All rights reserved. Vinculum Core is proprietary software. It is not open source.

- Vinculum Core is free for personal use.
- You may make, publish and share mods that use Vinculum Core. You may compile them against the public API
  (`Vinculum.API` and `Vinculum.Hooks`) and call that API at run time. Your mod stays yours.
- You may copy and change the template mod and the code samples of the docs for your mod.
- Re-uploading, redistributing, modifying or selling Vinculum Core is not allowed without written permission. No
  warranty.

The full terms are in [`LICENSE.txt`](LICENSE.txt).

The source code of Vinculum Core is not public. This repository has the SDK and the guide only.
