using Dama.Model;

namespace Dama.Tests
{
    /// <summary>Petits outils pour préparer des positions à la main dans les tests.</summary>
    internal static class TestBoards
    {
        /// <summary>"c3" → Square(rangée 2, colonne 2).</summary>
        public static Square Sq(string name)
        {
            int col = name[0] - 'a';
            int row = int.Parse(name.Substring(1)) - 1;
            return new Square(row, col);
        }

        public static Board Empty(int size = 10) => new Board(size);

        public static Board With(this Board board, string square, PieceColor color, bool king = false)
        {
            board.Set(Sq(square), new Piece(color, king));
            return board;
        }

        public static Board W(this Board b, string s) => b.With(s, PieceColor.White);
        public static Board WK(this Board b, string s) => b.With(s, PieceColor.White, true);
        public static Board B(this Board b, string s) => b.With(s, PieceColor.Black);
        public static Board BK(this Board b, string s) => b.With(s, PieceColor.Black, true);
    }
}
