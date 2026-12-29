# How to help

Thank you for your help with Vinculum Core and its SDK.

## Issues

Issues are welcome for:

- a bug of Vinculum Core,
- a mistake in the docs, the reference or the guide,
- a request for something that Vinculum Core does not do.

Use the forms when you open an issue: "Bug report" or "Feature request". For questions and help, use the
[Discord server](https://discord.gg/2pH3xnXnfK).

A bug of another mod goes to the page of that mod, not here.

## Pull requests

The source code of Vinculum Core is not public, and the files in this repository are generated from it. So pull
requests are not merged, also not for the docs. To report a mistake in the docs, open an issue. Give the file and
the line, or the section of the guide.

## Before you report a bug

1. Enable only Vinculum Core and the mod that has the problem. Does the problem stay?
2. Make sure that "Use Mods" is on in the game's Mods menu.
3. Make sure that `version.dll` is next to `TerraInvicta.exe` in the game folder.
4. Read the line at the top left of the main menu. Click it to see the problems.

## The logs

Attach these files to a bug report:

- `boot.log`, `vinculum.log`, `boot-prev.log` and `vinculum-prev.log` from
  `<game folder>\Mods\VinculumData\logs\`,
- `Player.log` from `%USERPROFILE%\AppData\LocalLow\Pavonis Interactive\TerraInvicta\`.

The logs contain folder paths of your PC. They can contain your Windows user name. You can replace the name before
you upload the logs.

The game closed without an error in vinculum.log: set `log.details = true` in
`<game folder>\Mods\VinculumData\config\vinculum.core.ini`, make the crash happen again, then attach the files.
