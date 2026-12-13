using System;
using System.Collections.Generic;
using CultAccess.Localization;
using CultAccess.Util;
using Flockade;
using HarmonyLib;
using I2.Loc;
using Lamb.UI;
using src.UI.Items;
using UnityEngine;
using UnityEngine.UI;

namespace CultAccess.UI
{
    /// <summary>
    /// Flockade, Woolhaven's board game, on focus and on the panel key. Written from the game's
    /// code (1.5.26.1060); nobody has played it with the mod yet.
    ///
    /// Everything that decides a move is a picture: the pieces offered, the board, and the
    /// diagram of which kind beats which. The pieces and tiles are game buttons
    /// (<c>FlockadeSelectableBase</c> wraps an <c>MMButton</c>), and the game moves focus onto
    /// them itself (<c>PrefocusChoice</c>, then the first free tile once a piece is chosen), so
    /// focus already lands here; this gives it something to say. A piece says its name, kind,
    /// effect and matchup. A tile says where it is, what is on it, what it faces, and, while a
    /// piece is being placed, how that duel would go.
    ///
    /// The left side is always the player who opened the game (<c>FlockadeGameScreen.Configure</c>
    /// puts them there), so "your" means left and "their" right, in co-op too.
    /// </summary>
    internal static class FlockadeDescriber
    {
        private static readonly AccessTools.FieldRef<FlockadePlayerBase, FlockadeGamePieceChoice> SelectedChoice =
            AccessTools.FieldRefAccess<FlockadePlayerBase, FlockadeGamePieceChoice>("_selectedChoice");

        private static readonly AccessTools.FieldRef<FlockadeGameScreen, FlockadeGameBoard> ScreenBoard =
            AccessTools.FieldRefAccess<FlockadeGameScreen, FlockadeGameBoard>("_gameBoard");

        private static readonly AccessTools.FieldRef<FlockadeGameScreen, FlockadePlayer> ScreenPlayer =
            AccessTools.FieldRefAccess<FlockadeGameScreen, FlockadePlayer>("_player");

        private static readonly AccessTools.FieldRef<FlockadeGameScreen, FlockadeGamePieceBag> ScreenBag =
            AccessTools.FieldRefAccess<FlockadeGameScreen, FlockadeGamePieceBag>("_bag");

        private static readonly AccessTools.FieldRef<FlockadeGameScreen, FlockadeRoundCounter> ScreenRounds =
            AccessTools.FieldRefAccess<FlockadeGameScreen, FlockadeRoundCounter>("_roundCounter");

        private static readonly AccessTools.FieldRef<FlockadeRoundCounter, int> RoundCount =
            AccessTools.FieldRefAccess<FlockadeRoundCounter, int>("_count");

        private static bool _reportedFailure;

        internal static bool TryDescribe(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            try
            {
                var choice = selectable.GetComponentInParent<FlockadeGamePieceChoice>();
                if (choice != null && choice.Selectable == selectable)
                {
                    description = DescribeChoice(choice);
                    return Log("choice", description);
                }

                var tile = selectable.GetComponentInParent<FlockadeGameBoardTile>();
                if (tile != null && tile.Selectable == selectable)
                {
                    description = DescribeTile(tile);
                    return Log("tile", description);
                }

                var bag = selectable.GetComponentInParent<FlockadeGamePieceBag>();
                if (bag != null && bag.Selectable == selectable)
                {
                    description = Strings.Format("flockade.bag", bag.Count);
                    return Log("bag", description);
                }

                var item = selectable.GetComponentInParent<FlockadePieceItem>();
                if (item != null && item.Selectable == selectable && item.Data != null)
                {
                    description = item.Locked
                        ? Strings.Get("flockade.piece_locked")
                        : PieceText(item.Data, nullified: false, lore: true);
                    return Log("piece-item", description);
                }
            }
            catch (Exception e)
            {
                Report(e);
            }

            return false;
        }

