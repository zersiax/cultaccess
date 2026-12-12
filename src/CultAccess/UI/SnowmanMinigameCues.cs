using System;
using System.Collections.Generic;
using CultAccess.Audio;
using HarmonyLib;
using UnityEngine;

namespace CultAccess.UI
{
    /// <summary>
    /// A tone while the snowball indicator is lined up with the snowball below it.
    ///
    /// This one looks like the cooking minigame and is not. There is **no fixed safe zone**:
    /// the indicator sweeps back and forth, and each snowball has to land within
    /// <c>perfectShotError</c> of the *previous* one. The target therefore moves every drop and
    /// is wherever the player's own last throw happened to land, so a window read once at the
    /// start of the round would be wrong from the second snowball onward.
    ///
    /// Three consequences, all of them in the code below:
    ///
    /// - **The first snowball has no target at all.** Anywhere is a legal opening, so cueing
    ///   one spot would invent a requirement the game does not have. It stays silent.
    /// - **The tone marks "perfect", not "legal".** A drop is a failure once the gap reaches
    ///   <c>snowballSizeY - 20</c>, which is a much wider band than the perfect one, but
    ///   stacking wide is how the tower falls two snowballs later. Aiming at the tone is the
    ///   right advice, and it matches the cooking vocabulary the player already knows.
    /// - **Nothing is cued while the snowball is falling.** <c>isSnowballSequencePlaying</c> is
    ///   the game's own "not aiming right now", and a tone during the fall would invite a press
    ///   the game ignores.
    ///
    /// Observation only: no input method is called and nothing is thrown on the player's behalf.
    /// </summary>
    [HarmonyPatch]
    internal static class SnowmanMinigameCues
    {
        private static readonly AccessTools.FieldRef<UIBuildSnowmanMinigameOverlayController, List<float>>
            DroppedRef = Field<List<float>>("snowballPositionXList");

        private static readonly AccessTools.FieldRef<UIBuildSnowmanMinigameOverlayController, Transform>
            IndicatorRef = Field<Transform>("snowballIndicator");

        private static readonly AccessTools.FieldRef<UIBuildSnowmanMinigameOverlayController, float>
            PerfectErrorRef = Field<float>("perfectShotError");

        private static readonly AccessTools.FieldRef<UIBuildSnowmanMinigameOverlayController, bool>
            SequencePlayingRef = Field<bool>("isSnowballSequencePlaying");

        private static readonly AccessTools.FieldRef<UIBuildSnowmanMinigameOverlayController, bool>
            CanDropRef = Field<bool>("canDrop");

        private static readonly Dictionary<UIBuildSnowmanMinigameOverlayController, bool>
            Aligned = new Dictionary<UIBuildSnowmanMinigameOverlayController, bool>();

        private static bool _reportedFailure;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIBuildSnowmanMinigameOverlayController), "Update")]
        private static void AfterUpdate(UIBuildSnowmanMinigameOverlayController __instance)
        {
            if (__instance == null) return;

            if (!Plugin.SpeechEnabled.Value)
            {
                Silence(__instance);
                return;
            }

            try
            {
                if (SequencePlayingRef == null || DroppedRef == null ||
                    IndicatorRef == null || PerfectErrorRef == null || CanDropRef == null)
                    return;

                // Mid-throw, or the drop is still on its half-second cooldown: there is no
                // press to time, so there is nothing to say.
                if (SequencePlayingRef(__instance) || !CanDropRef(__instance))
                {
                    Silence(__instance);
                    return;
                }

                var dropped = DroppedRef(__instance);
                var indicator = IndicatorRef(__instance);
                if (dropped == null || indicator == null)
                {
                    Silence(__instance);
                    return;
                }

                // The opening throw is unconstrained. Silence here is the honest answer rather
                // than an omission.
                if (dropped.Count == 0)
                {
                    Silence(__instance);
                    return;
                }

                var target = dropped[dropped.Count - 1];
                var offset = Mathf.Abs(indicator.localPosition.x - target);
                var aligned = offset <= PerfectErrorRef(__instance);

                Aligned.TryGetValue(__instance, out var was);
                Aligned[__instance] = aligned;

                if (aligned && !was)
                {
                    TimingTone.Start();
                    Plugin.Log.LogInfo(
                        $"[snowman] aligned snowball={dropped.Count + 1} " +
                        $"offset={offset:0.#} tolerance={PerfectErrorRef(__instance):0.#}");
                }
                else if (!aligned && was)
                {
                    TimingTone.Stop();
                }
            }
            catch (Exception e)
            {
                if (!_reportedFailure)
                {
                    _reportedFailure = true;
                    Plugin.Log.LogWarning($"Could not read the snowman minigame: {e.Message}");
                }

                Silence(__instance);
            }
        }

        /// <summary>
        /// Stop the tone when the minigame closes.
        ///
        /// **Not <c>OnDisable</c>, and the reason cost a whole session.** This class is a
        /// <c>UIMenuBase</c>, and <c>OnDisable</c> is declared on that base rather than here —
        /// so a patch naming it on this type is an undefined target. Harmony raised that during
        /// <c>PatchAll</c>, aborted it, and every patch class after this one was never applied:
        /// autowalk's input patch among them, which is why autowalk engaged six times on
        /// 2026-09-28 and moved the Lamb not one centimetre. Principle 9 describes exactly this.
        /// <c>OnHideCompleted</c> is overridden here, so it is declared on this type, and it is
        /// the moment the minigame is actually gone.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIBuildSnowmanMinigameOverlayController), "OnHideCompleted")]
        private static void Forget(UIBuildSnowmanMinigameOverlayController __instance)
        {
            TimingTone.Stop();
            if (__instance != null) Aligned.Remove(__instance);
        }

        internal static void Shutdown()
        {
            TimingTone.Stop();
            Aligned.Clear();
        }

        private static void Silence(UIBuildSnowmanMinigameOverlayController controller)
        {
            if (controller != null && Aligned.TryGetValue(controller, out var was) && was)
                TimingTone.Stop();

            if (controller != null) Aligned[controller] = false;
        }

        /// <summary>
        /// A missing field costs this one cue and nothing else. The alternative — a patch on a
        /// target that no longer resolves — aborts <c>PatchAll</c> and silences the whole mod.
        /// </summary>
        private static AccessTools.FieldRef<UIBuildSnowmanMinigameOverlayController, T> Field<T>(
            string name)
        {
            try
            {
                return AccessTools.FieldRefAccess<UIBuildSnowmanMinigameOverlayController, T>(name);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Snowman field {name} could not be bound: {e.Message}");
                return null;
            }
        }
    }
}
