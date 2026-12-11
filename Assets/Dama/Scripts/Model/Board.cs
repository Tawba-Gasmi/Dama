using System;
using System.Collections.Generic;
using System.Text;

namespace Dama.Model
{
    /// <summary>
    /// Le plateau : un tableau Piece[,] indexé [rangée, colonne], null pour une case vide.
    /// Seules les cases foncées (rangée + colonne paire) sont jouables ; a1 est foncée.
    /// </summary>
    public sealed class Board
    {
        private readonly Piece[,] _cells;

        public int Size { get; }

        public Board(int size)
        {
            if (size < 4 || size % 2 != 0)
                throw new ArgumentException($"Taille de plateau invalide : {size} (nombre pair ≥ 4 attendu).");
            Size = size;
            _cells = new Piece[size, size];
        }

        /// <summary>Position de départ selon le jeu de règles.</summary>
        public static Board CreateInitial(RuleSet rules)
        {
            if (rules.RowsOfPieces * 2 >= rules.BoardSize)
                throw new ArgumentException("Trop de rangées de pions pour cette taille de plateau.");

            var board = new Board(rules.BoardSize);
            for (int row = 0; row < board.Size; row++)
            {
                for (int col = 0; col < board.Size; col++)
                {
                    if (!IsPlayable(row, col)) continue;
                    if (row < rules.RowsOfPieces)
                        board._cells[row, col] = new Piece(PieceColor.White);
                    else if (row >= board.Size - rules.RowsOfPieces)
                        board._cells[row, col] = new Piece(PieceColor.Black);
                }
            }
            return board;
        }

        /// <summary>
        /// Construit un plateau à partir de lignes de texte, de la rangée du haut à celle du bas.
        /// '.' vide, 'w' pion blanc, 'W' dame blanche, 'b' pion noir, 'B' dame noire. Utile pour les tests.
        /// </summary>
        public static Board Parse(params string[] rowsTopToBottom)
        {
            int size = rowsTopToBottom.Length;
            var board = new Board(size);
            for (int i = 0; i < size; i++)
            {
                string line = rowsTopToBottom[i].Replace(" ", "");
                if (line.Length != size)
                    throw new ArgumentException($"La ligne {i} doit contenir {size} cases : \"{line}\".");
                int row = size - 1 - i;
                for (int col = 0; col < size; col++)
                {
                    char c = line[col];
                    Piece piece = c switch
                    {
                        'w' => new Piece(PieceColor.White),
                        'W' => new Piece(PieceColor.White, true),
                        'b' => new Piece(PieceColor.Black),
                        'B' => new Piece(PieceColor.Black, true),
                        _ => null
                    };
                    if (piece != null && !IsPlayable(row, col))
                        throw new ArgumentException($"Pièce sur une case claire en {new Square(row, col)}.");
                    board._cells[row, col] = piece;
                }
            }
            return board;
        }

        public static bool IsPlayable(int row, int col) => (row + col) % 2 == 0;
        public static bool IsPlayable(Square s) => IsPlayable(s.Row, s.Col);

        public bool IsInside(Square s) => s.Row >= 0 && s.Row < Size && s.Col >= 0 && s.Col < Size;

        public Piece Get(Square s) => _cells[s.Row, s.Col];
        public void Set(Square s, Piece piece) => _cells[s.Row, s.Col] = piece;

        public bool IsEmpty(Square s) => _cells[s.Row, s.Col] == null;

        /// <summary>Dernière rangée pour un camp : là où ses pions deviennent dames.</summary>
        public int PromotionRow(PieceColor color) => color == PieceColor.White ? Size - 1 : 0;

        public IEnumerable<Square> SquaresOf(PieceColor color)
        {
            for (int row = 0; row < Size; row++)
                for (int col = 0; col < Size; col++)
                {
                    Piece p = _cells[row, col];
                    if (p != null && p.Color == color) yield return new Square(row, col);
                }
        }

        public int Count(PieceColor color)
        {
            int n = 0;
            foreach (var _ in SquaresOf(color)) n++;
            return n;
        }

        public Board Clone()
        {
            var copy = new Board(Size);
            for (int row = 0; row < Size; row++)
                for (int col = 0; col < Size; col++)
                    copy._cells[row, col] = _cells[row, col]?.Clone();
            return copy;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int row = Size - 1; row >= 0; row--)
            {
                for (int col = 0; col < Size; col++)
                {
                    Piece p = _cells[row, col];
                    sb.Append(p == null ? '.' : p.Color == PieceColor.White ? (p.IsKing ? 'W' : 'w') : (p.IsKing ? 'B' : 'b'));
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
