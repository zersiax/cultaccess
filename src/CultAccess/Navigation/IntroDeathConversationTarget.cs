using UnityEngine;

namespace CultAccess.Navigation
{
    /// <summary>
    /// Adapts the opening meeting with The One Who Waits to a navigation target.
    ///
    /// Its <see cref="Interaction_SimpleConversation"/> is deliberately disabled: the scene
    /// manager watches a separate radius, takes control of the player, walks them two metres
    /// toward the speaker, then enables and plays the conversation itself. Treating the
    /// disabled Interaction as an E prompt misstates both where to stand and how it begins.
    /// </summary>
    internal static class IntroDeathConversationTarget
    {
        public static Vector3 Centre(IntroDeathSceneManager manager)
        {
            return manager == null || manager.transform == null
                ? Vector3.zero
                : manager.transform.position + manager.ActivateOffset;
        }

        public static Vector3 Approach(IntroDeathSceneManager manager, Vector3 origin)
        {
            return manager == null
                ? origin
                : ProximityTargetMath.ApproachPoint(
                    Centre(manager), origin, manager.ActivateDistance);
        }

        public static bool HasTriggered(
            IntroDeathSceneManager manager,
            Vector3 playerPosition)
        {
            return manager != null && ProximityTargetMath.Contains(
                Centre(manager), playerPosition, manager.ActivateDistance);
        }
    }
}
