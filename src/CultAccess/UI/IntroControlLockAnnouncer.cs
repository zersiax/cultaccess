using System;
using System.Collections;
using CultAccess.Speech;
using HarmonyLib;
using UnityEngine;

namespace CultAccess.UI
{
    /// <summary>
    /// Explains the long intentional control lock after the opening death-scene dialogue.
    ///
    /// <c>IntroRoomPlayerReturns.PlayRoutine</c> puts the replacement player in
    /// <c>CustomAnimation</c>, then waits 0.5 + 3 + 1.5 + 2.5 seconds while the Lamb revives
    /// and receives the sword. There is no tutorial card or focused control to expose through
    /// the generic UI reader, so without these two boundaries the sequence sounds like input
    /// has stopped working in the first combat room.
    /// </summary>
    [HarmonyPatch(typeof(IntroRoomPlayerReturns), "PlayRoutine")]
    internal static class IntroControlLockAnnouncer
    {
        [HarmonyPostfix]
        private static void WrapRoutine(ref IEnumerator __result)
        {
            if (__result != null) __result = AnnounceControlBoundaries(__result);
        }

        private static IEnumerator AnnounceControlBoundaries(IEnumerator original)
        {
            var sawLockedState = false;
            var restoredAnnounced = false;
            PlayerFarming sequencePlayer = null;

            Plugin.Log.LogInfo(
                "[scripted control lock] phase=start sequence=IntroRoomPlayerReturns " +
                "expectedDuration=7.5s");
            if (Plugin.SpeechEnabled.Value)
            {
                Speaker.Say(
                    "Rebirth cutscene. Controls are locked for about eight seconds. " +
                    "No input is required.",
                    SpeechPriority.Now);
            }

            try
            {
                while (original.MoveNext())
                {
                    if (sequencePlayer == null) sequencePlayer = ResolveSequencePlayer();
                    var locked = ControlsLocked(sequencePlayer, out var state);
                    if (locked) sawLockedState = true;
                    else if (sawLockedState && !restoredAnnounced)
                    {
                        AnnounceRestored(state);
                        restoredAnnounced = true;
                    }

                    yield return original.Current;
                }
            }
            finally
            {
                (original as IDisposable)?.Dispose();
            }

            // Defensive final observation for an implementation that removes its last yield
            // after restoring control. The current game yields another half second, but the
            // accessibility boundary should survive that harmless sequencing change.
            if (!restoredAnnounced && sawLockedState &&
                !ControlsLocked(sequencePlayer, out var finalState))
                AnnounceRestored(finalState);
        }

        private static PlayerFarming ResolveSequencePlayer()
        {
            // IntroRoomPlayerReturns destroys the old singleton and creates its replacement
            // in the same frame. PlayerFarming.Instance can briefly still name the old object
            // (or be null when its deferred OnDestroy runs), while BiomeGenerator.Player is
            // assigned directly to the replacement before the coroutine's first yield.
            var generator = MMBiomeGeneration.BiomeGenerator.Instance;
            var playerObject = generator == null ? null : generator.Player;
            if (playerObject != null)
            {
                var generatedPlayer = playerObject.GetComponent<PlayerFarming>();
                if (generatedPlayer != null) return generatedPlayer;
            }

            var tagged = GameObject.FindWithTag("Player");
            return tagged == null ? PlayerFarming.Instance : tagged.GetComponent<PlayerFarming>();
        }

        private static bool ControlsLocked(PlayerFarming player, out string stateName)
        {
            var state = player == null ? null : player.state ?? player.GetComponent<StateMachine>();
            stateName = state == null ? "none" : state.CURRENT_STATE.ToString();

            if (player == null || state == null) return true;
            return player.GoToAndStopping ||
                   state.CURRENT_STATE == StateMachine.State.CustomAnimation ||
                   state.CURRENT_STATE == StateMachine.State.InActive;
        }

        private static void AnnounceRestored(string state)
        {
            Plugin.Log.LogInfo(
                $"[scripted control lock] phase=end sequence=IntroRoomPlayerReturns " +
                $"playerState={state}");
            if (Plugin.SpeechEnabled.Value)
                Speaker.Say("Controls restored. Combat is active.", SpeechPriority.Now);
        }
    }
}