        /// <summary>The whole board, the scores and the piece in hand, on the panel key.</summary>
        internal static bool TryDescribeBoard(UIMenuBase menu, out string description)
        {
            description = null;
            var screen = menu as FlockadeGameScreen ?? menu?.GetComponentInChildren<FlockadeGameScreen>();
            if (screen == null) return false;

            try
            {
                var board = ScreenBoard(screen);
                var player = ScreenPlayer(screen);
                if (board == null || player == null || player.Opponent == null) return false;

                var opponent = player.Opponent;
                var opponentName = PlayerName(opponent);
                var parts = new List<string>();

                var rounds = ScreenRounds(screen);
                var round = rounds != null ? RoundCount(rounds) : 0;
                if (round > 0) parts.Add(Strings.Format("flockade.round", round));
                parts.Add(Strings.Format("flockade.points", player.Points.Count, opponentName, opponent.Points.Count));
                parts.Add(FlockadeText.Rounds(
                    player.Victories.Count, opponentName, opponent.Victories.Count, player.Victories.Maximum));

                var tiles = board.GetTileCount(FlockadeGameBoardSide.Left);
                for (var i = 0; i < tiles; i++)
                {
                    var mine = board.GetTile(FlockadeGameBoardSide.Left, i);
                    var theirs = board.GetTile(FlockadeGameBoardSide.Right, i);
                    var line = Strings.Format("flockade.pair",
                        FlockadeText.Position(i, board.RowCount, tiles),
                        Short(mine) ?? Strings.Get("flockade.empty"),
                        Short(theirs) ?? Strings.Get("flockade.empty"));
                    var outcome = Outcome(mine, theirs);
                    if (outcome != null) line += ", " + FlockadeText.Prospect(outcome.Value);
                    parts.Add(line + ".");
                }

                var held = Held(board);
                if (held != null)
                    parts.Add(Strings.Format("flockade.in_hand", Short(held)));

                var bag = ScreenBag(screen);
                if (bag != null) parts.Add(Strings.Format("flockade.bag", bag.Count) + ".");

                description = string.Join(" ", parts.ToArray());
                Plugin.Log.LogInfo($"[flockade] board spoken=\"{description}\"");
                return true;
            }
            catch (Exception e)
            {
                Report(e);
                return false;
            }
        }

        private static string DescribeChoice(FlockadeGamePieceChoice choice)
        {
            var piece = choice.GamePiece;
            if (piece == null || piece.Configuration == null) return null;

            var text = PieceText(piece.Configuration, Nullified(piece), lore: true);
            var siblings = choice.transform.parent != null
                ? choice.transform.parent.GetComponentsInChildren<FlockadeGamePieceChoice>()
                : new FlockadeGamePieceChoice[0];

            var offered = new List<FlockadeGamePieceChoice>();
            foreach (var sibling in siblings)
            {
                if (sibling.GamePiece != null && sibling.GamePiece.Configuration != null)
                    offered.Add(sibling);
            }

            var position = offered.IndexOf(choice);
            return offered.Count > 1 && position >= 0
                ? text + " " + Strings.Format("flockade.choice_n", position + 1, offered.Count)
                : text;
        }

        private static string DescribeTile(FlockadeGameBoardTile tile)
        {
            var board = tile.GameBoard;
            var yours = tile.Side == FlockadeGameBoardSide.Left;
            var tiles = board.GetTileCount(tile.Side);
            var parts = new List<string>
            {
                FlockadeText.Tile(yours, FlockadeText.Position(tile.Index, board.RowCount, tiles), tile.Index + 1),
            };

            var opposing = board.GetOpposingTile(tile);
            var opposingPiece = Placed(opposing);
            var held = Held(board);

            if (held != null && tile.Selectable.interactable)
            {
                // Placing: the tile shows the held piece as a preview, so what matters is the
                // duel that piece would fight here.
                if (tile.Locked) parts.Add(Strings.Get("flockade.replacing"));
                parts.Add(Strings.Format("flockade.placing", Short(held)));
                parts.Add(Facing(opposingPiece));
                if (opposingPiece != null)
                {
                    var outcome = FlockadeText.Outcome(Kind(held), Kind(opposingPiece));
                    parts.Add(FlockadeText.Prospect(yours ? outcome : -outcome));
                }
            }
            else
            {
                var piece = Placed(tile);
                parts.Add(piece != null ? Short(piece) : Strings.Get("flockade.empty"));
                parts.Add(Facing(opposingPiece));
                var outcome = yours ? Outcome(tile, opposing) : Outcome(opposing, tile);
                if (outcome != null) parts.Add(FlockadeText.Prospect(outcome.Value));

                // Inspecting is how the opponent's pieces are read, so a placed piece's effect
                // follows the line.
                if (piece != null)
                    return string.Join(", ", parts.ToArray()) + ". " + Details(piece.Configuration, Nullified(piece));
            }

            return string.Join(", ", parts.ToArray()) + ".";
        }

        private static string Facing(FlockadeGamePiece opposing) =>
            opposing != null
                ? Strings.Format("flockade.against", Short(opposing))
                : Strings.Get("flockade.against_empty");

        /// <summary>"The Just, Sword. Effect. Beats Scribe, loses to Shield. Lore."</summary>
        internal static string PieceText(FlockadeGamePieceConfiguration configuration, bool nullified, bool lore)
        {
            var parts = new List<string>
            {
                Sentence(Short(configuration)),
                Details(configuration, nullified),
            };

            if (lore) parts.Add(Sentence(Translate(configuration.Description)));
            parts.RemoveAll(string.IsNullOrEmpty);
            return string.Join(" ", parts.ToArray());
        }

