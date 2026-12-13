using CultAccess.Localization;

namespace CultAccess.UI
{
    /// <summary>The four kinds of Flockade piece, in the game's own order (<c>FlockadeGamePiece.Kind</c>).</summary>
    public enum FlockadeKind
    {
        Shield = 0,
        Scribe = 1,
        Sword = 2,
        Shepherd = 3,
    }

    /// <summary>
    /// Flockade's rules and wording, kept free of the game so they are tested without it.
    ///
    /// The rule is the game's <c>FlockadeVirtualGamePiece.Fight</c>: the same kind ties, a
    /// Shepherd loses to every other kind, and otherwise a piece wins when its kind is the next
    /// one after its opponent's in Shield, Scribe, Sword order, wrapping round. So Scribe beats
    /// Shield, Sword beats Scribe and Shield beats Sword. Blessings can override a duel; this is
    /// the rule before them, which is also what the board highlights while pieces are placed.
    ///
    /// Positions follow the board's grid: tile <c>index</c> sits in column
    /// <c>index / rows</c> and row <c>index % rows</c>, and column 0 is the front line, next to
    /// the middle of the board, on both sides (<c>FlockadeGameBoard.EnumerateInWave</c> and the
    /// front and back line indicators). A tile duels the tile with the same index opposite, and
    /// its number on the board is <c>index + 1</c>, the order duels run in.
    /// </summary>
    public static class FlockadeText
    {
        /// <summary>1 when <paramref name="mine"/> wins, 0 for a tie, -1 when it loses.</summary>
        public static int Outcome(FlockadeKind mine, FlockadeKind theirs)
        {
            if (mine == theirs) return 0;
            if (mine == FlockadeKind.Shepherd) return -1;
            if (theirs == FlockadeKind.Shepherd) return 1;
            return (int)mine == ((int)theirs + 1) % 3 ? 1 : -1;
        }

        /// <summary>The kind this one beats. Not meaningful for a Shepherd.</summary>
        public static FlockadeKind Beats(FlockadeKind kind) => (FlockadeKind)(((int)kind + 2) % 3);

        /// <summary>The kind this one loses to. Not meaningful for a Shepherd.</summary>
        public static FlockadeKind LosesTo(FlockadeKind kind) => (FlockadeKind)(((int)kind + 1) % 3);

        public static string KindWord(FlockadeKind kind)
        {
            switch (kind)
            {
                case FlockadeKind.Shield: return Strings.Get("flockade.kind.shield");
                case FlockadeKind.Scribe: return Strings.Get("flockade.kind.scribe");
                case FlockadeKind.Sword: return Strings.Get("flockade.kind.sword");
                default: return Strings.Get("flockade.kind.shepherd");
            }
        }

        /// <summary>"Beats Sword, loses to Scribe." The game shows this only as a diagram.</summary>
        public static string Matchup(FlockadeKind kind) =>
            kind == FlockadeKind.Shepherd
                ? Strings.Get("flockade.matchup_shepherd")
                : Strings.Format("flockade.matchup", KindWord(Beats(kind)), KindWord(LosesTo(kind)));

        /// <summary>"front top", "back bottom": where a tile is on its side of the board.</summary>
        public static string Position(int index, int rows, int tiles)
        {
            if (rows < 1) rows = 1;
            var columns = tiles / rows;
            if (columns < 1) columns = 1;

            var column = ColumnWord(index / rows, columns);
            var row = RowWord(index % rows, rows);
            if (column != null && row != null) return Strings.Format("flockade.pos.both", column, row);
            return column ?? row ?? Strings.Format("flockade.pos.tile", index + 1);
        }

        private static string ColumnWord(int column, int columns)
        {
            if (columns == 1) return null;
            if (column == 0) return Strings.Get("flockade.pos.front");
            if (column == columns - 1) return Strings.Get("flockade.pos.back");
            return columns == 3
                ? Strings.Get("flockade.pos.middle")
                : Strings.Format("flockade.pos.line", column + 1);
        }

        private static string RowWord(int row, int rows)
        {
            if (rows == 1) return null;
            if (row == 0) return Strings.Get("flockade.pos.top");
            if (row == rows - 1) return Strings.Get("flockade.pos.bottom");
            return rows == 3
                ? Strings.Get("flockade.pos.middle")
                : Strings.Format("flockade.pos.row", row + 1);
        }

        /// <summary>"Your front top, duel 1" or "Their back bottom, duel 4".</summary>
        public static string Tile(bool yours, string position, int duel) =>
            Strings.Format(yours ? "flockade.tile_yours" : "flockade.tile_theirs", position, duel);

        /// <summary>What a duel would do, from the player's side.</summary>
        public static string Prospect(int outcome) =>
            Strings.Get(outcome > 0 ? "flockade.you_would_win" : outcome < 0 ? "flockade.you_would_lose" : "flockade.would_tie");

        /// <summary>
        /// A resolved duel, from the player's side: 1 won, -1 lost, 0 tied, null when a side
        /// had nothing on it.
        /// </summary>
        public static string Duel(int number, string mine, string theirs, int? outcome)
        {
            if (outcome == null || mine == null || theirs == null)
                return Strings.Format("flockade.duel_none", number);
            if (outcome > 0) return Strings.Format("flockade.duel_won", number, mine, theirs);
            if (outcome < 0) return Strings.Format("flockade.duel_lost", number, mine, theirs);
            return Strings.Format("flockade.duel_tied", number, mine, theirs);
        }

        /// <summary>"Rounds won: you 1, Ratau 0, first to 2."</summary>
        public static string Rounds(int mine, string opponent, int theirs, int needed) =>
            Strings.Format("flockade.rounds", mine, opponent, theirs, needed);

        /// <summary>A piece's name with its kind, unless the name already is the kind.</summary>
        public static string Piece(string name, string kind)
        {
            if (string.IsNullOrEmpty(kind) || string.Equals(name, kind, System.StringComparison.OrdinalIgnoreCase))
                return name;
            return string.IsNullOrEmpty(name) ? kind : Strings.Format("flockade.piece", name, kind);
        }
    }
}
