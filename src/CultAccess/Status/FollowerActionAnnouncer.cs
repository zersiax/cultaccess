using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using CultAccess.Navigation;
using CultAccess.Speech;
using CultAccess.Util;
using HarmonyLib;
using UnityEngine;

namespace CultAccess.Status
{
    /// <summary>
    /// Says what nearby followers are visibly doing, where the game shows it only as an
    /// animation. Which animations count is <see cref="FollowerActionText"/>'s list; this class
    /// decides when and whether to say them.
    ///
    /// Every follower body animation goes through <c>Follower.SetBodyAnimation</c>, so one
    /// postfix sees them all, with the follower and the task that started it. Noise is held
    /// down four ways: a range the player sets; one line for a crowd doing the same thing
    /// (a ritual sets many off in the same second); a follower is not described again for
    /// a while, either for the same action or right after another line about them; and
    /// nothing in the first seconds after a scene loads, when every follower resumes what
    /// they were doing.
    ///
    /// Relationship changes are said from <c>FollowerTask_Chat.OnChangeRelationship</c>,
    /// because the bubble the game shows for them is only an icon.
    /// </summary>
    [HarmonyPatch]
    internal static class FollowerActionAnnouncer
    {
        internal const float MinimumRange = 2f;
        internal const float MaximumRange = 40f;

        private const float GroupSeconds = 1f;
        private const float RepeatSeconds = 60f;
        private const float FollowerQuietSeconds = 8f;
        private const float SettleSeconds = 3f;

        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<float> Range;

        private sealed class Pending
        {
            public FollowerAction Action;
            public string Task;
            public string FirstName;
            public readonly HashSet<int> Followers = new HashSet<int>();
            public float Due;
        }

        private static readonly Dictionary<string, Pending> Waiting = new Dictionary<string, Pending>();
        private static readonly Dictionary<string, float> LastAction = new Dictionary<string, float>();
        private static readonly Dictionary<int, float> LastFollower = new Dictionary<int, float>();
        private static readonly HashSet<string> Seen = new HashSet<string>();
        private static readonly List<string> Flushing = new List<string>();
        private static bool _subscribed;
        private static bool _warned;

        internal static void Bind(ConfigFile config)
        {
            Enabled = config.Bind("Speech", "DescribeFollowerActions", true,
                "Say what nearby followers are visibly doing when the game only shows it as an " +
                "animation: vomiting, stuck in poop, wrecking a building, sneaking around, and " +
                "how they react to bodies, poop and the like. Work, sleep, meals and rituals " +
                "are left out.");
            Range = config.Bind("Speech", "FollowerActionRange", 10f,
                "How close a follower must be, in metres, for their actions to be described.");
        }

        internal static void Initialize()
        {
            if (_subscribed) return;

            try
            {
                FollowerTask_Chat.OnChangeRelationship += HandleRelationship;
                _subscribed = true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[follower action] could not subscribe to relationships: {e.Message}");
            }
        }

