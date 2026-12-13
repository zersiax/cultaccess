using System;
using System.Collections.Generic;
using CultAccess.Localization;
using CultAccess.Speech;
using CultAccess.Util;
using Flockade;
using HarmonyLib;
using I2.Loc;
using UnityEngine;

namespace CultAccess.UI
{
    /// <summary>
    /// What happens in a Flockade match between the player's own moves: whose turn it is, where
    /// the opponent puts a piece, each duel, the game's banners for a round, and the result.
    /// Written from the game's code (1.5.26.1060) and not yet heard.
    ///
    /// The banners (<c>FlockadeAnnouncement</c>, <c>FlockadeEndGameAnnouncement</c>) are game
    /// terms with the name and scores filled in through I2 parameters; they are rebuilt here
    /// from the same term and parameters, rather than read back off the label, whose text is
    /// only final once I2 next localises it. Duels are said as each one is staged
    /// (<c>FlockadeGameBoard.AnimateFight</c>), with the game's own resolution, blessings
    /// included. Everything is queued, so a match reads in order.
    /// </summary>
    internal static class FlockadeAnnouncer
    {
        private static void Say(string kind, string text)
        {
            if (string.IsNullOrEmpty(text) || !Plugin.SpeechEnabled.Value) return;
            Plugin.Log.LogInfo($"[flockade] {kind} spoken=\"{text}\"");
            Speaker.Say(text, SpeechPriority.Queued);
        }

        private static string Fill(string term, Dictionary<string, object> parameters)
        {
            if (string.IsNullOrEmpty(term)) return null;
            var text = LocalizationManager.GetTranslation(term);
            if (string.IsNullOrEmpty(text)) return null;
            LocalizationManager.ApplyLocalizationParams(ref text, parameters, false);
            return RichText.Clean(text);
        }

        private static Dictionary<string, object> Scores(FlockadePlayerBase winnerOrMain, bool victories)
        {
            var parameters = new Dictionary<string, object>();
            if (winnerOrMain == null) return parameters;

            parameters["NAME"] = FlockadeDescriber.PlayerName(winnerOrMain);
            var opponent = winnerOrMain.Opponent;
            parameters["WINNER_SCORE"] = victories ? winnerOrMain.Victories.Count : winnerOrMain.Points.Count;
            if (opponent != null)
                parameters["LOSER_SCORE"] = victories ? opponent.Victories.Count : opponent.Points.Count;
            return parameters;
        }

        private static readonly AccessTools.FieldRef<FlockadeGameScreen, FlockadePlayer> ScreenPlayer =
            AccessTools.FieldRefAccess<FlockadeGameScreen, FlockadePlayer>("_player");

        /// <summary>The player who opened the game: always on the left.</summary>
        private static FlockadePlayerBase LeftPlayer(Component anywhere)
        {
            var screen = anywhere.GetComponentInParent<FlockadeGameScreen>();
            return screen != null ? ScreenPlayer(screen) : null;
        }

        /// <summary>"Your turn." at the start of the player's turn, before the pieces are dealt.</summary>
        [HarmonyPatch(typeof(FlockadePlayerBase), nameof(FlockadePlayerBase.OnBeforeTurn))]
        internal static class TurnPatch
        {
            [HarmonyPrefix]
            private static void Before(FlockadePlayerBase __instance)
            {
                try
                {
                    if (!(__instance is FlockadePlayer)) return;
                    Say("turn", __instance.Side == FlockadeGameBoardSide.Left
                        ? Strings.Get("flockade.your_turn")
                        : Strings.Format("flockade.turn_of", FlockadeDescriber.PlayerName(__instance)));
                }
                catch (Exception e)
                {
                    FlockadeDescriber.Report(e);
                }
            }
        }

        /// <summary>
        /// Where the other side puts a piece, and how that duel stands for the player. The placer
        /// is whoever holds a chosen piece, not the tile's owner: one blessing plays a piece onto
        /// the opposing board.
        /// </summary>
        [HarmonyPatch(typeof(FlockadeGameBoardTile), nameof(FlockadeGameBoardTile.Place))]
        internal static class PlacePatch
        {
            [HarmonyPostfix]
            private static void After(FlockadeGameBoardTile __instance)
            {
                try
                {
                    var board = __instance.GameBoard;
                    var left = board.GetPlayer(FlockadeGameBoardSide.Left);
                    var right = board.GetPlayer(FlockadeGameBoardSide.Right);
                    if (FlockadeDescriber.IsPlacing(left)) return;
                    var placer = FlockadeDescriber.IsPlacing(right) ? right : board.GetPlayer(__instance.Side);
                    if (placer == left) return;

                    var position = FlockadeText.Position(
                        __instance.Index, board.RowCount, board.GetTileCount(__instance.Side));
                    var name = FlockadeDescriber.PlayerName(placer);
                    var piece = FlockadeDescriber.Short(__instance) ?? "?";
                    if (__instance.Side == FlockadeGameBoardSide.Left)
                    {
                        Say("placed", Strings.Format("flockade.opponent_plays_yours", name, piece, position) + ".");
                        return;
                    }

                    var yours = board.GetOpposingTile(__instance);
                    var text = Strings.Format("flockade.opponent_plays", name, piece, position);

                    var mine = FlockadeDescriber.Short(yours);
                    text += ", " + (mine != null
                        ? Strings.Format("flockade.against_yours", mine)
                        : Strings.Get("flockade.against_your_empty"));
                    var outcome = FlockadeDescriber.Outcome(yours, __instance);
                    if (outcome != null) text += ", " + FlockadeText.Prospect(outcome.Value);
                    Say("placed", text + ".");
                }
                catch (Exception e)
                {
                    FlockadeDescriber.Report(e);
                }
            }
        }

