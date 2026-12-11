using Dama.Model;
using UnityEngine;

namespace Dama.View
{
    /// <summary>
    /// Le jeu de règles réglable dans l'Inspector. Il ne contient que des données :
    /// ToRuleSet() en fait une classe C# simple que le modèle utilise.
    /// </summary>
    [CreateAssetMenu(fileName = "RegleMarocaine", menuName = "Dama/Jeu de règles")]
    public sealed class RuleSetAsset : ScriptableObject
    {
        [Header("Plateau")]
        [Tooltip("Taille du plateau : 8 ou 10 cases de côté.")]
        [SerializeField] private int boardSize = 10;
        [Tooltip("Nombre de rangées de pions par camp au départ.")]
        [SerializeField] private int rowsOfPieces = 4;
        [SerializeField] private PieceColor firstPlayer = PieceColor.White;

        [Header("Prises")]
        [SerializeField] private bool mandatoryCapture = true;
        [SerializeField] private bool maximumCapture = true;
        [SerializeField] private bool menCaptureBackward = true;

        [Header("Dames")]
        [Tooltip("La dame se déplace de plusieurs cases en diagonale.")]
        [SerializeField] private bool flyingKings = true;
        [Tooltip("Un pion qui touche la dernière rangée en pleine rafle devient dame et continue comme dame.")]
        [SerializeField] private bool promoteDuringCapture = false;

        [Header("Fin de partie")]
        [Tooltip("Nulle après ce nombre de demi-coups de dames sans prise ni mouvement de pion (0 = jamais).")]
        [Min(0)]
        [SerializeField] private int drawAfterKingMovesWithoutCapture = 30;

        public int BoardSize => boardSize;

        public RuleSet ToRuleSet() => new RuleSet
        {
            BoardSize = boardSize,
            RowsOfPieces = rowsOfPieces,
            FirstPlayer = firstPlayer,
            MandatoryCapture = mandatoryCapture,
            MaximumCapture = maximumCapture,
            MenCaptureBackward = menCaptureBackward,
            FlyingKings = flyingKings,
            PromoteDuringCapture = promoteDuringCapture,
            DrawAfterKingMovesWithoutCapture = drawAfterKingMovesWithoutCapture
        };

        private void OnValidate()
        {
            if (boardSize != 8 && boardSize != 10) boardSize = boardSize < 9 ? 8 : 10;
            rowsOfPieces = Mathf.Clamp(rowsOfPieces, 1, boardSize / 2 - 1);
        }
    }
}
