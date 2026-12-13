using System;

namespace CultAccess.Speech
{
    /// <summary>
    /// Decides whether an utterance cuts off what the screen reader is already saying. Pure, so
    /// it is tested without the game.
    ///
    /// The screen reader's cancel is all-or-nothing: it drops whatever is speaking and
    /// everything waiting behind it. Walking directions replace each other, so a direction may
    /// cancel the one before it. The mistake was judging that only by the previous utterance.
    /// Heard in a session on 2026-12-13: a follower line was queued behind a route line, one
    /// direction followed (no cancel, since the previous line was the follower's) and a second
    /// direction cancelled, taking the still-unspoken follower line with it.
    ///
    /// So a direction may cancel only once every queued line has had time to be spoken. The
    /// mod cannot know the player's speech rate; it estimates from the text's length at a rate
    /// slower than most screen reader users set, which errs towards hearing a direction late
    /// rather than losing an event. A direction held this way still queues and is heard.
    /// </summary>
    public sealed class InterruptPolicy
    {
        /// <summary>About 240 words a minute. Most screen reader users listen faster.</summary>
        public const float SecondsPerCharacter = 0.05f;

        private bool _lastWasSuperseding;
        private float _speechEndsAt = float.NegativeInfinity;
        private float _queuedEndsAt = float.NegativeInfinity;

        /// <summary>
        /// Records an utterance and says whether it interrupts. <paramref name="held"/> is true
        /// when a direction would have cancelled but waited for a queued line instead.
        /// </summary>
        public bool Decide(SpeechKind kind, int length, float now, out bool held)
        {
            held = false;
            bool interrupt;
            switch (kind)
            {
                case SpeechKind.Now:
                    interrupt = true;
                    break;
                case SpeechKind.Superseding:
                    interrupt = _lastWasSuperseding && now >= _queuedEndsAt;
                    held = _lastWasSuperseding && !interrupt;
                    break;
                default:
                    interrupt = false;
                    break;
            }

            var duration = Math.Max(0, length) * SecondsPerCharacter;
            _speechEndsAt = (interrupt ? now : Math.Max(_speechEndsAt, now)) + duration;

            if (kind == SpeechKind.Queued) _queuedEndsAt = _speechEndsAt;
            else if (interrupt) _queuedEndsAt = float.NegativeInfinity;

            _lastWasSuperseding = kind == SpeechKind.Superseding;
            return interrupt;
        }
    }

    /// <summary>The three speech priorities, without the game types the speaker carries.</summary>
    public enum SpeechKind
    {
        Queued,
        Superseding,
        Now,
    }
}
