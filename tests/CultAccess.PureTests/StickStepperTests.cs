using System;
using CultAccess.UI;

/// <summary>
/// The left stick in the mod's settings menu. A stick is never exactly at rest and never
/// lands exactly on a threshold, so the cases worth pinning are the ones a player would hear
/// as the cursor skipping: a push that steps more than once, and a wobble that steps at all.
/// </summary>
internal static class StickStepperTests
{
    internal static void Run(Action<bool, string> assert)
    {
        var stick = new StickStepper();
        assert(stick.Step(0.1f) == 0, "a stick near the centre does not step");
        assert(stick.Step(0.9f) == 1, "pushing past the threshold steps once");
        assert(stick.Step(1f) == 0, "holding the push does not step again");
        assert(stick.Step(0.4f) == 0, "easing off but staying past the release point does not step");
        assert(stick.Step(0.7f) == 0, "pushing back out without returning to the centre does not step");
        assert(stick.Step(0.2f) == 0, "returning to the centre does not step");
        assert(stick.Step(0.8f) == 1, "a second push steps again");
        assert(stick.Step(-0.9f) == -1, "flicking straight across steps the other way at once");
        assert(stick.Step(-0.5f) == 0, "the flick does not step twice");

        var wobble = new StickStepper();
        assert(wobble.Step(0.55f) == 0 && wobble.Step(0.58f) == 0,
            "a stick resting just short of the threshold never steps");

        stick.Reset();
        assert(stick.Step(-0.9f) == -1, "after a reset a held push counts as new");
    }
}
