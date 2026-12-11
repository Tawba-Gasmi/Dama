using System;

namespace Dama.Model
{
    /// <summary>Une case du plateau (rangée, colonne). Rangée 0 = côté des blancs.</summary>
    public readonly struct Square : IEquatable<Square>
    {
        public readonly int Row;
        public readonly int Col;

        public Square(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public Square Offset(int dRow, int dCol) => new Square(Row + dRow, Col + dCol);

        public bool Equals(Square other) => Row == other.Row && Col == other.Col;
        public override bool Equals(object obj) => obj is Square other && Equals(other);
        public override int GetHashCode() => Row * 397 ^ Col;
        public static bool operator ==(Square a, Square b) => a.Equals(b);
        public static bool operator !=(Square a, Square b) => !a.Equals(b);

        /// <summary>Notation simple : colonne en lettre, rangée en chiffre (a1 en bas à gauche).</summary>
        public override string ToString() => $"{(char)('a' + Col)}{Row + 1}";
    }
}
