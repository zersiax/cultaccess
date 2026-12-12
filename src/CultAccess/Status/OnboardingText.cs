using CultAccess.Localization;
using CultAccess.Util;

namespace CultAccess.Status
{
    /// <summary>
    /// Turns the game's onboarding phase into the player's next step.
    ///
    /// Pure string logic on purpose: the phase arrives as its enum name so this can be
    /// tested without loading the game. Vocabulary follows the game's own terms —
    /// indoctrinate, Shrine, Devotion — so the player can follow guides and dialogue.
    /// </summary>
    internal static class OnboardingText
    {
        /// <summary>
        /// Empty when the game is not asking for anything, which is the common case once
        /// onboarding is finished. Callers omit empty results rather than speaking them.
        ///
        /// The phase is coarser than the player's next step, so two save-backed facts narrow it:
        ///
        /// - <paramref name="hasPendingRecruit"/>: the game's pending-recruit list is not empty.
        ///   The Indoctrinate phases outlive the indoctrination itself — the game leaves them set
        ///   through lumber, stone, the cooking fire and the first meal, until the Lamb returns from
        ///   the next dungeon or a second follower exists (<c>Onboarding.Start</c>). Asking the
        ///   player to indoctrinate is only true while someone is waiting to be indoctrinated.
        /// - <paramref name="recruitObjectiveActive"/>: the indoctrinate-new-recruit objective is
        ///   live. The Shrine phase spans both construction and the recruit Ratau grants when
        ///   construction completes, and only the objective tells those two beats apart.
        /// </summary>
        public static string NextStep(
            string phase,
            bool hasPendingRecruit = false,
            bool recruitObjectiveActive = false)
        {
            if (string.IsNullOrEmpty(phase)) return string.Empty;

            if (phase == "Shrine" && hasPendingRecruit && recruitObjectiveActive)
                return Strings.Get("onboarding.indoctrinate_at_platform");

            switch (phase)
            {
                case "Off":
                case "Done":
                    return string.Empty;
                case "Indoctrinate":
                case "IndoctrinateBerriesAllowed":
                    return hasPendingRecruit
                        ? Strings.Get("onboarding.indoctrinate")
                        : string.Empty;
                case "Shrine":
                    return Strings.Get("onboarding.shrine");
                case "Devotion":
                    return Strings.Get("onboarding.devotion");
                default:
                    // A game update can add a phase. Saying its humanized name is far better
                    // than going silent about what the game is waiting for.
                    var humanised = RichText.Humanise(phase);
                    return humanised.Length == 0
                        ? string.Empty
                        : Strings.Format("onboarding.unknown", humanised.ToLowerInvariant());
            }
        }
    }
}
