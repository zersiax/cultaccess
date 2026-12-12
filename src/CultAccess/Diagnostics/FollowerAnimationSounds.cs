using System;
using System.Collections.Generic;
using System.Linq;
using Spine;
using Spine.Unity.Examples;

namespace CultAccess.Diagnostics
{
    /// <summary>
    /// Which follower animations make a sound of their own. The game attaches follower sounds
    /// in the prefab, not in code: <c>FollowerSpineEventListener</c> holds a list of animation
    /// names that play a sound (<c>Sounds</c>) and a list of Spine event names that do
    /// (<c>spineEventListeners</c>), and an animation fires its events from its own event
    /// timeline. So the answer exists only at runtime, and it is read here once from the first
    /// follower rig and logged as one inventory.
    ///
    /// It does not see sounds a task plays from code (<c>AudioManager.PlayOneShot</c> in a
    /// <c>FollowerTask_*</c>), so "no" means no sound attached to the animation itself.
    /// </summary>
    internal static class FollowerAnimationSounds
    {
        private static Dictionary<string, bool> _byAnimation;
        private static bool _attempted;

        /// <summary>"yes", "no", or "unknown" when the rig could not be read.</summary>
        internal static string Describe(Follower follower, string animation)
        {
            var inventory = Inventory(follower);
            if (inventory == null || !inventory.TryGetValue(animation, out var hasSound)) return "unknown";
            return hasSound ? "yes" : "no";
        }

        private static Dictionary<string, bool> Inventory(Follower follower)
        {
            if (_byAnimation != null || _attempted || follower == null) return _byAnimation;
            _attempted = true;

            try
            {
                var data = follower.Spine?.Skeleton?.Data;
                var listener = follower.GetComponentInChildren<FollowerSpineEventListener>(true) ??
                               follower.transform.root.GetComponentInChildren<FollowerSpineEventListener>(true);
                if (data == null || listener == null)
                {
                    Plugin.Log.LogInfo(
                        $"[follower sounds] unreadable skeleton={data != null} listener={listener != null}");
                    return null;
                }

                var soundAnimations = new HashSet<string>(
                    (listener.Sounds ?? new List<SoundOnAnimationData>())
                    .Where(s => s != null && !string.IsNullOrEmpty(s.AudioSourcePath) &&
                                !string.IsNullOrEmpty(s.SkeletonsAnimations))
                    .Select(s => s.SkeletonsAnimations));
                var soundEvents = new HashSet<string>(
                    (listener.spineEventListeners ?? new List<followerSpineEventListeners>())
                    .Where(l => l != null && !string.IsNullOrEmpty(l.soundPath) && !string.IsNullOrEmpty(l.eventName))
                    .Select(l => l.eventName));

                var inventory = new Dictionary<string, bool>();
                var animations = data.Animations;
                for (var i = 0; i < animations.Count; i++)
                {
                    var animation = animations.Items[i];
                    if (animation == null) continue;
                    inventory[animation.Name] =
                        soundAnimations.Contains(animation.Name) || FiresSoundEvent(animation, soundEvents);
                }

                _byAnimation = inventory;
                LogInventory(inventory, soundAnimations.Count, soundEvents.Count);
                return inventory;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[follower sounds] could not read the follower rig: {e.Message}");
                return null;
            }
        }

        private static bool FiresSoundEvent(Animation animation, HashSet<string> soundEvents)
        {
            var timelines = animation.Timelines;
            for (var i = 0; i < timelines.Count; i++)
            {
                if (!(timelines.Items[i] is EventTimeline timeline) || timeline.Events == null) continue;
                foreach (var fired in timeline.Events)
                    if (fired?.Data != null && soundEvents.Contains(fired.Data.Name)) return true;
            }

            return false;
        }

        /// <summary>One line per animation folder, silent names first.</summary>
        private static void LogInventory(Dictionary<string, bool> inventory, int animationSounds, int eventSounds)
        {
            Plugin.Log.LogInfo(
                $"[follower sounds] animations={inventory.Count} " +
                $"with-sound={inventory.Count(p => p.Value)} silent={inventory.Count(p => !p.Value)} " +
                $"sound-by-name={animationSounds} sound-by-event={eventSounds}");

            foreach (var folder in inventory.GroupBy(p => Folder(p.Key)).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                var silent = folder.Where(p => !p.Value).Select(p => Leaf(p.Key)).OrderBy(n => n, StringComparer.Ordinal);
                var sounded = folder.Where(p => p.Value).Select(p => Leaf(p.Key)).OrderBy(n => n, StringComparer.Ordinal);
                Plugin.Log.LogInfo(
                    $"[follower sounds] {folder.Key} silent: {string.Join(", ", silent)} | " +
                    $"sound: {string.Join(", ", sounded)}");
            }
        }

        private static string Folder(string name)
        {
            var slash = name.LastIndexOf('/');
            return slash < 0 ? "(top)" : name.Substring(0, slash);
        }

        private static string Leaf(string name)
        {
            var slash = name.LastIndexOf('/');
            return slash < 0 ? name : name.Substring(slash + 1);
        }
    }
}
