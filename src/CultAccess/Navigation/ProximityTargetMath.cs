using System;
using UnityEngine;

namespace CultAccess.Navigation
{
    /// <summary>Pure XY geometry for interactions triggered by entering an authored radius.</summary>
    internal static class ProximityTargetMath
    {
        /// <summary>
        /// The nearest point safely inside an activation circle. Routing to the component's
        /// transform is both unnecessarily long and sometimes outside the walkable graph;
        /// stopping exactly on the circumference is vulnerable to floating-point and graph
        /// node rounding, so the default point is a small distance inside it.
        /// </summary>
        public static Vector3 ApproachPoint(
            Vector3 centre,
            Vector3 origin,
            float activationDistance,
            float inset = 0.25f)
        {
            var radius = Math.Max(0f, activationDistance - Math.Max(0f, inset));
            var dx = origin.x - centre.x;
            var dy = origin.y - centre.y;
            var distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distance <= radius) return origin;
            if (distance <= float.Epsilon || radius <= 0f) return centre;

            var scale = radius / distance;
            return new Vector3(
                centre.x + dx * scale,
                centre.y + dy * scale,
                centre.z);
        }

        public static bool Contains(
            Vector3 centre,
            Vector3 position,
            float activationDistance)
        {
            return RoutePlanarMath.Distance(
                       centre.x, centre.y, position.x, position.y) <=
                   Math.Max(0f, activationDistance);
        }
    }
}
