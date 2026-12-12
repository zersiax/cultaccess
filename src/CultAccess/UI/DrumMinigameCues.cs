using System;
using System.Collections.Generic;
using CultAccess.Audio;
using CultAccess.Speech;
using HarmonyLib;
using UnityEngine;

namespace CultAccess.UI
{
    /// <summary>
    /// One cue per drum note, panned and pitched by which of the three drums it belongs to.
    ///
    /// The drum circle is the only rhythm game in the mod's reach, and it is the one place
    /// where a spoken word is categorically the wrong instrument: notes arrive every 0.43
    /// seconds and speech cannot keep up with that, let alone be finished in time to act on.
    /// A cue can.
    ///
    /// **What the cue has to carry is which drum, and when.** Both are only on screen: three
    /// lanes of falling markers, each showing the button for its lane. So the lane is encoded
    /// twice over — as stereo pan, which is the natural reading of three drums laid out left to
    /// right, and as pitch, which survives a listener whose output is not stereo. This project
    /// already warns about that case at startup, so encoding a direction in pan alone would be
    /// building on a thing it knows can be false.
    ///
    /// **The moment is the note becoming hittable**, not its spawn. `UIDrumMinigameTarget.Ready`
    /// turns true at three quarters of the fall and `Failed` at the end, so the window is a
    /// quarter of `fallDuration` — 0.475 seconds at the stock 1.9. That is wide enough to react
    /// to and, at 0.43 seconds between notes, a lead cue would land inside the previous note's
    /// window and be read as that one. One cue, on the beat.
    ///
    /// Nothing is announced during play. The result is, once, when the melody ends.
    /// </summary>
    [HarmonyPatch]
    internal static class DrumMinigameCues
    {
        /// <summary>
        /// Left, middle, right. Wide enough to separate cleanly on headphones without putting
        /// a note fully in one ear, which stops sounding like a position and starts sounding
        /// like a fault.
        /// </summary>
        private static readonly float[] LanePan = { -0.75f, 0f, 0.75f };

        /// <summary>
        /// Roughly a major third apart either side of centre. Three steps is what a listener
        /// can name without a reference tone; the beacon already uses three for the same
        /// reason, and reusing that spacing means the ear has met it before.
        /// </summary>
        private static readonly float[] LanePitch = { 0.79f, 1f, 1.26f };

        /// <summary>
        /// Targets already cued, so a note is announced on the frame it becomes hittable and
        /// not on every frame it stays hittable.
        /// </summary>
        private static readonly HashSet<UIDrumMinigameTarget> Cued =
            new HashSet<UIDrumMinigameTarget>();

        private static bool _reportedFailure;
        private static int _notesCued;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIDrumMinigameTarget), "Update")]
        private static void AfterTargetUpdate(UIDrumMinigameTarget __instance)
        {
            if (__instance == null || !Plugin.SpeechEnabled.Value) return;

            try
            {
                // A note that already expired must not fire late; the game has scored it.
                if (__instance.Failed)
                {
                    Cued.Remove(__instance);
                    return;
                }

                if (!__instance.Ready) return;
                if (!Cued.Add(__instance)) return;

                var lane = Mathf.Clamp(__instance.Lane, 0, LanePan.Length - 1);
                CuePlayer.PlayDirect(CueId.TimingChirp, LanePan[lane], LanePitch[lane]);

                // Once per melody rather than per note: the cadence is the point and a line
                // per note would bury the rest of the log.
                if (_notesCued++ == 0)
                    Plugin.Log.LogInfo(
                        $"[drum] first note cued lane={lane} pan={LanePan[lane]:0.00} " +
                        $"pitch={LanePitch[lane]:0.00}");
            }
            catch (Exception e)
            {
                if (!_reportedFailure)
                {
                    _reportedFailure = true;
                    Plugin.Log.LogWarning($"Could not cue a drum note: {e.Message}");
                }
            }
        }

        /// <summary>
        /// How it went, once, after the last note. The game shows this as a filling sin bar and
        /// as the faces of the followers around the drum, neither of which survives into sound,
        /// and by then there is no timing left to protect.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIDrumMinigameOverlayController), "Close")]
        private static void AfterClose(UIDrumMinigameOverlayController __instance)
        {
            var notes = _notesCued;
            Cued.Clear();
            _notesCued = 0;

            if (__instance == null || !Plugin.SpeechEnabled.Value) return;
            if (!Plugin.AnnounceSermonResult.Value) return;

            try
            {
                var progress = Mathf.Clamp01(__instance.SinProgress);
                var text = Localization.Strings.Format(
                    "drum.result", Mathf.RoundToInt(progress * 100f), Mood(__instance.HappinessLevel));

                Plugin.Log.LogInfo(
                    $"[drum] finished notes={notes} progress={progress:0.###} " +
                    $"happiness={__instance.HappinessLevel} spoken=\"{text}\"");
                Speaker.Say(text, SpeechPriority.Queued);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not read the drum result: {e.Message}");
            }
        }

        internal static void Shutdown()
        {
            Cued.Clear();
            _notesCued = 0;
        }

        /// <summary>
        /// The same bands the game uses to pick a follower's face, so what is said matches what
        /// a sighted player is looking at rather than being a second opinion on it.
        /// </summary>
        private static string Mood(int happiness)
        {
            if (happiness > 5) return Localization.Strings.Get("drum.mood_enlightened");
            if (happiness >= 2) return Localization.Strings.Get("drum.mood_happy");
            if (happiness > -2) return Localization.Strings.Get("drum.mood_normal");
            if (happiness > -5) return Localization.Strings.Get("drum.mood_unhappy");
            return Localization.Strings.Get("drum.mood_angry");
        }
    }
}
