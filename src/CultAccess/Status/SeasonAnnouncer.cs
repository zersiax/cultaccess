using System;
using CultAccess.Localization;
using CultAccess.Speech;
using CultAccess.Util;

namespace CultAccess.Status
{
    /// <summary>
    /// Woolhaven's seasons, which the game shows as a picture: the winter wheel
    /// (<c>HUD_Winter</c>) with the season, its days, winter severity as icons, and blizzards
    /// as arcs. Read from the game's code (1.5.26.1060), not yet heard in game.
    ///
    /// The game already says some of it in text, through notifications the mod speaks: a
    /// blizzard starting, winter ending, and the weather vane's warning of the coming winter's
    /// severity. Winter beginning and a blizzard ending have no text, so they are said here.
    /// The rest is a clause of the cult status readout.
    /// </summary>
    internal static class SeasonAnnouncer
    {
        private static bool _subscribed;

        internal static void Initialize()
        {
            if (_subscribed) return;

            try
            {
                SeasonsManager.OnSeasonChanged += HandleSeasonChanged;
                SeasonsManager.OnBlizzardEnded += HandleBlizzardEnded;
                _subscribed = true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[season] could not subscribe to season events: {e.Message}");
            }
        }

        internal static void Shutdown()
        {
            if (!_subscribed) return;

            SeasonsManager.OnSeasonChanged -= HandleSeasonChanged;
            SeasonsManager.OnBlizzardEnded -= HandleBlizzardEnded;
            _subscribed = false;
        }

        /// <summary>
        /// The season, day, severity and blizzard outlook, or empty before seasons start.
        /// The blizzard outlook only with the weather vane's wheel, because that is when the
        /// HUD draws it (<c>HasWeatherVaneUI</c>).
        /// </summary>
        internal static string StatusClause()
        {
            try
            {
                var data = DataManager.Instance;
                if (data == null || !SeasonsManager.Active) return string.Empty;

                var season = SeasonsManager.CurrentSeason;
                if (season == SeasonsManager.Season.Default) return string.Empty;

                var winter = season == SeasonsManager.Season.Winter;
                var day = SeasonText.Day(
                    SeasonName(season),
                    SeasonsManager.SEASON_CURRENT_DAY,
                    SeasonsManager.GetSeasonDuration(season),
                    winter,
                    SeasonsManager.WinterSeverity);

                var raging = SeasonsManager.CurrentWeatherEvent == SeasonsManager.WeatherEvent.Blizzard;
                if (!raging && !data.HasWeatherVaneUI) return day;

                var until = SeasonText.SecondsUntilBlizzard(
                    season == SeasonsManager.Season.Spring,
                    SeasonsManager.SeasonTimestamp,
                    SeasonsManager.GetSeasonDuration(season),
                    TimeManager.TotalElapsedGameTime,
                    data.blizzardTimeInCurrentSeason, data.blizzardEndTimeInCurrentSeason,
                    data.blizzardTimeInCurrentSeason2, data.blizzardEndTimeInCurrentSeason2);

                return Strings.Format("season.clause", day, SeasonText.Blizzard(raging, until));
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[season] could not read the season: {e.Message}");
                return string.Empty;
            }
        }

        private static void HandleSeasonChanged(SeasonsManager.Season season)
        {
            if (season != SeasonsManager.Season.Winter) return;

            var text = Strings.Format("season.winter_began", SeasonName(season));
            var severity = SeasonsManager.WinterSeverity;
            if (severity > 0)
                text = Strings.Format("season.clause", text, Strings.Format("season.severity", severity));

            Say("winter", text);
        }

        private static void HandleBlizzardEnded(SeasonsManager.WeatherEvent weather) =>
            Say("blizzard-ended", Strings.Get("season.blizzard_ended"));

        private static void Say(string what, string text)
        {
            Plugin.Log.LogInfo($"[season] event={what} spoken=\"{text}\"");
            if (Plugin.SpeechEnabled.Value) Speaker.Say(text, SpeechPriority.Queued);
        }

        private static string SeasonName(SeasonsManager.Season season)
        {
            try
            {
                var name = RichText.Clean(SeasonsManager.GetSeasonLocalisedTitle(season));
                if (RichText.IsUsableLocalization(name, $"NAMES/Season/{season}")) return name;
            }
            catch (Exception)
            {
                // Falls back to the enum's name.
            }

            return RichText.Humanise(season.ToString());
        }
    }
}
