using System.Linq;
using Dama.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Dama.View
{
    /// <summary>
    /// L'interface : à qui le tour, messages, nombre de pièces, liste des coups et boutons.
    /// Elle ne se met à jour que sur les événements du modèle, jamais dans Update.
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private GameController controller;
        [SerializeField] private AiController ai;

        [Header("Textes")]
        [SerializeField] private Text turnText;
        [SerializeField] private Text statusText;
        [SerializeField] private Text countText;
        [SerializeField] private Text movesText;

        [Header("Commandes")]
        [SerializeField] private Button undoButton;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Toggle aiToggle;

        [Tooltip("Nombre de lignes affichées dans la liste des coups (les plus récentes).")]
        [SerializeField] private int maxMoveLines = 18;

        private Game _game;

        private void Awake()
        {
            bool ok = Require.Field(this, controller, nameof(controller))
                      & Require.Field(this, turnText, nameof(turnText))
                      & Require.Field(this, statusText, nameof(statusText))
                      & Require.Field(this, countText, nameof(countText))
                      & Require.Field(this, movesText, nameof(movesText))
                      & Require.Field(this, undoButton, nameof(undoButton))
                      & Require.Field(this, newGameButton, nameof(newGameButton));
            if (!ok) enabled = false;
        }

        private void Start()
        {
            if (!enabled || controller.Game == null) return;
            _game = controller.Game;

            undoButton.onClick.AddListener(controller.Undo);
            newGameButton.onClick.AddListener(controller.NewGame);

            if (ai != null && aiToggle != null)
            {
                aiToggle.SetIsOnWithoutNotify(ai.PlayAgainstComputer);
                aiToggle.onValueChanged.AddListener(ai.SetPlayAgainstComputer);
                ai.ThinkingChanged += OnThinkingChanged;
                ai.ModeChanged += OnModeChanged;
            }
            else if (aiToggle != null)
            {
                aiToggle.gameObject.SetActive(false);
            }

            _game.MoveApplied += OnMove;
            _game.MoveUndone += OnMove;
            _game.GameReset += Refresh;
            _game.GameEnded += OnGameEnded;
            _game.TurnChanged += OnTurnChanged;

            Refresh();
        }

        private void OnDestroy()
        {
            if (ai != null)
            {
                ai.ThinkingChanged -= OnThinkingChanged;
                ai.ModeChanged -= OnModeChanged;
            }
            if (_game == null) return;
            _game.MoveApplied -= OnMove;
            _game.MoveUndone -= OnMove;
            _game.GameReset -= Refresh;
            _game.GameEnded -= OnGameEnded;
            _game.TurnChanged -= OnTurnChanged;
        }

        private void OnMove(AppliedMove _) => Refresh();
        private void OnGameEnded(GameState _) => Refresh();
        private void OnTurnChanged(PieceColor _) => Refresh();
        private void OnModeChanged(bool _) => Refresh();

        private void OnThinkingChanged(bool thinking)
        {
            if (thinking) statusText.text = "L'ordinateur réfléchit…";
            else Refresh();
        }

        private void Refresh()
        {
            if (_game == null) return;

            turnText.text = _game.State switch
            {
                GameState.WhiteWon => "Victoire des Blancs !",
                GameState.BlackWon => "Victoire des Noirs !",
                GameState.Draw => "Partie nulle",
                _ => $"Au tour des {_game.CurrentPlayer.ToFrench()}"
            };
            turnText.color = _game.CurrentPlayer == PieceColor.White || _game.IsOver ? Color.white : new Color(1f, 0.8f, 0.5f);

            statusText.text = BuildStatus();

            countText.text = $"Blancs : {_game.Board.Count(PieceColor.White)}   Noirs : {_game.Board.Count(PieceColor.Black)}";

            var lines = _game.History.ToNotationLines();
            movesText.text = lines.Count == 0
                ? "(aucun coup)"
                : string.Join("\n", lines.Skip(Mathf.Max(0, lines.Count - maxMoveLines)));

            undoButton.interactable = _game.History.Count > 0;
        }

        private string BuildStatus()
        {
            if (_game.State == GameState.Draw)
                return $"{_game.Rules.DrawAfterKingMovesWithoutCapture} coups de dames sans prise.";
            if (_game.IsOver)
                return "Le perdant n'a plus de pièce ou plus de coup légal. « Nouvelle partie » pour rejouer.";

            if (_game.LegalMoves.Count > 0 && _game.LegalMoves[0].IsCapture && _game.Rules.MandatoryCapture)
            {
                int n = _game.LegalMoves[0].Captured.Count;
                return n > 1 ? $"Prise obligatoire : {n} pièces à prendre !" : "Prise obligatoire !";
            }

            if (_game.Rules.DrawAfterKingMovesWithoutCapture > 0 && _game.QuietKingMoves > 0)
                return $"Coups de dames sans prise : {_game.QuietKingMoves}/{_game.Rules.DrawAfterKingMovesWithoutCapture}";

            return "Clique une pièce éclairée, puis une case verte.";
        }
    }
}
