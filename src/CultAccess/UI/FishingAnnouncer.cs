using System;
using System.Collections.Generic;
using CultAccess.Audio;
using CultAccess.Diagnostics;
using CultAccess.Localization;
using CultAccess.Speech;
using HarmonyLib;
using UnityEngine;

namespace CultAccess.UI
{
    /// <summary>
    /// Fishing: what phase it is in, and cues for the two parts that are pictures.
    ///
    /// The game runs fishing as a per-player state on <c>Interaction_Fishing</c>: Aiming, then
    /// Charging while Interact is held (cast strength rises and sets the distance), Casting while
    /// the hook flies, Reeling while it sits in the water, Attacking once a fish bites, and
    /// FoundItem on a catch. A fish takes interest when the hook lands within its
    /// <c>hookSplashDistance</c> (3 units), or comes within range while the line is out.
    ///
    /// Two parts are drawn and nothing else:
    /// - **The cast.** Where the hook will land against where the fish are. While Interact is held,
    ///   a steady tone means releasing now lands near a fish: the same "act while you hear it"
    ///   tone as cooking.
    /// - **The needle.** Once a fish bites, holding Interact pushes a needle up and releasing lets
    ///   it fall, and it has to stay inside a zone that wanders. Inside, the steady tone plays;
    ///   outside, a beep repeats, high when the needle is above the zone and low when it is below.
    ///
    /// The game's own Auto Fish setting (Accessibility) casts and keeps the needle in the zone by
    /// itself. With it on there are no cues, only the phases. Every phase is spoken either way,
    /// because the game says none of them in words.
    /// </summary>
    [HarmonyPatch]
    internal static class FishingAnnouncer
    {
        private const int InteractAction = 9;
        private const int CancelFishingAction = 73;

        /// <summary>
        /// The game attracts a fish within this of where the hook lands. The cue uses a little
        /// less, because fish keep moving during the second and a half before the landing counts.
        /// </summary>
        private const float CastMargin = 0.8f;
        private const float DefaultSplashDistance = 3f;
        private const float ReelBeepInterval = 0.2f;
        private const float HighPitch = 1.6f;
        private const float LowPitch = 0.6f;
        private const float NothingNearDelay = 2.5f;

        private static readonly AccessTools.FieldRef<Interaction_Fishing, float[]> CastingStrengthRef =
            AccessTools.FieldRefAccess<Interaction_Fishing, float[]>("castingStrength");
        private static readonly AccessTools.FieldRef<Interaction_Fishing, Vector2> CastDistanceRef =
            AccessTools.FieldRefAccess<Interaction_Fishing, Vector2>("minMaxCastDistance");
        private static readonly AccessTools.FieldRef<Interaction_Fishing, List<Fishable>> FishablesRef =
            AccessTools.FieldRefAccess<Interaction_Fishing, List<Fishable>>("fishables");
        private static readonly AccessTools.FieldRef<Interaction_Fishing, List<UIFishingOverlayController>>
            OverlaysRef =
                AccessTools.FieldRefAccess<Interaction_Fishing, List<UIFishingOverlayController>>(
                    "_fishingOverlayControllerUI");
        private static readonly AccessTools.FieldRef<UIFishingOverlayController, RectTransform> SectionRef =
            AccessTools.FieldRefAccess<UIFishingOverlayController, RectTransform>("targetSection");
        private static readonly AccessTools.FieldRef<UIFishingOverlayController, RectTransform> NeedleRef =
            AccessTools.FieldRefAccess<UIFishingOverlayController, RectTransform>("reelingNeedle");
        private static readonly AccessTools.FieldRef<Fishable, float> SplashDistanceRef =
            AccessTools.FieldRefAccess<Fishable, float>("hookSplashDistance");

        private static readonly Vector3[] SectionCorners = new Vector3[4];
        private static readonly Vector3[] NeedleCorners = new Vector3[4];

        private static Interaction_Fishing _active;
        private static StateMachine.State _last = StateMachine.State.Idle;
        private static float _enteredAt;
        private static bool _chaseSpoken;
        private static bool _nothingNearSpoken;
        private static bool _slipSpoken;
        private static bool _toneOn;
        private static float _nextBeepAt;
        private static bool _reportedFailure;
        private static bool _endSpoken;

