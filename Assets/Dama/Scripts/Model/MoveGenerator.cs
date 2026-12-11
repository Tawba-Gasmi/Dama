using System.Collections.Generic;
using System.Linq;

namespace Dama.Model
{
    /// <summary>
    /// Calcule tous les coups légaux d'un joueur : coups simples et prises (y compris multiples,
    /// par une recherche récursive), puis applique « prise obligatoire » et « prise maximale ».
    /// </summary>
    public static class MoveGenerator
    {
        private static readonly (int dRow, int dCol)[] Directions = { (1, -1), (1, 1), (-1, -1), (-1, 1) };

        public static List<Move> GetLegalMoves(Board board, PieceColor player, RuleSet rules)
        {
            var captures = new List<Move>();
            var simples = new List<Move>();

            foreach (Square from in board.SquaresOf(player).ToList())
            {
                AddCaptures(board, from, rules, captures);
                AddSimpleMoves(board, from, rules, simples);
            }

            if (captures.Count == 0) return simples;

            if (rules.MaximumCapture)
            {
                int max = captures.Max(m => m.Captured.Count);
                captures = captures.Where(m => m.Captured.Count == max).ToList();
            }

            if (rules.MandatoryCapture) return captures;

            captures.AddRange(simples);
            return captures;
        }

        /// <summary>Tous les coups simples (sans prise) de la pièce en <paramref name="from"/>.</summary>
        public static void AddSimpleMoves(Board board, Square from, RuleSet rules, List<Move> result)
        {
            Piece piece = board.Get(from);
            if (piece == null) return;

            foreach (var (dRow, dCol) in Directions)
            {
                if (!piece.IsKing && dRow != piece.Color.ForwardDirection()) continue;

                Square to = from.Offset(dRow, dCol);
                while (board.IsInside(to) && board.IsEmpty(to))
                {
                    result.Add(Move.Simple(from, to));
                    if (!piece.IsKing || !rules.FlyingKings) break;
                    to = to.Offset(dRow, dCol);
                }
            }
        }

        /// <summary>Toutes les prises complètes (rafles qui ne peuvent plus continuer) de la pièce en <paramref name="from"/>.</summary>
        public static void AddCaptures(Board board, Square from, RuleSet rules, List<Move> result)
        {
            Piece piece = board.Get(from);
            if (piece == null) return;

            // La pièce quitte sa case pendant la recherche : elle peut repasser par sa case de départ.
            board.Set(from, null);
            try
            {
                var path = new List<Square>();
                var captured = new List<Square>();
                var capturedSet = new HashSet<Square>();
                Search(board, rules, from, from, piece.Color, piece.IsKing, path, captured, capturedSet, result);
            }
            finally
            {
                board.Set(from, piece);
            }
        }

        /// <summary>
        /// Recherche récursive. Les pièces déjà prises restent sur le plateau jusqu'à la fin du coup :
        /// elles bloquent le passage et ne peuvent pas être prises deux fois.
        /// </summary>
        private static void Search(Board board, RuleSet rules, Square origin, Square current, PieceColor color, bool isKing,
            List<Square> path, List<Square> captured, HashSet<Square> capturedSet, List<Move> result)
        {
            bool extended = false;
            int lastRow = board.PromotionRow(color);

            foreach (var (dRow, dCol) in Directions)
            {
                if (isKing && rules.FlyingKings)
                {
                    // Dame volante : glisser jusqu'à la première pièce rencontrée.
                    Square s = current.Offset(dRow, dCol);
                    while (board.IsInside(s) && board.IsEmpty(s)) s = s.Offset(dRow, dCol);
                    if (!board.IsInside(s)) continue;

                    Piece target = board.Get(s);
                    if (target.Color == color || capturedSet.Contains(s)) continue;

                    // Toutes les cases vides juste derrière sont des arrivées possibles.
                    Square land = s.Offset(dRow, dCol);
                    while (board.IsInside(land) && board.IsEmpty(land))
                    {
                        Recurse(board, rules, origin, land, s, color, true, path, captured, capturedSet, result);
                        extended = true;
                        land = land.Offset(dRow, dCol);
                    }
                }
                else
                {
                    // Pion (ou dame non volante) : saut par-dessus une pièce adjacente.
                    if (!isKing && !rules.MenCaptureBackward && dRow != color.ForwardDirection()) continue;

                    Square mid = current.Offset(dRow, dCol);
                    Square land = mid.Offset(dRow, dCol);
                    if (!board.IsInside(land) || !board.IsEmpty(land)) continue;

                    Piece target = board.Get(mid);
                    if (target == null || target.Color == color || capturedSet.Contains(mid)) continue;

                    bool becomesKing = isKing || (rules.PromoteDuringCapture && land.Row == lastRow);
                    Recurse(board, rules, origin, land, mid, color, becomesKing, path, captured, capturedSet, result);
                    extended = true;
                }
            }

            if (!extended && captured.Count > 0)
                result.Add(new Move(origin, path, captured));
        }

        private static void Recurse(Board board, RuleSet rules, Square origin, Square land, Square taken, PieceColor color, bool isKing,
            List<Square> path, List<Square> captured, HashSet<Square> capturedSet, List<Move> result)
        {
            path.Add(land);
            captured.Add(taken);
            capturedSet.Add(taken);

            Search(board, rules, origin, land, color, isKing, path, captured, capturedSet, result);

            path.RemoveAt(path.Count - 1);
            captured.RemoveAt(captured.Count - 1);
            capturedSet.Remove(taken);
        }
    }
}
