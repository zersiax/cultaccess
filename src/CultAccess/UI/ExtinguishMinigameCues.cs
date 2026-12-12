using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using CultAccess.Audio;
using CultAccess.Speech;
using HarmonyLib;

namespace CultAccess.UI
{
    /// <summary>
    /// Reads out the button sequence for the fire-extinguishing minigame, and chirps when the
    /// cursor reaches each prompt.
    ///
    /// This is the least accessible thing in the game and it is not close. A cursor travels a
    /// fixed path past up to four points; at each one a **randomly chosen** button appears as an
    /// icon, and the player must press that exact button as the cursor passes. Pressing anything
    /// else fails instantly. Letting the cursor go by fails instantly. Both the *which* and the
    /// *when* exist only as pictures, and there is no sound on either success or failure — the
    /// game says nothing at all, in either direction.
    ///
    /// So the cue is split the way the information is:
    ///
    /// - **The whole sequence is spoken once, when the run begins.** The prompts are rolled in
    ///   `Configure` and never change afterwards, so they can be learned before the cursor moves
    ///   rather than read out under time pressure. Naming a button at the moment it is needed
    ///   would arrive after the window has closed.
    /// - **A chirp marks each arrival.** By then the player already knows which button is next,
    ///   so all that is missing is the moment, and a chirp carries a moment far better than a
    ///   word does.
    /// - **Failure is spoken**, because the game does not even do that much: `PromptFail` turns
    ///   a rectangle red and stops. Without this the run simply ends and the player is left to
    ///   infer why.
    ///
    /// Button names come from `BindingDump.KeyboardBindingsForAction`, which reads Rewired's own
    /// live map — so a rebound key is named as the player has it, not as the default.
    /// </summary>
    [HarmonyPatch]
    internal static class ExtinguishMinigameCues
    {
        private static readonly AccessTools.FieldRef<UIExtinguishMiniGameOverlay, object>
            TargetsRef = TargetsField();

        private static Type _targetType;
        private static System.Reflection.FieldInfo _promptField;
        private static Func<object, bool> _activatedGetter;
        private static Func<object, bool> _succeededGetter;

        /// <summary>Which targets have already been chirped, by index, for the current run.</summary>
        private static readonly HashSet<int> Announced = new HashSet<int>();

        private static bool _reportedFailure;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIExtinguishMiniGameOverlay), "Begin")]
        private static void AfterBegin(UIExtinguishMiniGameOverlay __instance)
        {
            Announced.Clear();
            if (__instance == null || !Plugin.SpeechEnabled.Value) return;

            try
            {
                var targets = ReadTargets(__instance);
                if (targets == null || targets.Count == 0) return;

                var names = new List<string>(targets.Count);
                foreach (var target in targets)
                {
                    var prompt = _promptField?.GetValue(target) as MMTools.MMControlPrompt;
                    names.Add(ButtonName(prompt == null ? -1 : prompt.Action));
                }

                var spoken = Localization.Strings.Format(
                    names.Count == 1 ? "extinguish.sequence_one" : "extinguish.sequence",
                    names.Count, Join(names));

                Plugin.Log.LogInfo($"[extinguish] prompts={names.Count} sequence=\"{Join(names)}\"");
                Speaker.Say(spoken, SpeechPriority.Now);
            }
            catch (Exception e)
            {
                Report(e);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIExtinguishMiniGameOverlay), "Update")]
        private static void AfterUpdate(UIExtinguishMiniGameOverlay __instance)
        {
            if (__instance == null || !Plugin.SpeechEnabled.Value) return;

            try
            {
                var targets = ReadTargets(__instance);
                if (targets == null) return;

                for (var i = 0; i < targets.Count; i++)
                {
                    var target = targets[i];
                    if (target == null) continue;
                    if (_activatedGetter == null || !_activatedGetter(target)) continue;
                    if (_succeededGetter != null && _succeededGetter(target)) continue;
                    if (!Announced.Add(i)) continue;

                    // The cursor is on this prompt now. The player already knows which button
                    // it wants; this is the moment, and nothing else.
                    TimingCue.Play();
                    Plugin.Log.LogInfo($"[extinguish] arrived index={i}");
                }
            }
            catch (Exception e)
            {
                Report(e);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIExtinguishMiniGameOverlay), "PromptFail")]
        private static void AfterFail()
        {
            if (!Plugin.SpeechEnabled.Value) return;

            Plugin.Log.LogInfo("[extinguish] failed");
            Speaker.Say(Localization.Strings.Get("extinguish.failed"), SpeechPriority.Now);
        }

        internal static void Shutdown() => Announced.Clear();

        private static IList ReadTargets(UIExtinguishMiniGameOverlay overlay)
        {
            if (TargetsRef == null) return null;

            var targets = TargetsRef(overlay) as IList;
            if (targets == null || targets.Count == 0) return targets;

            // The element type is a private nested class, so its accessors are resolved from
            // the first live instance rather than named up front.
            if (_targetType == null)
            {
                var first = targets[0];
                if (first == null) return targets;

                _targetType = first.GetType();
                _promptField = AccessTools.Field(_targetType, "ControlPrompt");
                _activatedGetter = BoolGetter("Activated");
                _succeededGetter = BoolGetter("Succeeded");
            }

            return targets;
        }

        private static Func<object, bool> BoolGetter(string property)
        {
            try
            {
                var getter = AccessTools.PropertyGetter(_targetType, property);
                if (getter == null) return null;

                return instance => (bool)getter.Invoke(instance, null);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[extinguish] could not bind {property}: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// What the player would actually press, read from Rewired's live map rather than from
        /// the action number, so a rebound control is named correctly.
        /// </summary>
        private static string ButtonName(int action)
        {
            if (action < 0) return Localization.Strings.Get("extinguish.unknown_button");

            var bound = Diagnostics.BindingDump.KeyboardBindingsForAction(action);
            return string.IsNullOrEmpty(bound)
                ? Localization.Strings.Format("extinguish.action_number", action)
                : bound;
        }

        private static string Join(List<string> names)
        {
            var builder = new StringBuilder();
            for (var i = 0; i < names.Count; i++)
            {
                if (i > 0) builder.Append(i == names.Count - 1 ? ", then " : ", ");
                builder.Append(names[i]);
            }

            return builder.ToString();
        }

        private static AccessTools.FieldRef<UIExtinguishMiniGameOverlay, object> TargetsField()
        {
            try
            {
                return AccessTools.FieldRefAccess<UIExtinguishMiniGameOverlay, object>("targets");
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[extinguish] targets field not found: {e.Message}");
                return null;
            }
        }

        private static void Report(Exception e)
        {
            if (_reportedFailure) return;

            _reportedFailure = true;
            Plugin.Log.LogWarning($"Could not read the extinguish minigame: {e.Message}");
        }
    }
}
