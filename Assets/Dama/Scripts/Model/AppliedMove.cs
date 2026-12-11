using System.Collections.Generic;

namespace Dama.Model
{
    /// <summary>Une pièce retirée du plateau par une prise, avec sa case, pour pouvoir la remettre.</summary>
    public sealed class CapturedPiece
    {
        public Square Square { get; }
        public Piece Piece { get; }

        public CapturedPiece(Square square, Piece piece)
        {
            Square = square;
            Piece = piece;
        }
    }

    /// <summary>Ce qui a réellement changé sur le plateau quand un coup a été joué : de quoi l'annuler.</summary>
    public sealed class AppliedMove
    {
        public Move Move { get; }
        public Piece MovedPiece { get; }
        public bool WasPromoted { get; }
        public IReadOnlyList<CapturedPiece> CapturedPieces { get; }

        public AppliedMove(Move move, Piece movedPiece, bool wasPromoted, IReadOnlyList<CapturedPiece> capturedPieces)
        {
            Move = move;
            MovedPiece = movedPiece;
            WasPromoted = wasPromoted;
            CapturedPieces = capturedPieces;
        }
    }
}
