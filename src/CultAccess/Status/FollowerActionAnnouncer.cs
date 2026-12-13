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
    /// Says what nearby followers are visibly doing. Which animations count is
    /// <see cref="FollowerActionText"/>'s list; this class decides when and whether to say them.
    ///
    /// It reads what each follower's body is playing (Spine track 1) a few times a second,
    /// rather than hooking the calls that start animations, because there are three such paths
    /// and one hook saw only one of them: <c>Follower.SetBodyAnimation</c>, the animator's
    /// state loops that leisure uses (<c>SimpleAnimator.ChangeStateAnimation</c>, which is how
    /// sunbathing, aerobics and stretching play), and tasks writing to Spine directly (ice
    /// sculpting). Reading the result covers all three. It also means a follower walking into
    /// range, or the player walking up to one, hears what that follower is already doing.
    ///
    /// Noise is held down by: a range the player sets; one line for a crowd doing the same
    /// thing (a ritual sets many off at once); a minute before the same follower and action
    /// again, and a few seconds after any line about a follower; one line every second and a
    /// half at most, dropping lines that have waited too long; and nothing in the first
    /// seconds after a scene loads, when every follower resumes what they were doing.
    ///
    /// Relationship changes are said from <c>FollowerTask_Chat.OnChangeRelationship</c>,
    /// because the bubble the game shows for them is only an icon.
    /// </summary>
    internal static class FollowerActionAnnouncer
    {
        internal const float MinimumRange = 2f;
        internal const float MaximumRange = 40f;

        private const int BodyTrack = 1;
        private const float SampleSeconds = 0.2f;
        private const float GroupSeconds = 1f;
        private const float RepeatSeconds = 60f;
        private const float FollowerQuietSeconds = 6f;
        private const float GapSeconds = 1.5f;
        private const float StaleSeconds = 8f;
        private const float SettleSeconds = 3f;

        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<float> Range;

        private static readonly AccessTools.FieldRef<FollowerTask_Chat, int> ChatPartner =
            AccessTools.FieldRefAccess<FollowerTask_Chat, int>("_otherFollowerID");

        private sealed class Pending
        {
            public FollowerAction Action;
            public string Task;
            public string FirstName;
            public string Partner;
            public readonly HashSet<int> Followers = new HashSet<int>();
            public float Due;
        }

        private sealed class Watched
        {
            public string Animation;
            public bool InRange;
        }

        private static readonly Dictionary<string, Pending> Waiting = new Dictionary<string, Pending>();
        private static readonly Dictionary<int, Watched> Bodies = new Dictionary<int, Watched>();
        private static readonly Dictionary<string, float> LastAction = new Dictionary<string, float>();
        private static readonly Dictionary<int, float> LastFollower = new Dictionary<int, float>();
        private static readonly HashSet<string> Seen = new HashSet<string>();
        private static readonly List<string> Stale = new List<string>();
        private static float _nextSample;
        private static float _lastSpoken = float.NegativeInfinity;
        private static bool _subscribed;
        private static bool _warned;

        internal static void Bind(ConfigFile config)
        {
            Enabled = config.Bind("Speech", "DescribeFollowerActions", true,
                "Say what nearby followers are visibly doing: reading, sunbathing, dancing, " +
                "chatting, eating, praying, vomiting, sneaking around, and how they react to " +
                "things. Work and chores are left out.");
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
            Bodies.Clear();
            LastAction.Clear();
            LastFollower.Clear();
        }

        internal static void Tick()
        {
            try
            {
                Sample();
                Flush();
            }
            catch (Exception e)
            {
                if (_warned) return;
                _warned = true;
                Plugin.Log.LogWarning($"[follower action] could not read followers: {e.Message}");
            }
        }

        private static void Sample()
        {
            var now = Time.unscaledTime;
            if (now < _nextSample) return;
            _nextSample = now + SampleSeconds;

            var followers = Follower.Followers;
            if (followers == null) return;

            var player = NavigatorPlayer.Resolve();
            for (var i = 0; i < followers.Count; i++)
            {
                var follower = followers[i];
                if (follower == null || !follower.isActiveAndEnabled || follower.Spine == null) continue;

                var id = follower.Brain?.Info?.ID;
                var animation = follower.Spine.AnimationState?.GetCurrent(BodyTrack)?.Animation?.Name;
                if (id == null || string.IsNullOrEmpty(animation)) continue;

                var distance = player == null
                    ? -1f
                    : Vector2.Distance(player.position, follower.transform.position);
                var inRange = distance >= 0f && distance <= Range.Value;

                if (!Bodies.TryGetValue(id.Value, out var watched))
                {
                    watched = new Watched();
                    Bodies[id.Value] = watched;
                }

                var changed = watched.Animation != animation;
                var arrived = inRange && !watched.InRange;
                watched.Animation = animation;
                watched.InRange = inRange;

                if (changed || arrived) Observe(follower, animation, distance, changed);
            }
        }

        private static void Observe(Follower follower, string animation, float distance, bool changed)
        {
            var brain = follower.Brain;
            var task = brain.CurrentTask?.GetType().Name ?? "none";
            var action = FollowerActionText.Match(animation, task);
            if (changed) LogFirstSighting(follower, animation, task, action, distance);

            if (action == null) return;
            if (!Plugin.SpeechEnabled.Value || !Enabled.Value) return;
            if (distance < 0f || distance > Range.Value) return;

            var id = brain.Info.ID;
            var name = RichText.Clean(brain.Info.Name);
            var detail = $"name=\"{name}\" anim={animation} task={task} distance={distance:0.#} " +
                         $"cause={(changed ? "started" : "came-into-range")}";

            if (Time.timeSinceLevelLoad < SettleSeconds)
            {
                Plugin.Log.LogInfo($"[follower action] {detail} suppressed=settling");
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

            var partner = action.Value.Partner ? Partner(brain, action.Value.Key, now) : null;
            var groupKey = partner == null
                ? $"{action.Value.Key}|{FollowerActionText.ContextKey(task)}"
                : $"{action.Value.Key}|{id}";
            if (!Waiting.TryGetValue(groupKey, out var pending))
            {
                pending = new Pending
                {
                    Action = action.Value,
                    Task = task,
                    FirstName = name,
                    Partner = partner,
                    Due = now + GroupSeconds,
                };
                Waiting[groupKey] = pending;
            }

            pending.Followers.Add(id);
            Plugin.Log.LogInfo($"[follower action] {detail} queued={groupKey}");
        }

        /// <summary>
        /// The other follower in a chat, by name. Both sides of a chat play the same kind of
        /// animation, so the partner is marked as described too: one line per conversation.
        /// </summary>
        private static string Partner(FollowerBrain brain, string key, float now)
        {
            if (!(brain.CurrentTask is FollowerTask_Chat chat)) return null;

            try
            {
                var otherId = ChatPartner(chat);
                var other = FollowerInfo.GetInfoByID(otherId);
                if (other == null) return null;

                LastAction[$"{otherId}|{key}"] = now;
                LastFollower[otherId] = now;
                return RichText.Clean(other.Name);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>Speaks at most one gathered line per gap, oldest first, dropping stale ones.</summary>
        private static void Flush()
        {
            if (Waiting.Count == 0) return;

            var now = Time.unscaledTime;
            if (now - _lastSpoken < GapSeconds) return;

            string chosen = null;
            Pending next = null;
            Stale.Clear();
            foreach (var pair in Waiting)
            {
                if (pair.Value.Due > now) continue;
                if (now - pair.Value.Due > StaleSeconds)
                {
                    Stale.Add(pair.Key);
                    continue;
                }

                if (next != null && pair.Value.Due >= next.Due) continue;
                chosen = pair.Key;
                next = pair.Value;
            }

            foreach (var key in Stale)
            {
                Plugin.Log.LogInfo($"[follower action] group={key} suppressed=stale");
                Waiting.Remove(key);
            }

            if (next == null) return;
            Waiting.Remove(chosen);
            if (!Plugin.SpeechEnabled.Value || !Enabled.Value) return;

            var text = FollowerActionText.Line(
                next.Action, next.Task, next.FirstName, next.Followers.Count, next.Partner);
            Plugin.Log.LogInfo(
                $"[follower action] group={chosen} count={next.Followers.Count} spoken=\"{text}\"");
            Speaker.Say(text, SpeechPriority.Queued);
            _lastSpoken = now;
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
        /// animation carries a sound of its own. That record is what decides the list.
        /// </summary>
        private static void LogFirstSighting(
            Follower follower, string animation, string task, FollowerAction? action, float distance)
        {
            if (!Seen.Add($"{animation}|{task}")) return;

            Plugin.Log.LogInfo(
                $"[follower action] seen anim={animation} task={task} " +
                $"sound={Diagnostics.FollowerAnimationSounds.Describe(follower, animation)} " +
                $"listed={(action == null ? "no" : action.Value.Key)} distance={distance:0.#}");
        }
    }
}
