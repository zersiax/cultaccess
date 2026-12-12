using System;
using CultAccess.UI;

/// <summary>
/// The arithmetic every stop-the-tracker minigame shares. Worth testing because its failures
/// are silent: a wrong direction of travel cues a moment that is not coming, and from inside
/// the game that is indistinguishable from the player simply mistiming the press.
/// </summary>
internal static class TrackerWindowTests
{
    internal static void Run(Action<bool, string> assert)
    {
        AssertWindowGeometry(assert);
        AssertDirectionFromPingPongParity(assert);
        AssertLeadOnlyWhenApproaching(assert);
        AssertDwell(assert);
    }

    private static void AssertWindowGeometry(Action<bool, string> assert)
    {
        // The cooking shape: 300 wide, inset 100 from each end, leaves a 100-wide window.
        assert(
            TrackerWindowMath.TryWindow(300f, 100f, 100f, out var left, out var right)
            && Math.Abs(left + 50f) < 0.001f && Math.Abs(right - 50f) < 0.001f,
            "the window is the width inset by both ranges");

        assert(TrackerWindowMath.Inside(0f, left, right), "the centre is inside");
        assert(!TrackerWindowMath.Inside(-50f, left, right), "the left edge is not inside");
        assert(!TrackerWindowMath.Inside(50f, left, right), "the right edge is not inside");

        // Hardest difficulty insets so far that the ranges cross. There is no window, and
        // reporting one would hold a tone over a press that cannot succeed.
        assert(
            !TrackerWindowMath.TryWindow(300f, 200f, 200f, out _, out _),
            "overlapping ranges leave no window");
    }

    private static void AssertDirectionFromPingPongParity(Action<bool, string> assert)
    {
        assert(TrackerWindowMath.MovingRight(0.25f), "the first half-cycle travels right");
        assert(!TrackerWindowMath.MovingRight(1.25f), "the second half-cycle travels left");
        assert(TrackerWindowMath.MovingRight(2.75f), "the third travels right again");
        assert(!TrackerWindowMath.MovingRight(3.10f), "the fourth travels left again");
    }

    private static void AssertLeadOnlyWhenApproaching(Action<bool, string> assert)
    {
        TrackerWindowMath.TryWindow(300f, 100f, 100f, out var left, out var right);

        // 300 wide at speed 2 is 600 units per second. From -80 heading right, the 30 units
        // to the window's left edge take 0.05 s.
        var approaching = TrackerWindowMath.TryTimeToEntry(
            -80f, left, right, 300f, 2f, 0.25f, out var seconds);
        assert(approaching && Math.Abs(seconds - 0.05f) < 0.0005f,
            "time to entry is distance over travel speed");

        // Same position, now travelling away from the window.
        assert(
            !TrackerWindowMath.TryTimeToEntry(-80f, left, right, 300f, 2f, 1.25f, out _),
            "no lead while heading away from the window");

        // Already inside: the tone is the cue, not the chirp.
        assert(
            !TrackerWindowMath.TryTimeToEntry(0f, left, right, 300f, 2f, 0.25f, out _),
            "no lead while already inside");

        // A stopped tracker never arrives, and dividing by its speed would say it arrives now.
        assert(
            !TrackerWindowMath.TryTimeToEntry(-80f, left, right, 300f, 0f, 0.25f, out _),
            "a stationary tracker is never about to enter");
    }

    private static void AssertDwell(Action<bool, string> assert)
    {
        TrackerWindowMath.TryWindow(300f, 100f, 100f, out var left, out var right);
        assert(
            Math.Abs(TrackerWindowMath.DwellSeconds(left, right, 300f, 2f) - 100f / 600f) < 0.0005f,
            "dwell is the window width over travel speed");
        assert(
            Math.Abs(TrackerWindowMath.DwellSeconds(left, right, 300f, 0f)) < 0.0001f,
            "a stationary tracker reports no dwell rather than dividing by zero");
    }
}
