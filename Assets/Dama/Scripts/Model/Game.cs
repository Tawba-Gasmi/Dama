using System;
using System.Collections.Generic;
using System.Linq;

namespace Dama.Model
{
    /// <summary>
    /// Une partie : joueur courant, application des coups légaux, promotion, fin de partie et annulation.
    /// Classe C# simple, sans Unity : la vue écoute ses événements.
    /// </summary>
    public sealed class Game
    {
        private readonly MoveHistory _history = new MoveHistory();
        private List<Move> _legalMoves = new List<Move>();

        public RuleSet Rules { get; }
        public Board Board { get; private set; }
        public PieceColor CurrentPlayer { get; private set; }
        public GameState State { get; private set; }

        /// <summary>Nombre de demi-coups de dames consécutifs sans prise ni mouvement de pion.</summary>
        public int QuietKingMoves { get; private set; }

        public MoveHistory History => _history;
        public IReadOnlyList<Move> LegalMoves => _legalMoves;
        public bool IsOver => State != GameState.Playing;

        /// <summary>Un coup vient d'être joué.</summary>
        public event Action<AppliedMove> MoveApplied;
        /// <summary>Un coup vient d'être annulé.</summary>
        public event Action<AppliedMove> MoveUndone;
        /// <summary>C'est au tour de ce joueur.</summary>
        public event Action<PieceColor> TurnChanged;
        /// <summary>La partie est terminée.</summary>
        public event Action<GameState> GameEnded;
        /// <summary>Une nouvelle partie commence (plateau entièrement remplacé).</summary>
        public event Action GameReset;

        public Game(RuleSet rules)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Board = Board.CreateInitial(rules);
            CurrentPlayer = rules.FirstPlayer;
            Refresh();
        }

        /// <summary>Partie à partir d'une position préparée (tests).</summary>
        public Game(RuleSet rules, Board board, PieceColor toMove)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Board = board ?? throw new ArgumentNullException(nameof(board));
            CurrentPlayer = toMove;
            Refresh();
        }

        public void NewGame()
        {
            Board = Board.CreateInitial(Rules);
            CurrentPlayer = Rules.FirstPlayer;
            QuietKingMoves = 0;
            State = GameState.Playing;
            _history.Clear();
            Refresh();
            GameReset?.Invoke();
            TurnChanged?.Invoke(CurrentPlayer);
        }

        /// <summary>Les coups légaux de la pièce sur cette case (vide si ce n'est pas son tour).</summary>
        public IEnumerable<Move> MovesFrom(Square from) => _legalMoves.Where(m => m.From == from);

        /// <summary>Le coup légal qui va de <paramref name="from"/> à <paramref name="to"/>, ou null.</summary>
        public Move FindMove(Square from, Square to)
            => _legalMoves.Where(m => m.From == from && m.To == to)
                          .OrderByDescending(m => m.Captured.Count)
                          .FirstOrDefault();

        public bool TryApply(Move move)
        {
            if (IsOver || move == null) return false;

            Move legal = _legalMoves.FirstOrDefault(m => m.SameAs(move));
            if (legal == null) return false;

            Piece moving = Board.Get(legal.From);
            int quietBefore = QuietKingMoves;
            bool wasKing = moving.IsKing;

            AppliedMove applied = MoveApplier.Apply(Board, legal, Rules);
            _history.Push(new HistoryEntry(CurrentPlayer, applied, quietBefore));

            QuietKingMoves = (legal.IsCapture || !wasKing) ? 0 : QuietKingMoves + 1;

            PieceColor mover = CurrentPlayer;
            CurrentPlayer = mover.Opponent();
            Refresh();

            MoveApplied?.Invoke(applied);

            if (IsOver) GameEnded?.Invoke(State);
            else TurnChanged?.Invoke(CurrentPlayer);
            return true;
        }

        public bool Undo()
        {
            if (!_history.TryPop(out HistoryEntry entry)) return false;

            MoveApplier.Undo(Board, entry.Applied);
            CurrentPlayer = entry.Player;
            QuietKingMoves = entry.QuietMovesBefore;
            State = GameState.Playing;
            Refresh();

            MoveUndone?.Invoke(entry.Applied);
            TurnChanged?.Invoke(CurrentPlayer);
            return true;
        }

        /// <summary>Recalcule les coups légaux et l'état de la partie.</summary>
        private void Refresh()
        {
            _legalMoves = MoveGenerator.GetLegalMoves(Board, CurrentPlayer, Rules);

            if (_legalMoves.Count == 0)
                // Un joueur sans coup légal perd, même s'il lui reste des pièces.
                State = CurrentPlayer == PieceColor.White ? GameState.BlackWon : GameState.WhiteWon;
            else if (Rules.DrawAfterKingMovesWithoutCapture > 0 && QuietKingMoves >= Rules.DrawAfterKingMovesWithoutCapture)
                State = GameState.Draw;
            else
                State = GameState.Playing;
        }
    }
}
