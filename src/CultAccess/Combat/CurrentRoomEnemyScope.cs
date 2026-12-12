using MMBiomeGeneration;
using UnityEngine;

namespace CultAccess.Combat
{
    /// <summary>
    /// Rejects hostile-registry entries that belong to another generated room.
    ///
    /// The intro keeps earlier actors and interactions active while the first real combat
    /// room is enabled. Consequently <c>Health.team2</c> is not, by itself, a current-room
    /// registry: the 0.2.8 log mixed enemies around the Lamb with actors 20 to 34 metres back
    /// in the story rooms. The current room's generated floor collider is the game's own
    /// spatial authority and survives pooled/root-level enemy hierarchies.
    /// </summary>
    internal static class CurrentRoomEnemyScope
    {
        // Allows leaps and spawn animations just outside the floor outline without admitting
        // actors in the previous room. The observed stale targets were over twenty metres out.
        private const float Margin = 3f;

        internal static bool Contains(Health health) => Contains(health, out _);

        internal static bool Contains(Health health, out string rejection)
        {
            rejection = null;
            if (health == null || health.transform == null)
            {
                rejection = "missing health transform";
                return false;
            }

            try
            {
                var generator = BiomeGenerator.Instance;
                var room = generator == null ? null : generator.CurrentRoom;
                if (room == null) return true;

                var roomCollider = room.generateRoom == null
                    ? null
                    : room.generateRoom.RoomTransform;
                if (roomCollider != null && roomCollider.enabled &&
                    roomCollider.gameObject.activeInHierarchy)
                {
                    var bounds = roomCollider.bounds;
                    var position = health.transform.position;
                    var inside = EnemyRoomScopeMath.Contains(
                        position.x, position.y,
                        bounds.min.x, bounds.min.y,
                        bounds.max.x, bounds.max.y,
                        Margin);
                    if (!inside)
                        rejection =
                            $"outside current room bounds " +
                            $"({bounds.min.x:0.0},{bounds.min.y:0.0})-" +
                            $"({bounds.max.x:0.0},{bounds.max.y:0.0}) margin={Margin:0.0}";
                    return inside;
                }

                // Custom rooms do not always expose GenerateRoom/RoomTransform. Their room
                // root is still useful ownership evidence; if neither source exists, retain
                // the enemy rather than hide a threat on an unsupported map type.
                var roomObject = room.GameObject;
                if (roomObject == null || !roomObject.activeInHierarchy) return true;

                var root = roomObject.transform;
                var candidate = health.transform;
                var owned = candidate == root || candidate.IsChildOf(root);
                if (!owned) rejection = "outside current room hierarchy";
                return owned;
            }
            catch (System.Exception e)
            {
                Plugin.Log?.LogWarning($"[enemy scope] could not inspect current room: {e.Message}");
                return true;
            }
        }
    }
}