        /// <summary>"Effect. Beats Scribe, loses to Shield."</summary>
        private static string Details(FlockadeGamePieceConfiguration configuration, bool nullified)
        {
            var effect = Sentence(Effect(configuration, nullified, Translate(configuration.BaseConfiguration.KindName)));
            var matchup = FlockadeText.Matchup(Kind(configuration));
            return string.IsNullOrEmpty(effect) ? matchup : effect + " " + matchup;
        }

        /// <summary>
        /// The information panel's body, as <c>FlockadeGamePieceInformation</c> builds it: the
        /// blessing's description, or the kind's when there is no blessing, or "cursed" when the
        /// blessing was nullified; with the kind's name put in for <c>{[KIND]}</c>.
        /// </summary>
        private static string Effect(FlockadeGamePieceConfiguration configuration, bool nullified, string kind)
        {
            string text;
            if (nullified)
                text = ScriptLocalization.UI_Flockade_Blessing_Effects.Cursed;
            else
                text = LocalizationManager.GetTranslation(configuration.BlessingConfiguration != null
                    ? configuration.BlessingConfiguration.Description
                    : configuration.BaseConfiguration.KindDescription);

            if (string.IsNullOrEmpty(text)) return null;
            LocalizationManager.ApplyLocalizationParams(
                ref text, new Dictionary<string, object> { { "KIND", kind } }, false);
            return RichText.Clean(text);
        }

        /// <summary>A piece's name and kind, for lines that mention several pieces.</summary>
        internal static string Short(FlockadeGamePiece piece) =>
            piece == null ? null : Short(piece.Configuration);

        internal static string Short(FlockadeGamePieceConfiguration configuration) =>
            configuration == null
                ? null
                : FlockadeText.Piece(Translate(configuration.Name), Translate(configuration.BaseConfiguration.KindName));

        internal static string Short(FlockadeGameBoardTile tile) => Short(Placed(tile));

        /// <summary>The piece standing on a tile, or null. An unlocked tile can be showing a preview.</summary>
        internal static FlockadeGamePiece Placed(FlockadeGameBoardTile tile)
        {
            if (tile == null || !tile.Locked) return null;
            var piece = tile.GamePiece;
            return piece != null && piece.Configuration != null ? piece : null;
        }

        /// <summary>The duel between two tiles, from the left side: null while either is empty.</summary>
        internal static int? Outcome(FlockadeGameBoardTile left, FlockadeGameBoardTile right)
        {
            var mine = Placed(left);
            var theirs = Placed(right);
            if (mine == null || theirs == null) return null;
            return FlockadeText.Outcome(Kind(mine), Kind(theirs));
        }

        internal static FlockadeKind Kind(FlockadeGamePiece piece) => Kind(piece.Configuration);

        internal static FlockadeKind Kind(FlockadeGamePieceConfiguration configuration) =>
            (FlockadeKind)(int)configuration.BaseConfiguration.Kind;

        /// <summary>The piece the player has chosen and is placing, or null.</summary>
        private static FlockadeGamePieceConfiguration Held(FlockadeGameBoard board)
        {
            var player = board.GetPlayer(FlockadeGameBoardSide.Left);
            var choice = player != null ? SelectedChoice(player) : null;
            return choice != null && choice.GamePiece != null ? choice.GamePiece.Configuration : null;
        }

        /// <summary>True while this player has chosen a piece and not yet finished placing it.</summary>
        internal static bool IsPlacing(FlockadePlayerBase player) =>
            player != null && SelectedChoice(player) != null;

        private static bool Nullified(FlockadeGamePiece piece) =>
            piece.Blessing != null && piece.Blessing.Nullified;

        internal static string PlayerName(FlockadePlayerBase player) =>
            player == null ? string.Empty : Translate(player.Name);

        internal static string Translate(string term)
        {
            if (string.IsNullOrEmpty(term)) return string.Empty;
            var text = LocalizationManager.GetTranslation(term);
            return string.IsNullOrEmpty(text) ? string.Empty : RichText.Clean(text);
        }

        private static string Sentence(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            text = text.Trim();
            var last = text[text.Length - 1];
            return last == '.' || last == '!' || last == '?' ? text : text + ".";
        }

        private static bool Log(string what, string description)
        {
            if (description == null) return false;
            Plugin.Log.LogInfo($"[flockade] focus={what} spoken=\"{description}\"");
            return true;
        }

        internal static void Report(Exception e)
        {
            if (_reportedFailure) return;
            _reportedFailure = true;
            Plugin.Log.LogWarning($"[flockade] could not read the game: {e.Message}");
        }
    }
}
