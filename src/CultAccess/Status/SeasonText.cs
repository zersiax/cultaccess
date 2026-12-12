using CultAccess.Localization;

namespace CultAccess.Status
{
    /// <summary>
    /// Wording and arithmetic for Woolhaven's seasons. Pure, so it is tested without the game.
    ///
    /// The HUD shows the season on a wheel of the next five days (<c>HUD_Winter</c>), with up
    /// to two blizzards drawn as coloured arcs. Each blizzard is stored as a start and an end
    /// fraction of the current season (<c>DataManager.blizzardTimeInCurrentSeason</c> and its
    /// end, and a second pair); in spring the fractions are pushed one season on, into the
    /// coming winter. A fraction below zero, or an end not after its start, is a blizzard that
    /// was cancelled. A day is 1200 seconds of game time. Read from the code, not yet heard.
    /// </summary>
    public static class SeasonText
    {
        public const float GameSecondsPerDay = 1200f;

        /// <summary>How far ahead the HUD wheel looks, in days.</summary>
        public const int WheelDays = 5;

        /// <summary>
        /// Game seconds until the soonest blizzard the wheel shows: zero when one is under way,
        /// null when none is within <see cref="WheelDays"/>. <paramref name="windows"/> holds
        /// start and end fractions in pairs. The season covers the days from
        /// <c>seasonTimestamp - duration + 1</c> to <c>seasonTimestamp</c>, as the HUD has it.
        /// </summary>
        public static float? SecondsUntilBlizzard(
            bool spring, int seasonTimestamp, int duration, float now, params float[] windows)
        {
            if (windows == null || duration <= 0) return null;

            var seasonStart = (seasonTimestamp - duration + 1) * GameSecondsPerDay;
            var length = duration * GameSecondsPerDay;
            var horizon = now + WheelDays * GameSecondsPerDay;
            float? soonest = null;

            for (var i = 0; i + 1 < windows.Length; i += 2)
            {
                var start = windows[i];
                var end = windows[i + 1];
                if (start < 0f || end < 0f || end <= start) continue;

                if (spring)
                {
                    start += 1f;
                    end += 1f;
                }

                var from = seasonStart + start * length;
                var to = seasonStart + end * length;
                if (to <= now || from >= horizon) continue;

                var wait = from <= now ? 0f : from - now;
                if (soonest == null || wait < soonest.Value) soonest = wait;
            }

            return soonest;
        }

        /// <summary>"Winter, day 3 of 5, severity 2."</summary>
        public static string Day(string season, int day, int length, bool winter, int severity) =>
            winter && severity > 0
                ? Strings.Format("season.day_severity", season, day, length, severity)
                : Strings.Format("season.day", season, day, length);

        /// <summary>The blizzard part of the readout, as the wheel shows it.</summary>
        public static string Blizzard(bool raging, float? secondsUntil)
        {
            if (raging) return Strings.Get("season.blizzard_now");
            if (secondsUntil == null) return Strings.Format("season.blizzard_none", WheelDays);
            if (secondsUntil.Value <= 0f) return Strings.Get("season.blizzard_due");

            var days = (int)System.Math.Round(secondsUntil.Value / GameSecondsPerDay);
            return days < 1
                ? Strings.Get("season.blizzard_within_day")
                : Strings.Plural("season.blizzard_in_one", "season.blizzard_in_many", days);
        }
    }
}
