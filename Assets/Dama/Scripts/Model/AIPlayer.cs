using System;
using System.Collections.Generic;
using System.Linq;

namespace Dama.Model
{
    /// <summary>
    /// Adversaire ordinateur : minimax avec élagage alpha-bêta.
    /// Évaluation : matériel (une dame vaut 3 pions) et avancement des pions.
    /// </summary>
    public sealed class AIPlayer
    {
        private const int ManValue = 100;
        private const int KingValue = 300;
        private const int AdvanceBonus = 3;
        private const int WinScore = 1_000_000;

        private readonly RuleSet _rules;
        private readonly Random _random;

        public int Depth { get; set; }

        /// <summary>Nombre de positions évaluées lors du dernier calcul (pour le rapport).</summary>
        public int NodesVisited { get; private set; }

        public AIPlayer(RuleSet rules, int depth = 4, int seed = 12345)
        {
            _rules = rules;
            Depth = Math.Max(1, depth);
            _random = new Random(seed);
        }

        /// <summary>Choisit un coup pour <paramref name="player"/>. Travaille sur une copie du plateau.</summary>
        public Move ChooseMove(Board original, PieceColor player)
        {
            Board board = original.Clone();
            NodesVisited = 0;

            List<Move> moves = MoveGenerator.GetLegalMoves(board, player, _rules);
            if (moves.Count == 0) return null;
            if (moves.Count == 1) return moves[0];

            // Mélange avec graine : à égalité, l'ordinateur ne joue pas toujours le même coup.
            moves = moves.OrderBy(_ => _random.Next()).ToList();

            Move best = moves[0];
            int bestScore = int.MinValue;
            int alpha = int.MinValue + 1;
            int beta = int.MaxValue;

            foreach (Move move in moves)
            {
                AppliedMove applied = MoveApplier.Apply(board, move, _rules);
                int score = -Negamax(board, player.Opponent(), Depth - 1, -beta, -alpha, 1);
                MoveApplier.Undo(board, applied);

                if (score > bestScore)
                {
                    bestScore = score;
                    best = move;
                }
                alpha = Math.Max(alpha, score);
            }
            return best;
        }

        private int Negamax(Board board, PieceColor player, int depth, int alpha, int beta, int ply)
        {
            NodesVisited++;
            List<Move> moves = MoveGenerator.GetLegalMoves(board, player, _rules);

            // Sans coup légal, le joueur a perdu. Plus c'est proche, pire c'est.
            if (moves.Count == 0) return -WinScore + ply;
            if (depth <= 0) return Evaluate(board, player);

            // Examiner d'abord les prises : l'élagage coupe plus tôt.
            moves.Sort((a, b) => b.Captured.Count.CompareTo(a.Captured.Count));

            int best = int.MinValue + 1;
            foreach (Move move in moves)
            {
                AppliedMove applied = MoveApplier.Apply(board, move, _rules);
                int score = -Negamax(board, player.Opponent(), depth - 1, -beta, -alpha, ply + 1);
                MoveApplier.Undo(board, applied);

                if (score > best) best = score;
                if (best > alpha) alpha = best;
                if (alpha >= beta) break;
            }
            return best;
        }

        /// <summary>Score de la position du point de vue de <paramref name="player"/>.</summary>
        public int Evaluate(Board board, PieceColor player)
        {
            int score = 0;
            for (int row = 0; row < board.Size; row++)
            {
                for (int col = 0; col < board.Size; col++)
                {
                    Piece p = board.Get(new Square(row, col));
                    if (p == null) continue;

                    int value;
                    if (p.IsKing)
                        value = KingValue;
                    else
                    {
                        int advance = p.Color == PieceColor.White ? row : board.Size - 1 - row;
                        value = ManValue + advance * AdvanceBonus;
                    }
                    score += p.Color == player ? value : -value;
                }
            }
            return score;
        }
    }
}
