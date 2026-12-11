namespace Dama.Model
{
    /// <summary>
    /// Le jeu de règles retenu. Classe C# simple, remplie depuis le ScriptableObject RuleSetAsset.
    /// Les valeurs par défaut correspondent aux règles marocaines jouées en classe (voir README).
    /// </summary>
    public sealed class RuleSet
    {
        /// <summary>Taille du plateau (8 ou 10).</summary>
        public int BoardSize = 10;

        /// <summary>Nombre de rangées de pions de chaque camp au départ.</summary>
        public int RowsOfPieces = 4;

        /// <summary>Un pion peut prendre en arrière.</summary>
        public bool MenCaptureBackward = true;

        /// <summary>La dame se déplace de plusieurs cases en diagonale (dame volante).</summary>
        public bool FlyingKings = true;

        /// <summary>La prise est obligatoire.</summary>
        public bool MandatoryCapture = true;

        /// <summary>Il faut choisir la prise qui capture le plus de pièces.</summary>
        public bool MaximumCapture = true;

        /// <summary>
        /// Un pion qui atteint la dernière rangée au milieu d'une rafle devient dame tout de suite
        /// et continue comme dame. Sinon il ne devient dame que s'il termine son coup sur la dernière rangée.
        /// </summary>
        public bool PromoteDuringCapture = false;

        /// <summary>Partie nulle après ce nombre de coups (demi-coups) de dames sans prise ni mouvement de pion. 0 = désactivé.</summary>
        public int DrawAfterKingMovesWithoutCapture = 30;

        /// <summary>Les blancs jouent en premier.</summary>
        public PieceColor FirstPlayer = PieceColor.White;

        public static RuleSet Moroccan() => new RuleSet();

        public RuleSet Clone() => (RuleSet)MemberwiseClone();
    }
}
