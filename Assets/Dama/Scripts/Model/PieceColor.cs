namespace Dama.Model
{
    /// <summary>Les deux camps. Les blancs commencent en bas (rangée 0) et montent.</summary>
    public enum PieceColor
    {
        White,
        Black
    }

    public static class PieceColorExtensions
    {
        public static PieceColor Opponent(this PieceColor color)
            => color == PieceColor.White ? PieceColor.Black : PieceColor.White;

        /// <summary>Sens de la marche d'un pion : +1 pour les blancs, -1 pour les noirs.</summary>
        public static int ForwardDirection(this PieceColor color)
            => color == PieceColor.White ? 1 : -1;

        public static string ToFrench(this PieceColor color)
            => color == PieceColor.White ? "Blancs" : "Noirs";
    }
}
