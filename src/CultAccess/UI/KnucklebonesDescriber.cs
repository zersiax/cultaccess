using System;
using System.Collections.Generic;
using System.Text;
using CultAccess.Localization;
using HarmonyLib;
using KnuckleBones;
using Lamb.UI;
using src.UI.Menus;
using UnityEngine;
using UnityEngine.UI;

namespace CultAccess.UI
{
    /// <summary>
    /// Knucklebones, which until now had no way in at all.
    ///
    /// The board *is* the game. Each side has three columns of up to three dice; a die placed
    /// in a column scores its face value times however many dice in that column share it, so
    /// three fours are worth thirty-six rather than twelve — and placing it destroys every die
    /// of the same value in the column facing it. None of that is text. A screen reader landing
    /// on a column reads a button with no name.
    ///
    /// The good news, found by reading `KBPlayer.Configure`: the tub buttons are
    /// `_diceTubs[i].GetComponent&lt;MMButton&gt;()`, so the button and the column are the same
    /// GameObject, and selection runs through `UINavigatorNew` — which this mod already hooks.
    /// Focus therefore reaches every column already and only needed something worth saying.
    ///
    /// **What it says is the consequence, not just the contents.** Knowing a column holds two
    /// fours is the smaller half; what decides the move is what happens if the die in hand goes
    /// there. Both halves are computed from the game's own rule — `NumMatchingDice` and the
    /// `value × count` sum out of `UpdateScore` — rather than from a parallel model, so the
    /// number spoken is the number that will appear.
    /// </summary>
    internal static class KnucklebonesDescriber
    {
        private static readonly AccessTools.FieldRef<KBGameScreen, Transform> DiceContainerRef =
            ContainerField();

        private static bool _reportedFailure;

        /// <summary>
        /// One column, with what placing the held die there would do. Claims only the tub
        /// buttons; everything else on the screen is ordinary text the generic reader handles.
        /// </summary>
        internal static bool TryDescribe(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            var tub = selectable.GetComponent<KBDiceTub>();
            if (tub == null) return false;

            try
            {
                var owner = tub.GetComponentInParent<KBPlayerBase>();
                var index = IndexOf(owner, tub);
                var parts = new List<string>(4)
                {
                    index < 0
                        ? Strings.Get("kb.column")
                        : Strings.Format("kb.column_n", index + 1),
                    Contents(tub),
                };

                if (tub.Score > 0) parts.Add(Strings.Format("kb.score", tub.Score));

                var held = HeldDieValue(tub);
                if (held > 0) parts.Add(Placement(tub, held));

                description = string.Join(", ", parts.ToArray());
                Plugin.Log.LogInfo(
                    $"[knucklebones] column={index + 1} dice={Values(tub)} score={tub.Score} " +
                    $"held={held} spoken=\"{description}\"");
                return true;
            }
            catch (Exception e)
            {
                Report(e);
                return false;
            }
        }

        /// <summary>
        /// The whole board on the panel key. Six columns and two totals is more than anyone
        /// holds in their head between turns, and the alternative is arrowing every column to
        /// rebuild a picture the opponent can simply see.
        /// </summary>
        internal static bool TryDescribeBoard(UIMenuBase menu, out string description)
        {
            description = null;

            var screen = menu as KBGameScreen ?? menu?.GetComponentInChildren<KBGameScreen>();
            if (screen == null) return false;

            try
            {
                var player = screen.GetComponentInChildren<KBPlayer>();
                var opponent = screen.Opponent;
                if (player == null && opponent == null) return false;

                var parts = new List<string>(2);
                if (player != null) parts.Add(Side(Strings.Get("kb.you"), player));
                if (opponent != null) parts.Add(Side(Strings.Get("kb.opponent"), opponent));

                var held = player != null ? HeldDie(screen, player) : 0;
                if (held > 0) parts.Add(Strings.Format("kb.in_hand", held));

                description = string.Join(" ", parts.ToArray());
                Plugin.Log.LogInfo($"[knucklebones] board spoken=\"{description}\"");
                return true;
            }
            catch (Exception e)
            {
                Report(e);
                return false;
            }
        }

        private static string Side(string who, KBPlayerBase side)
        {
            var builder = new StringBuilder();
            builder.Append(Strings.Format("kb.side", who, side.Score));

            var tubs = side.DiceTubs;
            if (tubs == null) return builder.ToString();

            for (var i = 0; i < tubs.Count; i++)
            {
                builder.Append(' ');
                builder.Append(Strings.Format("kb.column_n", i + 1));
                builder.Append(", ");
                builder.Append(Contents(tubs[i]));
                builder.Append('.');
            }

            return builder.ToString();
        }

