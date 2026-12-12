using System;

namespace CultAccess.Navigation
{
    /// <summary>Pure XY geometry for the game's two-dimensional walking graph.</summary>
    internal static class RoutePlanarMath
    {
        public static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = bx - ax;
            var dy = by - ay;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// Decide whether an exhausted A* route may be requested again.
        ///
        /// Ordinary targets can be re-routed when either endpoint moves: walking away from
        /// the computed endpoint is evidence that the player left the route. A doorway with
        /// a separate off-graph continuation is different. Moving away from its inside A*
        /// endpoint is the intended final step through the trigger, so using player movement
        /// as invalidation sends the player straight back to that endpoint every few metres.
        /// The physical target moving still invalidates either kind of route.
        /// </summary>
        public static bool ShouldRerouteExhausted(
            float playerDistance,
            float targetDistance,
            float threshold,
            bool postPathApproach)
        {
            return targetDistance > threshold ||
                   (!postPathApproach && playerDistance > threshold);
        }
    }
}
