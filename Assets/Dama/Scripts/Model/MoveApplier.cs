using System;
using System.Collections.Generic;

namespace Dama.Model
{
    /// <summary>Joue et annule un coup sur un plateau. Ne vérifie pas la légalité : c'est le rôle de Game.</summary>
    public static class MoveApplier
    {
        public static AppliedMove Apply(Board board, Move move, RuleSet rules)
        {
            Piece piece = board.Get(move.From)
                ?? throw new InvalidOperationException($"Aucune pièce en {move.From} pour jouer {move}.");

            var captured = new List<CapturedPiece>(move.Captured.Count);
            foreach (Square s in move.Captured)
            {
                Piece taken = board.Get(s);
                if (taken == null)
                    throw new InvalidOperationException($"Aucune pièce à prendre en {s} pour le coup {move}.");
                captured.Add(new CapturedPiece(s, taken));
                board.Set(s, null);
            }

            board.Set(move.From, null);
            board.Set(move.To, piece);

            bool promoted = false;
            if (!piece.IsKing && ShouldPromote(board, move, piece.Color, rules))
            {
                piece.IsKing = true;
                promoted = true;
            }

            return new AppliedMove(move, piece, promoted, captured);
        }

        public static void Undo(Board board, AppliedMove applied)
        {
            Move move = applied.Move;
            Piece piece = board.Get(move.To);
            board.Set(move.To, null);
            board.Set(move.From, piece);
            if (applied.WasPromoted) piece.IsKing = false;
            foreach (CapturedPiece c in applied.CapturedPieces)
                board.Set(c.Square, c.Piece);
        }

        private static bool ShouldPromote(Board board, Move move, PieceColor color, RuleSet rules)
        {
            int lastRow = board.PromotionRow(color);
            if (move.To.Row == lastRow) return true;
            if (!rules.PromoteDuringCapture) return false;
            foreach (Square s in move.Path)
                if (s.Row == lastRow) return true;
            return false;
        }
    }
}
