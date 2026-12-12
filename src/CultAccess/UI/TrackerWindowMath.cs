using System;

namespace CultAccess.UI
{
    /// <summary>
    /// The arithmetic behind every "stop the sliding tracker inside the safe zone" minigame.
    ///
    /// The game ships four of these and they share one shape: a tracker ping-pongs across
    /// <c>GameWidth</c> at a per-round <c>Speed</c>, and pressing Interact succeeds while the
    /// tracker's anchored X sits between the two difficulty-dependent inset ranges. Cooking and
    /// rebuilding a bed use literally the same field names, the same `SetBarSizes`, and the same
    /// random per-round offset.
    ///
    /// Pulled out here with no Unity types in it for two reasons. It is the part that is worth
    /// testing — an off-by-one on the direction of travel silently cues the wrong moment, which
    /// is indistinguishable from the player simply being bad at the minigame — and it is the
    /// part that would otherwise be copied per minigame and drift.
    /// </summary>
    internal static class TrackerWindowMath
    {
        /// <summary>
        /// The success window in tracker coordinates, or false when the ranges overlap and
        /// there is no window at all.
        ///
        /// Mirrors the game's own test rather than the SafeZone rectangle. Reading the drawn
        /// rectangle through a world-space inverse transform was tried first and disagreed with
        /// the check that actually decides the outcome.
        /// </summary>
        internal static bool TryWindow(
            float gameWidth,
            float underRange,
            float overRange,
            out float left,
            out float right)
        {
            left = -gameWidth / 2f + underRange;
            right = gameWidth / 2f - overRange;
            return right > left;
        }

        internal static bool Inside(float x, float left, float right) => x > left && x < right;

        /// <summary>
        /// Which way the tracker is currently travelling.
        ///
        /// `Mathf.PingPong` folds the accumulated position into 0..1, so the direction is the
        /// parity of the whole part: even means the fold is rising and the tracker is moving
        /// right. Taken from the parity rather than from frame-to-frame movement because a
        /// difference needs two samples and is wrong on the frame the tracker turns around.
        /// </summary>
        internal static bool MovingRight(float normalisedPosition) =>
            (int)Math.Floor((double)normalisedPosition) % 2 == 0;

        /// <summary>
        /// Seconds until the tracker crosses into the window, or false when it is already
        /// inside or heading away.
        ///
        /// This is what lets a cue land *before* the window rather than on its edge. A cue at
        /// the boundary is always late by the time it is heard and acted on, which is the whole
        /// reason the lead exists.
        /// </summary>
        internal static bool TryTimeToEntry(
            float x,
            float left,
            float right,
            float gameWidth,
            float speed,
            float normalisedPosition,
            out float seconds)
        {
            seconds = 0f;

            var pixelsPerSecond = gameWidth * speed;
            if (pixelsPerSecond <= 0f) return false;

            float distance;
            if (MovingRight(normalisedPosition))
            {
                if (x >= left) return false;
                distance = left - x;
            }
            else
            {
                if (x <= right) return false;
                distance = x - right;
            }

            seconds = distance / pixelsPerSecond;
            return true;
        }

        /// <summary>
        /// How long the tracker spends inside the window on one pass. Logged per round because
        /// it decides whether a reaction lead is achievable at all for a given difficulty: a
        /// window narrower than the lead cannot be cued early, only announced late.
        /// </summary>
        internal static float DwellSeconds(
            float left, float right, float gameWidth, float speed)
        {
            var pixelsPerSecond = gameWidth * speed;
            return pixelsPerSecond > 0f ? (right - left) / pixelsPerSecond : 0f;
        }
    }
}