        /// <summary>
        /// The end of a cast that caught nothing, at the moment it happens. The game stays in its
        /// previous state for another 2.3 seconds after an escape while the Lamb stamps its feet,
        /// so the state change is late. The second argument says which ending it is: true when
        /// the fish escaped (the angry animation), false when the line came back empty.
        /// Positional, because the game's parameter name is misspelt.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(Interaction_Fishing), "NoCatch")]
        private static void AfterNoCatch(Interaction_Fishing __instance, int __0, bool __1)
        {
            if (__instance != _active || __0 != PlayerIndex()) return;

            StopTone();
            _endSpoken = true;
            Plugin.Log.LogInfo($"[fishing] no catch escaped={__1}");
            Say(Strings.Get(__1 ? "fishing.got_away" : "fishing.reeled_in"));
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Interaction_Fishing), "Update")]
        private static void AfterUpdate(Interaction_Fishing __instance)
        {
            if (__instance == null) return;
            if (_active != null && _active != __instance) return;

            try
            {
                Observe(__instance);
            }
            catch (Exception e)
            {
                StopTone();
                if (_reportedFailure) return;
                _reportedFailure = true;
                Plugin.Log.LogWarning($"[fishing] could not read the fishing state: {e.Message}");
            }
        }

        private static void Observe(Interaction_Fishing fishing)
        {
            var index = PlayerIndex();
            var states = fishing.States;
            if (states == null || index < 0 || index >= states.Length) return;

            var state = states[index];
            if (_active == null)
            {
                if (state == StateMachine.State.Idle) return;
                _active = fishing;
                _last = StateMachine.State.Idle;
            }

            if (state != _last)
            {
                Transition(fishing, index, _last, state);
                _last = state;
                _enteredAt = Time.unscaledTime;
            }

            if (state == StateMachine.State.Idle)
            {
                StopTone();
                _active = null;
                return;
            }

            // Paused: the state is frozen but this still runs every frame, and a tone or a beep
            // under the pause menu would be the fishing reaching through it.
            if (!Plugin.SpeechEnabled.Value || AutoFish || Time.timeScale <= 0f)
            {
                StopTone();
                return;
            }

            switch (state)
            {
                case StateMachine.State.Charging:
                    SetTone(CastLandsNearFish(fishing, index));
                    break;
                case StateMachine.State.Attacking:
                    DriveReel(fishing, index);
                    break;
                case StateMachine.State.Reeling:
                    StopTone();
                    WatchForInterest(fishing);
                    break;
                default:
                    StopTone();
                    break;
            }
        }

        private static void Transition(
            Interaction_Fishing fishing, int index, StateMachine.State from, StateMachine.State to)
        {
            Plugin.Log.LogInfo($"[fishing] {from} -> {to} auto={AutoFish}");
            StopTone();

            switch (to)
            {
                case StateMachine.State.Aiming:
                case StateMachine.State.Charging when from == StateMachine.State.Idle:
                    _chaseSpoken = _nothingNearSpoken = _slipSpoken = _endSpoken = false;
                    Say(AutoFish
                        ? Strings.Format("fishing.start_auto", Key(CancelFishingAction, "Cancel"))
                        : Strings.Format(
                            "fishing.start", FishCount(fishing), Key(InteractAction, "Interact"),
                            Key(CancelFishingAction, "Cancel")));
                    return;

                case StateMachine.State.Reeling:
                    _chaseSpoken = _nothingNearSpoken = false;
                    Say(Strings.Get("fishing.line_in"));
                    return;

                case StateMachine.State.Attacking:
                    _slipSpoken = false;
                    Say(AutoFish
                        ? Strings.Get("fishing.fish_on_auto")
                        : Strings.Format("fishing.fish_on", Key(InteractAction, "Interact")));
                    return;

                case StateMachine.State.FoundItem:
                    Say(Strings.Format("fishing.caught", CaughtName(fishing, index)));
                    return;

                case StateMachine.State.Idle:
                    // An escape or an empty line was already said by NoCatch, and a catch by
                    // FoundItem. Anything else reaching idle is the stop key.
                    var ended = _endSpoken;
                    _endSpoken = false;
                    if (!ended && from != StateMachine.State.FoundItem)
                        Say(Strings.Get("fishing.stopped"));
                    return;
            }
        }

        /// <summary>
        /// Where the game will put the hook, worked out the way <c>CastLineIE</c> does: from the
        /// rod bone at the player's x, away from the spot's lock position along whichever axis
        /// the player stands furthest out on, at a distance set by the cast strength.
        /// </summary>
        private static bool CastLandsNearFish(Interaction_Fishing fishing, int index)
        {
            var player = PlayerFarming.players[index];
            if (player == null || player.FishingLineBone == null || fishing.LockPosition == null)
                return false;

            var strength = CastingStrengthRef(fishing)[index];
            var range = CastDistanceRef(fishing);
            var from = new Vector3(
                player.transform.position.x, player.FishingLineBone.transform.position.y, 0f);
            var landing = from + CastDirection(player.transform.position, fishing.LockPosition.position) *
                          Mathf.Lerp(range.x, range.y, strength);

            foreach (var fish in FishablesRef(fishing))
            {
                if (fish == null || !fish.gameObject.activeInHierarchy) continue;

                var reach = SplashDistance(fish) * CastMargin;
                var offset = (Vector2)(fish.transform.position - landing);
                if (offset.sqrMagnitude <= reach * reach) return true;
            }

            return false;
        }

        private static Vector3 CastDirection(Vector3 player, Vector3 lockPosition)
        {
            var delta = player - lockPosition;
            var left = Vector3.Dot(Vector3.left, delta);
            var right = Vector3.Dot(Vector3.right, delta);
            var up = Vector3.Dot(Vector3.up, delta);
            var down = Vector3.Dot(Vector3.down, delta);
            var best = Mathf.Max(Mathf.Max(left, right), Mathf.Max(up, down));

            if (best == left) return Vector3.right;
            if (best == right) return Vector3.left;
            if (best == up) return Vector3.down;
            return Vector3.up;
        }

        private static float SplashDistance(Fishable fish)
        {
            try
            {
                var value = SplashDistanceRef(fish);
                return value > 0f ? value : DefaultSplashDistance;
            }
            catch (Exception)
            {
                return DefaultSplashDistance;
            }
        }

        /// <summary>The game's own needle test, read without its side effect on the bar.</summary>
        private static void DriveReel(Interaction_Fishing fishing, int index)
        {
            var overlays = OverlaysRef(fishing);
            var overlay = overlays != null && index < overlays.Count ? overlays[index] : null;
            if (overlay == null)
            {
                StopTone();
                return;
            }

            var section = SectionRef(overlay);
            var needle = NeedleRef(overlay);
            if (section == null || needle == null)
            {
                StopTone();
                return;
            }

            section.GetWorldCorners(SectionCorners);
            needle.GetWorldCorners(NeedleCorners);
            var bottom = SectionCorners[0].y;
            var top = SectionCorners[1].y;
            var needleBottom = NeedleCorners[0].y;
            var needleTop = NeedleCorners[1].y;

            var inside = (needleBottom > bottom && needleTop < top) ||
                         (needleBottom <= top && needleTop >= bottom) ||
                         (needleTop >= bottom && needleTop <= top);
            SetTone(inside);

            if (!inside && Time.unscaledTime >= _nextBeepAt)
            {
                _nextBeepAt = Time.unscaledTime + ReelBeepInterval;
                CuePlayer.PlayDirect(CueId.TimingChirp, 0f, needleBottom > top ? HighPitch : LowPitch);
            }

            var reeled = fishing.ReeledAmount[index];
            if (reeled < 0.25f && !_slipSpoken)
            {
                _slipSpoken = true;
                Say(Strings.Get("fishing.slipping"));
            }
            else if (reeled > 0.5f)
            {
                _slipSpoken = false;
            }
        }

        private static void WatchForInterest(Interaction_Fishing fishing)
        {
            if (fishing.FishChasing)
            {
                if (_chaseSpoken) return;
                _chaseSpoken = true;
                Say(Strings.Get("fishing.fish_coming"));
                return;
            }

            // The game drops the chase when the hook moves too far from the fish
            // (Fishable.fishInterestMaxDistance). Another fish can still take an interest.
            if (_chaseSpoken)
            {
                _chaseSpoken = false;
                _nothingNearSpoken = true;
                Say(Strings.Get("fishing.lost_interest"));
                return;
            }

            if (_nothingNearSpoken) return;
            if (Time.unscaledTime - _enteredAt < NothingNearDelay) return;

            _nothingNearSpoken = true;
            Say(Strings.Format("fishing.nothing_near", Key(InteractAction, "Interact")));
        }

        private static string CaughtName(Interaction_Fishing fishing, int index)
        {
            try
            {
                var fish = fishing.currentFish != null && index < fishing.currentFish.Length
                    ? fishing.currentFish[index]
                    : null;
                if (fish != null) return GameNames.Item(fish.ItemType);
            }
            catch (Exception)
            {
                // The name is a nicety; the catch is still announced.
            }

            return Strings.Get("fishing.a_fish");
        }

        private static int FishCount(Interaction_Fishing fishing)
        {
            var count = 0;
            foreach (var fish in FishablesRef(fishing))
                if (fish != null && fish.gameObject.activeInHierarchy) count++;
            return count;
        }

        private static int PlayerIndex()
        {
            var players = PlayerFarming.players;
            if (players == null || players.Count == 0) return -1;

            var index = PlayerFarming.Instance == null ? 0 : players.IndexOf(PlayerFarming.Instance);
            return index < 0 ? 0 : index;
        }

        private static bool AutoFish
        {
            get
            {
                try
                {
                    return SettingsManager.Settings.Accessibility.AutoFish;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        private static void SetTone(bool on)
        {
            if (on && !_toneOn) TimingTone.Start();
            else if (!on && _toneOn) TimingTone.Stop();
            _toneOn = on;
        }

        private static void StopTone() => SetTone(false);

        private static void Say(string text)
        {
            if (!Plugin.SpeechEnabled.Value || string.IsNullOrEmpty(text)) return;
            Speaker.Say(text, SpeechPriority.Now);
        }

        private static string Key(int action, string fallback)
        {
            var key = BindingDump.KeyboardBindingsForAction(action);
            return key.Length > 0 ? key : fallback;
        }

        /// <summary>A spot destroyed mid-catch (a scene change) must not leave the tone running.</summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(Interaction_Fishing), "OnDestroy")]
        private static void AfterDestroy(Interaction_Fishing __instance)
        {
            if (__instance == _active || _active == null) Reset();
        }

        internal static void Reset()
        {
            StopTone();
            _active = null;
            _last = StateMachine.State.Idle;
        }
    }
}
