using System.Collections.Generic;
using System.Linq;

namespace Dama.Model
{
    /// <summary>Une entrée de l'historique : le coup joué et l'état nécessaire pour revenir en arrière.</summary>
    public sealed class HistoryEntry
    {
        public PieceColor Player { get; }
        public AppliedMove Applied { get; }
        public int QuietMovesBefore { get; }

        public HistoryEntry(PieceColor player, AppliedMove applied, int quietMovesBefore)
        {
            Player = player;
            Applied = applied;
            QuietMovesBefore = quietMovesBefore;
        }
    }

    /// <summary>Pile des coups joués : sert à l'annulation et à la liste des coups.</summary>
    public sealed class MoveHistory
    {
        private readonly Stack<HistoryEntry> _entries = new Stack<HistoryEntry>();

        public int Count => _entries.Count;

        public void Push(HistoryEntry entry) => _entries.Push(entry);

        public bool TryPop(out HistoryEntry entry) => _entries.TryPop(out entry);

        public void Clear() => _entries.Clear();

        /// <summary>Les coups du premier au dernier.</summary>
        public IReadOnlyList<HistoryEntry> Chronological() => _entries.Reverse().ToList();

        /// <summary>Liste des coups numérotée, par exemple "1. c3-d4  f6-e5".</summary>
        public IReadOnlyList<string> ToNotationLines()
        {
            var lines = new List<string>();
            var entries = Chronological();
            for (int i = 0; i < entries.Count; i += 2)
            {
                string first = entries[i].Applied.Move.ToString();
                string second = i + 1 < entries.Count ? entries[i + 1].Applied.Move.ToString() : "";
                lines.Add($"{i / 2 + 1}. {first}  {second}".TrimEnd());
            }
            return lines;
        }
    }
}