        /// <summary>
        /// The dice in a column, spoken as values rather than as a count, because which values
        /// are present is what decides both the multiplier and what the opponent can destroy.
        /// </summary>
        private static string Contents(KBDiceTub tub)
        {
            var dice = tub.Dice;
            if (dice == null || dice.Count == 0) return Strings.Get("kb.empty");

            var values = new List<string>(dice.Count);
            foreach (var die in dice)
            {
                if (die != null) values.Add(die.Num.ToString());
            }

            return values.Count == 0
                ? Strings.Get("kb.empty")
                : string.Join(" ", values.ToArray());
        }

        private static string Values(KBDiceTub tub) => Contents(tub).Replace(' ', '+');

        /// <summary>
        /// What placing the held die here would do: the score this column would end on, and
        /// how many of the opponent's dice it would take with it.
        ///
        /// A full column is the one case where the answer is "nothing", and saying so plainly
        /// is better than reading a move that cannot be made.
        /// </summary>
        private static string Placement(KBDiceTub tub, int value)
        {
            var dice = tub.Dice;
            if (dice != null && dice.Count >= 3) return Strings.Get("kb.full");

            var after = ScoreWith(tub, value);
            var destroyed = tub.OpponentTub == null ? 0 : tub.OpponentTub.NumMatchingDice(value);

            if (destroyed <= 0) return Strings.Format("kb.place", value, after);

            return Strings.Format(
                destroyed == 1 ? "kb.place_destroys_one" : "kb.place_destroys",
                value, after, destroyed);
        }

        /// <summary>
        /// The column's score if the die were added, by the game's own rule out of
        /// <c>UpdateScore</c>: every die counts its face value times how many dice in the
        /// column share that value.
        /// </summary>
        private static int ScoreWith(KBDiceTub tub, int value)
        {
            var counts = new Dictionary<int, int>();
            var dice = tub.Dice;
            if (dice != null)
            {
                foreach (var die in dice)
                {
                    if (die == null) continue;
                    counts.TryGetValue(die.Num, out var seen);
                    counts[die.Num] = seen + 1;
                }
            }

            counts.TryGetValue(value, out var existing);
            counts[value] = existing + 1;

            var total = 0;
            foreach (var pair in counts) total += pair.Key * pair.Value * pair.Value;
            return total;
        }

        private static int IndexOf(KBPlayerBase owner, KBDiceTub tub)
        {
            var tubs = owner?.DiceTubs;
            if (tubs == null) return -1;

            for (var i = 0; i < tubs.Count; i++)
            {
                if (ReferenceEquals(tubs[i], tub)) return i;
            }

            return -1;
        }

        private static int HeldDieValue(KBDiceTub tub)
        {
            var screen = tub.GetComponentInParent<KBGameScreen>();
            var owner = tub.GetComponentInParent<KBPlayerBase>();
            return screen == null ? 0 : HeldDie(screen, owner);
        }

        /// <summary>
        /// The die waiting to be placed.
        ///
        /// It is a local variable inside the turn coroutine, so there is no field to read. It
        /// is instantiated into the screen's dice container, though, and a die that has been
        /// placed belongs to a column — so the one in the container that no column claims is
        /// the one in hand.
        /// </summary>
        private static int HeldDie(KBGameScreen screen, KBPlayerBase owner)
        {
            if (DiceContainerRef == null) return 0;

            var container = DiceContainerRef(screen);
            if (container == null) return 0;

            var placed = new HashSet<Dice>();
            Collect(placed, screen.GetComponentInChildren<KBPlayer>());
            Collect(placed, screen.Opponent);
            Collect(placed, owner);

            foreach (var die in container.GetComponentsInChildren<Dice>())
            {
                if (die == null || placed.Contains(die)) continue;
                if (die.Num > 0) return die.Num;
            }

            return 0;
        }

        private static void Collect(HashSet<Dice> into, KBPlayerBase side)
        {
            var tubs = side?.DiceTubs;
            if (tubs == null) return;

            foreach (var tub in tubs)
            {
                var dice = tub?.Dice;
                if (dice == null) continue;
                foreach (var die in dice)
                {
                    if (die != null) into.Add(die);
                }
            }
        }

        private static AccessTools.FieldRef<KBGameScreen, Transform> ContainerField()
        {
            try
            {
                return AccessTools.FieldRefAccess<KBGameScreen, Transform>("_diceContainer");
            }
            catch (Exception e)
            {
                // Without it the columns still read; only the held die goes unspoken.
                Plugin.Log.LogWarning($"[knucklebones] dice container not found: {e.Message}");
                return null;
            }
        }

        private static void Report(Exception e)
        {
            if (_reportedFailure) return;

            _reportedFailure = true;
            Plugin.Log.LogWarning($"Could not read the knucklebones board: {e.Message}");
        }
    }
}
