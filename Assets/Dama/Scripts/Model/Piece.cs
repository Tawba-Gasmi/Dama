namespace Dama.Model
{
    /// <summary>Une pièce : un pion ou une dame d'une couleur.</summary>
    public sealed class Piece
    {
        public PieceColor Color { get; }
        public bool IsKing { get; set; }

        public Piece(PieceColor color, bool isKing = false)
        {
            Color = color;
            IsKing = isKing;
        }

        public Piece Clone() => new Piece(Color, IsKing);

        public override string ToString() => (Color == PieceColor.White ? "B" : "N") + (IsKing ? "D" : "p");
    }
}