        internal static void Shutdown()
        {
            if (_subscribed) FollowerTask_Chat.OnChangeRelationship -= HandleRelationship;
            _subscribed = false;
            Waiting.Clear();
            LastAction.Clear();
            LastFollower.Clear();
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Follower), nameof(Follower.SetBodyAnimation))]
        private static void AfterSetBodyAnimation(Follower __instance, string animName)
        {
            try
            {
                Observe(__instance, animName);
            }
            catch (Exception e)
            {
                if (_warned) return;
                _warned = true;
                Plugin.Log.LogWarning($"[follower action] could not read an animation: {e.Message}");
            }
        }

        private static void Observe(Follower follower, string animation)
        {
            var brain = follower == null ? null : follower.Brain;
            if (brain?.Info == null || string.IsNullOrEmpty(animation)) return;

            var task = brain.CurrentTask?.GetType().Name ?? "none";
            var action = FollowerActionText.Match(animation, task);
            LogFirstSighting(follower, animation, task, action);

            if (action == null) return;
            if (!Plugin.SpeechEnabled.Value || !Enabled.Value) return;

            var distance = Distance(follower);

            var id = brain.Info.ID;
            var name = RichText.Clean(brain.Info.Name);
            var detail = $"name=\"{name}\" anim={animation} task={task} distance={distance:0.#}";

            if (Time.timeSinceLevelLoad < SettleSeconds)
            {
                Plugin.Log.LogInfo($"[follower action] {detail} suppressed=settling");
                return;
            }

            if (distance < 0f || distance > Range.Value)
            {
                Plugin.Log.LogInfo($"[follower action] {detail} suppressed=out-of-range");
                return;
            }

            var now = Time.unscaledTime;
            var actionKey = $"{id}|{action.Value.Key}";
            if (LastAction.TryGetValue(actionKey, out var said) && now - said < RepeatSeconds)
            {
                Plugin.Log.LogInfo($"[follower action] {detail} suppressed=repeat");
                return;
            }

            if (LastFollower.TryGetValue(id, out var last) && now - last < FollowerQuietSeconds)
            {
                Plugin.Log.LogInfo($"[follower action] {detail} suppressed=just-described");
                return;
            }

            LastAction[actionKey] = now;
            LastFollower[id] = now;

            var groupKey = $"{action.Value.Key}|{FollowerActionText.ContextKey(task)}";
            if (!Waiting.TryGetValue(groupKey, out var pending))
            {
                pending = new Pending
                {
                    Action = action.Value,
                    Task = task,
                    FirstName = name,
                    Due = now + GroupSeconds,
                };
                Waiting[groupKey] = pending;
            }

            pending.Followers.Add(id);
            Plugin.Log.LogInfo($"[follower action] {detail} queued={groupKey}");
        }

        /// <summary>Speaks each gathered line once its grouping window has passed.</summary>
        internal static void Tick()
        {
            if (Waiting.Count == 0) return;

            var now = Time.unscaledTime;
            Flushing.Clear();
            foreach (var pair in Waiting)
                if (pair.Value.Due <= now) Flushing.Add(pair.Key);

            foreach (var key in Flushing)
            {
                var pending = Waiting[key];
                Waiting.Remove(key);
                if (!Plugin.SpeechEnabled.Value || !Enabled.Value) continue;

                var text = FollowerActionText.Line(
                    pending.Action, pending.Task, pending.FirstName, pending.Followers.Count);
                Plugin.Log.LogInfo(
                    $"[follower action] group={key} count={pending.Followers.Count} spoken=\"{text}\"");
                Speaker.Say(text, SpeechPriority.Queued);
            }
        }

        private static void HandleRelationship(
            FollowerInfo first, FollowerInfo second, IDAndRelationship.RelationshipState state)
        {
            try
            {
                if (first == null || second == null) return;
                if (!Plugin.SpeechEnabled.Value || !Enabled.Value) return;

                var distance = Math.Min(
                    Distance(FollowerManager.FindFollowerByID(first.ID)),
                    Distance(FollowerManager.FindFollowerByID(second.ID)));
                var text = FollowerActionText.Relationship(
                    RichText.Clean(first.Name), RichText.Clean(second.Name), state.ToString());
                if (text.Length == 0) return;

                if (distance < 0f || distance > Range.Value)
                {
                    Plugin.Log.LogInfo(
                        $"[follower action] relationship={state} distance={distance:0.#} " +
                        $"suppressed=out-of-range text=\"{text}\"");
                    return;
                }

                Plugin.Log.LogInfo($"[follower action] relationship={state} spoken=\"{text}\"");
                Speaker.Say(text, SpeechPriority.Queued);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[follower action] could not read a relationship change: {e.Message}");
            }
        }

        /// <summary>
        /// Distance from the Lamb: -1 when the Lamb cannot be found, and beyond any range when
        /// the follower has no body in this scene.
        /// </summary>
        private static float Distance(Follower follower)
        {
            if (follower == null) return float.MaxValue;

            var player = NavigatorPlayer.Resolve();
            return player == null ? -1f : Vector2.Distance(player.position, follower.transform.position);
        }

        /// <summary>
        /// Logs each animation and task pair once per session, said or not, with whether the
        /// animation carries a sound of its own. That record is what decides what belongs on
        /// the list next.
        /// </summary>
        private static void LogFirstSighting(
            Follower follower, string animation, string task, FollowerAction? action)
        {
            if (!Seen.Add($"{animation}|{task}")) return;

            var distance = Distance(follower);
            Plugin.Log.LogInfo(
                $"[follower action] seen anim={animation} task={task} " +
                $"sound={Diagnostics.FollowerAnimationSounds.Describe(follower, animation)} " +
                $"listed={(action == null ? "no" : action.Value.Key)} distance={distance:0.#}");
        }
    }
}
