// Template for a C# Script mod: Vinculum Core 1.1.1 or later, with the mod Vinculum Script. There is nothing to build.
// Copy this folder into Mods\Enabled\, change the names and the VinculumId in ModInfo.json, and start the game.
// Guide: modding.md, sections 12 (C# Script) and 13 (the kit).

// Code outside a class is the start code: it runs once, where a DLL mod's Start runs. "Mod" is your ModContext.
var texts = new ModTexts(Mod, "TemplateScript.");

// Settings on the "Mod settings" screen. TemplateScript.en has the labels: TemplateScript.Setting.<key>.
var settings = new KitSettings(Mod, texts);
settings.Section("General");
settings.Toggle("general.enabled", true);
Options.MissionBonus = settings.Float("mission.bonusAmount", 0f, 0f, 0.25f);

// Finds the ModFeature classes of all script files (here MissionBonus.cs) and starts each one alone.
FeatureSet features = ModFeatures.Start(Mod, masterSwitch: "general.enabled");
settings.FeatureSwitches(features, "Parts");

// Events run on the game's main thread, where game objects are safe to read.
Events.GameReady += loaded =>
{
    if (Game.IsSkirmish) return;
    Mod.Log.Info($"Campaign ready ({(loaded ? "loaded" : "new")}). Player: {Game.Player?.displayName}");
    UI.Toast(texts.T("Hello"));
};

/// <summary>Values that more than one script file uses.</summary>
static class Options
{
    public static ModSetting<float> MissionBonus;
}
