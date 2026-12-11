using System.Collections.Generic;
using System.Linq;

namespace Dama.Model
{
    /// <summary>
    /// Un coup : la case de départ, les cases d'arrivée successives (une seule pour un coup simple,
    /// plusieurs pour une prise multiple) et les cases des pièces prises.
    /// </summary>
    public sealed class Move
    {
        public Square From { get; }
        public IReadOnlyList<Square> Path { get; }
        public IReadOnlyList<Square> Captured { get; }

        public Square To => Path[Path.Count - 1];
        public bool IsCapture => Captured.Count > 0;

        public Move(Square from, IEnumerable<Square> path, IEnumerable<Square> captured)
        {
            From = from;
            Path = path.ToList();
            Captured = captured?.ToList() ?? new List<Square>();
        }

        public static Move Simple(Square from, Square to) => new Move(from, new[] { to }, null);

        public bool SameAs(Move other)
            => other != null && From == other.From && Path.SequenceEqual(other.Path);

        /// <summary>Notation : "c3-d4" pour un coup simple, "c3xe5xg7" pour une prise.</summary>
        public override string ToString()
        {
            if (!IsCapture) return $"{From}-{To}";
            return From + string.Concat(Path.Select(s => "x" + s));
        }
    }
}
