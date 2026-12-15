// Template for a Vinculum Core 1.0.0 code mod. Rename the namespace, the class and the ids, then build.
// Guide: modding.md (Vinculum SDK). API reference: Vinculum.API.xml and Vinculum.Hooks.xml. YAML data: YAML.md and
// Mod\Vinculum\templatemod.yaml. Feature ids for Features.IsAvailable: FEATURES.md.
using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;
using Vinculum;
using Vinculum.Hooks;

namespace TemplateMod
{
    /// <summary>
    /// The class named by "VinculumEntry" in Mod\ModInfo.json. Vinculum creates it once with this constructor
    /// without arguments and calls Start at the main menu.
    /// </summary>
    public sealed class Main : IVinculumMod
    {
        // The hook object: its Original calls the game's own method. Static, because the replacement can run
        // at any time, on the thread that calls the game method.
        private static Hook<Func<TIMissionResolution_Contested, TIMissionTemplate, TICouncilorState, TIGameState, float, bool, float>> _chance;
        private static float _bonus;

        public void Start(ModContext mod)
        {
            // Settings live in Mods\VinculumData\config\<VinculumId>.ini; the description becomes a comment there.
            // The default 0 keeps the game unchanged until the player edits the file.
            _bonus = mod.Config.Get("successBonus", 0f, "Added to your councilors' mission success chance (0.05 = +5 %). 0 = off.");
            mod.Log.Info($"Started on Vinculum Core {Api.VersionText}, game {mod.GameVersion}. Success bonus: {_bonus}.");
            // The library inside Core comes with the same "using Vinculum;": Actions, GameEvents, Content, UI, Query, Features.
            mod.Log.Info(Features.Summary);
            // Mod\Vinculum\templatemod.yaml names this handler for its hotkey (Ctrl+Shift+T on the campaign map).
            // YAML never runs code itself: it can only call a handler that code registered by name.
            Content.Yaml.RegisterHandler("sayHello", () => UI.Toast(UI.Text.Get("TemplateMod.Hello")));

            // Events run on the game's main thread, where game objects are safe to read.
            Events.GameReady += loaded => mod.Log.Info($"Campaign ready ({(loaded ? "loaded" : "new")}). Player: {Game.Player?.displayName}");

            // Hook.Find names overloads clearly when the game changes; the "out" form stores the hook before the
            // patch goes live, so the replacement never sees a null _chance.
            var target = Hook.Find(typeof(TIMissionResolution_Contested), "GetSuccessChance",
                typeof(TIMissionTemplate), typeof(TICouncilorState), typeof(TIGameState), typeof(float), typeof(bool));
            Hook.Install(target, (self, mission, councilor, targetState, resourcesSpent, reValidateTarget) =>
            {
                float chance = _chance.Original(self, mission, councilor, targetState, resourcesSpent, reValidateTarget);
                // Only the player's councilors, and the result stays a valid chance.
                return _bonus != 0f && Game.IsPlayer(councilor) ? Math.Max(0f, Math.Min(1f, chance + _bonus)) : chance;
            }, out _chance);
        }

        /// <summary>
        /// One call to each library facade, next to "using PavonisInteractive.TerraInvicta; using UnityEngine;": the
        /// SDK build proves that the names Actions, GameEvents, Content, UI, Query and Features need no prefix in a mod.
        /// Never called; delete it in your own mod.
        /// </summary>
        private static void LibraryExamples(ModContext mod)
        {
            if (Actions.Time.IsPaused) mod.Log.Info("paused");
            GameEvents.NewYear += e => mod.Log.Info($"year {e.Year}");
            bool affluent = Content.Exists<TITraitTemplate>("Affluent");
            bool typing = UI.Input.IsTyping;
            TIFactionState player = Query.Player;
            mod.Log.Info($"{Features.IsAvailable("Actions.Time.Pause")} {affluent} {typing} {player?.displayName} {Time.frameCount}");
        }
    }
}
