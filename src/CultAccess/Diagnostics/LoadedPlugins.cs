using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using UnityEngine;

namespace CultAccess.Diagnostics
{
    /// <summary>
    /// An inventory of every other BepInEx plugin in the install, and a spoken warning for any
    /// of them that has bound a key this mod also uses.
    ///
    /// Why it exists: a tester reporting "the mod stopped reading the pause menu" is describing
    /// a symptom another plugin can produce as easily as a regression can, and the log had no
    /// way to tell those apart. Every compatibility report starts with "what else is loaded?",
    /// and asking a blind player to enumerate their own plugins folder is a worse answer than
    /// reading it out of the log we already collect.
    ///
    /// **Collisions are detected, not listed.** The first version carried a hardcoded table of
    /// known-bad GUIDs, which was wrong twice over: it only knew what had already bitten
    /// someone, and it compared against defaults rather than what the player had actually
    /// configured. This reads every other plugin's own <c>ConfigFile</c> at runtime, so it
    /// reports the bindings in force in this install, for any mod, including ones written after
    /// this code.
    ///
    /// Measured 2026-09-17: Cult of QoL binds the **arrow keys** to game speed and F5 and F9 to
    /// its own functions, all four of which this mod already uses — none of which was in the
    /// hand-written table, which had only spotted F1.
    /// </summary>
    internal static class LoadedPlugins
    {
        private static bool _logged;

        /// <summary>
        /// Every collision found, kept so the settings menu can read them out on demand.
        /// Startup says only how many there are — see <see cref="Announce"/>.
        /// </summary>
        internal static readonly List<string> Collisions = new List<string>();

