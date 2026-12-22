# Reference

The docs of every public type and member of Vinculum Core 1.1.1, with an example for each library call. They are
generated from the code of each release. Do not edit them.

| File | What |
|---|---|
| `Vinculum.API.xml` | The namespace `Vinculum` (the Core API and the library: `Actions`, `GameEvents`, `Content`, `UI`, `Query`, `Features`) `Vinculum.Library` (the support types) and `Vinculum.Kit` (the kit). |
| `Vinculum.Hooks.xml` | The namespace `Vinculum.Hooks` (`Hook.Find`, `Hook.Install`, the `Hook` object). |

The same members are in the "Reference" of the [Vinculum Guide](https://biasnil.github.io/Vinculum-SDK/#reference).

## IntelliSense

Visual Studio, Rider and VS Code (with the C# Dev Kit) show the docs of a DLL while you type when a file
`<DLL name>.xml` is next to the DLL that your project references. Your project references the DLLs of the installed
Vinculum Core, so copy the files there:

1. Copy `Vinculum.API.xml` to
   `<game folder>\Mods\Enabled\Vinculum Core\Version\` and rename it to `Vinculum.API.v1.0.65.xml` (the name of the
   DLL, with `.xml`).
2. Copy `Vinculum.Hooks.xml` to `<game folder>\Mods\Enabled\Vinculum Core\Core\`. Keep its name.
3. Build or reload your project.

- A copy that you installed yourself is in `Mods\Enabled\VinculumCore` (no space).
- For another game version, use the name of that API DLL, for example `Vinculum.API.v<game version>.xml`.
- A Vinculum Core update can replace the mod folder. Then copy the files again.
- These files are not a part of your mod. Never ship them.
