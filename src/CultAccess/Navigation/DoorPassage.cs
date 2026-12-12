using UnityEngine;

namespace CultAccess.Navigation
{
    /// <summary>
    /// Separates an ordinary room door's graph endpoint from its physical transition trigger.
    /// <c>Door.OnTriggerEnter2D</c> fires at the door's own transform, while the game's exit
    /// cancellation paths retreat from <see cref="Door.PlayerPosition"/> by
    /// <see cref="Door.EntranceGoToDistance"/> into the room. Treating either position as both
    /// jobs makes one of those two behaviors fail.
    /// </summary>
    internal static class DoorPassage
    {
        /// <summary>The trigger the player must physically enter.</summary>
        public static Vector3 Aim(Door door)
        {
            return door == null || door.transform == null
                ? Vector3.zero
                : door.transform.position;
        }

        /// <summary>
        /// The game-authored reachable point inside the room. Some transition triggers and even
        /// PlayerPosition sit on tiny, separate A* areas beyond the room boundary. Door itself
        /// backs the player out to this farther point when a world-location exit is cancelled;
        /// using the same endpoint lets A* stop on the connected room floor before the final
        /// direct approach through the trigger. Custom doors without PlayerPosition retain the
        /// old trigger endpoint rather than inventing an offset.
        /// </summary>
        public static Vector3 PathAim(Door door)
        {
            if (door == null || door.PlayerPosition == null) return Aim(door);

            var distance = Mathf.Max(0f, door.EntranceGoToDistance);
            return door.PlayerPosition.position + door.GetDoorDirection() * distance;
        }

        public static bool HasPostPathApproach(Door door) =>
            door != null && door.PlayerPosition != null;
    }
}