        /// <summary>
        /// Extra context for plugins whose collision needs more than the key name to act on.
        /// Not the detector — the detector finds collisions on its own; this only adds a
        /// sentence where the obvious remedy would be the wrong one.
        /// </summary>
        private static readonly Dictionary<string, string> Notes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "com.bepis.bepinex.configurationmanager",
                    "Its window is drawn with IMGUI and has no focusable controls, so a screen " +
                    "reader cannot read it even once the key is free."
                },
            };

        /// <summary>
        /// Runs from the first Update, never from Awake.
        ///
        /// Measured 2026-09-17, and the reason this moved: BepInEx loads plugins in sequence and
        /// each one's Awake runs as it is loaded, so an inventory taken during our own Awake sees
        /// only the plugins that happen to sort before us. That session reported
        /// <c>others=1</c> while the log went on to load two more underneath it. By the first
        /// Update the chainloader has finished and the count is the real one.
        /// </summary>
        internal static void LogInventoryOnce()
        {
            if (_logged) return;
            _logged = true;

            try
            {
                var infos = Chainloader.PluginInfos;
                if (infos == null)
                {
                    Plugin.Log.LogInfo("[plugins] inventory unavailable");
                    return;
                }

                var others = 0;
                var collisions = Collisions;
                collisions.Clear();

                foreach (var pair in infos)
                {
                    var info = pair.Value;
                    var metadata = info?.Metadata;
                    if (metadata == null) continue;
                    if (string.Equals(metadata.GUID, Plugin.Guid, StringComparison.OrdinalIgnoreCase))
                        continue;

                    others++;
                    Plugin.Log.LogInfo(
                        $"[plugins] guid={metadata.GUID} name=\"{metadata.Name}\" " +
                        $"version={metadata.Version}");

                    InspectBindings(info, metadata, collisions);
                }

                Plugin.Log.LogInfo($"[plugins] others={others} collisions={collisions.Count}");
                Announce(collisions);
            }
            catch (Exception e)
            {
                // An inventory that throws must not be able to take the mod down; its whole
                // purpose is to make other failures legible, not to become one.
                Plugin.Log.LogWarning($"[plugins] inventory failed: {e.Message}");
            }
        }

        /// <summary>
        /// Read one plugin's own configuration for key bindings, and record every one that
        /// lands on a key this mod is already listening for.
        /// </summary>
        private static void InspectBindings(
            PluginInfo info, BepInPlugin metadata, ICollection<string> collisions)
        {
            ConfigFile config;
            try
            {
                config = info.Instance?.Config;
            }
            catch (Exception)
            {
                // A plugin that failed to construct has no config to read, and that is its
                // problem rather than ours.
                return;
            }

            if (config == null) return;

            foreach (var entry in config)
            {
                var definition = entry.Key;
                var setting = entry.Value;
                if (setting == null) continue;
                if (!TryReadKey(setting, out var key)) continue;

                Plugin.Log.LogInfo(
                    $"[plugins] binding guid={metadata.GUID} " +
                    $"section=\"{definition.Section}\" key=\"{definition.Key}\" bound={key}");

                var ours = Plugin.KeyBindingName(key);
                if (ours == null) continue;

                // Unbind rather than rebind, and only ever the other mod's side.
                //
                // Left and right driving the game's speed while the player arrows through this
                // mod's own settings menu is not a conflict to be documented, it is a control
                // that cannot be left in place. Unbinding is the smallest thing that fixes it:
                // it is one value, it is written to that mod's own config so it persists and is
                // visible there, and the row it came from is rebindable in Other mods — so the
                // feature is a keypress away rather than lost. Rebinding it to some key of our
                // choosing would be this mod deciding what the player's keyboard is for.
                var unbound = false;
                if (Plugin.UnbindConflictingHotkeys.Value)
                {
                    UI.ForeignConfigPages.WriteKey(setting, UnityEngine.KeyCode.None);
                    unbound = UI.ForeignConfigPages.ReadKey(setting) == UnityEngine.KeyCode.None;
                }

                var note = Notes.TryGetValue(metadata.GUID, out var extra) ? " " + extra : string.Empty;
                collisions.Add(
                    unbound
                        ? $"{metadata.Name}: {definition.Key} was on {key}, which is this mod's " +
                          $"{ours} key. Unbound.{note}"
                        : $"{metadata.Name} uses {key} for {definition.Key}, which is this mod's " +
                          $"{ours} key.{note}");

                Plugin.Log.LogWarning(
                    $"[plugins] collision guid={metadata.GUID} bound={key} " +
                    $"theirs=\"{definition.Key}\" ours=\"{ours}\" unbound={unbound}");
            }
        }

        /// <summary>
        /// Pull a <see cref="KeyCode"/> out of a setting that may be one of two shapes: a bare
        /// KeyCode, or BepInEx's own <c>KeyboardShortcut</c>, which wraps a main key plus
        /// modifiers. Only the main key matters here — a shortcut with modifiers still fires on
        /// the same physical key, and a player who cannot see the screen should be told about
        /// Shift+F5 as readily as F5.
        /// </summary>
        private static bool TryReadKey(ConfigEntryBase setting, out KeyCode key)
        {
            key = KeyCode.None;

            try
            {
                var value = setting.BoxedValue;
                if (value is KeyCode direct)
                {
                    key = direct;
                }
                else if (value is KeyboardShortcut shortcut)
                {
                    key = shortcut.MainKey;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }

            return key != KeyCode.None;
        }

        /// <summary>
        /// Says how many conflicts there are, and nothing else.
        ///
        /// The first version read every conflict out in full at startup. With three mods
        /// installed that was ninety words of warning before the player had pressed anything —
        /// on every single launch, about a situation that does not change between launches. It
        /// sounded like a failure rather than a note, which is the opposite of useful, and it
        /// was the same mistake this project already wrote down as principle 12: a cue that
        /// conveys nothing new is noise however accurate it is.
        ///
        /// The detail is still there, on demand, under Other mods in the settings menu, and in
        /// full in the log. Queued rather than immediate, so it follows the load announcement
        /// that tells the player the mod is alive at all.
        /// </summary>
        private static void Announce(List<string> collisions)
        {
            if (collisions.Count == 0) return;
            if (!Plugin.SpeechEnabled.Value || !Plugin.WarnHotkeyConflicts.Value) return;

            var unbound = Plugin.UnbindConflictingHotkeys.Value;
            var key = collisions.Count == 1
                ? (unbound ? "plugins.unbound_one" : "plugins.conflict_one")
                : (unbound ? "plugins.unbound_many" : "plugins.conflict_many");

            Speech.Speaker.Say(
                Localization.Strings.Format(key, collisions.Count),
                Speech.SpeechPriority.Queued);
        }
    }
}