        /// <summary>Each duel as it is staged, with the game's own resolution.</summary>
        [HarmonyPatch(typeof(FlockadeGameBoard), "AnimateFight")]
        internal static class DuelPatch
        {
            [HarmonyPrefix]
            private static void Before(FlockadeGameBoard __instance, int index, FlockadeFight.Result resolution)
            {
                try
                {
                    var mine = FlockadeDescriber.Short(__instance.GetTile(FlockadeGameBoardSide.Left, index));
                    var theirs = FlockadeDescriber.Short(__instance.GetTile(FlockadeGameBoardSide.Right, index));

                    int? outcome;
                    switch (resolution)
                    {
                        case FlockadeFight.Result.Win:
                        case FlockadeFight.Result.WinAndDuelPhaseEnd:
                            outcome = 1;
                            break;
                        case FlockadeFight.Result.Defeat:
                        case FlockadeFight.Result.DefeatAndDuelPhaseEnd:
                            outcome = -1;
                            break;
                        case FlockadeFight.Result.Tie:
                            outcome = 0;
                            break;
                        default:
                            outcome = null;
                            break;
                    }

                    var text = FlockadeText.Duel(index + 1, mine, theirs, outcome);
                    if (resolution == FlockadeFight.Result.WinAndDuelPhaseEnd ||
                        resolution == FlockadeFight.Result.DefeatAndDuelPhaseEnd)
                        text += " " + Strings.Get("flockade.duels_end");
                    Say("duel", text);
                }
                catch (Exception e)
                {
                    FlockadeDescriber.Report(e);
                }
            }
        }

        /// <summary>The game's banners: a round starting, the duels starting, a round's result.</summary>
        [HarmonyPatch(typeof(FlockadeAnnouncement), "SetText")]
        internal static class BannerPatch
        {
            private static readonly AccessTools.FieldRef<FlockadeAnnouncement, string> RoundStart =
                AccessTools.FieldRefAccess<FlockadeAnnouncement, string>("_roundStart");

            private static readonly AccessTools.FieldRef<FlockadeAnnouncement, string> DuelPhaseStart =
                AccessTools.FieldRefAccess<FlockadeAnnouncement, string>("_duelPhaseStart");

            [HarmonyPostfix]
            private static void After(FlockadeAnnouncement __instance, string text, FlockadePlayerBase winnerOrMain)
            {
                try
                {
                    var spoken = Fill(text, Scores(winnerOrMain, victories: false));
                    if (spoken == null) return;

                    var player = LeftPlayer(__instance);
                    if (text == RoundStart(__instance))
                    {
                        Say("round-start", spoken);
                        return;
                    }

                    if (text == DuelPhaseStart(__instance) || player == null || player.Opponent == null)
                    {
                        Say("banner", spoken);
                        return;
                    }

                    // A round's result: the victories have already been counted.
                    Say("round-result", spoken + " " + FlockadeText.Rounds(
                        player.Victories.Count, FlockadeDescriber.PlayerName(player.Opponent),
                        player.Opponent.Victories.Count, player.Victories.Maximum));
                }
                catch (Exception e)
                {
                    FlockadeDescriber.Report(e);
                }
            }
        }

        /// <summary>The match result, the winner's line, and the wool won or lost on the bet.</summary>
        [HarmonyPatch(typeof(FlockadeEndGameAnnouncement), nameof(FlockadeEndGameAnnouncement.ShowGameResults))]
        internal static class ResultPatch
        {
            private static readonly AccessTools.FieldRef<FlockadeEndGameAnnouncement, string> WinnerTerm =
                AccessTools.FieldRefAccess<FlockadeEndGameAnnouncement, string>("_winner");

            private static readonly AccessTools.FieldRef<FlockadeEndGameAnnouncement, string> DrawTerm =
                AccessTools.FieldRefAccess<FlockadeEndGameAnnouncement, string>("_draw");

            [HarmonyPostfix]
            private static void After(FlockadeEndGameAnnouncement __instance, FlockadePlayerBase player, int winnings)
            {
                try
                {
                    if (player == null || player.Opponent == null) return;

                    var mine = player.Victories.Count;
                    var theirs = player.Opponent.Victories.Count;
                    var parts = new List<string>();
                    if (mine == theirs)
                    {
                        parts.Add(Fill(DrawTerm(__instance), Scores(player, victories: true)));
                    }
                    else
                    {
                        var winner = mine > theirs ? player : player.Opponent;
                        var name = new Dictionary<string, object> { { "NAME", FlockadeDescriber.PlayerName(winner) } };
                        parts.Add(Fill(WinnerTerm(__instance), name));
                        parts.Add(Fill(winner.VictorySentence, name));
                        if (winnings > 0)
                            parts.Add(Strings.Format(mine > theirs ? "flockade.bet_won" : "flockade.bet_lost", winnings));
                    }

                    parts.RemoveAll(string.IsNullOrEmpty);
                    Say("result", string.Join(" ", parts.ToArray()));
                }
                catch (Exception e)
                {
                    FlockadeDescriber.Report(e);
                }
            }
        }
    }
}
