using System.Collections.Generic;
using System.Linq;
using Dama.Model;
using UnityEngine;

namespace Dama.View
{
    /// <summary>
    /// Le joueur humain : choisir une pièce, voir ses arrivées légales éclairées, cliquer une arrivée pour jouer.
    /// Il ne connaît pas les règles : il demande les coups légaux au modèle.
    /// </summary>
    public sealed class SelectionController : MonoBehaviour
    {
        [SerializeField] private GameController controller;
        [SerializeField] private BoardView boardView;
        [SerializeField] private SquareClick squareClick;
        [Tooltip("Facultatif : pendant le tour de l'ordinateur, les clics sont ignorés.")]
        [SerializeField] private AiController ai;

        [Header("Éclairage des cases")]
        [SerializeField] private Material movableMaterial;
        [SerializeField] private Material selectedMaterial;
        [SerializeField] private Material targetMaterial;
        [SerializeField] private Material lastMoveMaterial;

        private Game _game;
        private Square? _selected;
        private Move _lastMove;

        private void Awake()
        {
            bool ok = Require.Field(this, controller, nameof(controller))
                      & Require.Field(this, boardView, nameof(boardView))
                      & Require.Field(this, squareClick, nameof(squareClick))
                      & Require.Field(this, movableMaterial, nameof(movableMaterial))
                      & Require.Field(this, selectedMaterial, nameof(selectedMaterial))
                      & Require.Field(this, targetMaterial, nameof(targetMaterial))
                      & Require.Field(this, lastMoveMaterial, nameof(lastMoveMaterial));
            if (!ok) enabled = false;
        }

        private void Start()
        {
            if (!enabled || controller.Game == null) return;
            _game = controller.Game;

            squareClick.SquareClicked += OnSquareClicked;
            _game.MoveApplied += OnMoveApplied;
            _game.MoveUndone += OnMoveUndone;
            _game.GameReset += OnGameReset;
            _game.GameEnded += OnGameEnded;
            boardView.AnimationFinished += Redraw;
            if (ai != null)
            {
                ai.ModeChanged += OnAiModeChanged;
                ai.ThinkingChanged += OnAiModeChanged;
            }

            // Attendre une image : BoardView construit les cases dans son Start.
            Invoke(nameof(Redraw), 0f);
        }

        private void OnDestroy()
        {
            if (squareClick != null) squareClick.SquareClicked -= OnSquareClicked;
            if (boardView != null) boardView.AnimationFinished -= Redraw;
            if (ai != null)
            {
                ai.ModeChanged -= OnAiModeChanged;
                ai.ThinkingChanged -= OnAiModeChanged;
            }
            if (_game == null) return;
            _game.MoveApplied -= OnMoveApplied;
            _game.MoveUndone -= OnMoveUndone;
            _game.GameReset -= OnGameReset;
            _game.GameEnded -= OnGameEnded;
        }

        private bool CanPlay => _game != null && !_game.IsOver && !boardView.IsAnimating
                                && (ai == null || !ai.IsActiveFor(_game.CurrentPlayer));

        private void OnSquareClicked(Square square)
        {
            if (!CanPlay) return;

            // Clic sur une arrivée légale de la pièce choisie : jouer le coup.
            if (_selected.HasValue)
            {
                Move move = _game.FindMove(_selected.Value, square);
                if (move != null)
                {
                    _selected = null;
                    _game.TryApply(move);
                    return;
                }
            }

            // Sinon, choisir (ou rechoisir) une pièce qui a au moins un coup légal.
            _selected = _game.MovesFrom(square).Any() ? square : (Square?)null;
            Redraw();
        }

        private void OnMoveApplied(AppliedMove applied)
        {
            _lastMove = applied.Move;
            _selected = null;
            Redraw();
        }

        private void OnMoveUndone(AppliedMove _)
        {
            HistoryEntry last = _game.History.Chronological().LastOrDefault();
            _lastMove = last?.Applied.Move;
            _selected = null;
            Redraw();
        }

        private void OnGameReset()
        {
            _lastMove = null;
            _selected = null;
            Redraw();
        }

        private void OnAiModeChanged(bool _)
        {
            _selected = null;
            Redraw();
        }

        private void OnGameEnded(GameState _)
        {
            _selected = null;
            Redraw();
        }

        /// <summary>Recalcule tout l'éclairage du plateau.</summary>
        private void Redraw()
        {
            if (_game == null) return;
            boardView.ClearHighlights();

            if (_lastMove != null)
            {
                boardView.SetHighlight(_lastMove.From, lastMoveMaterial);
                boardView.SetHighlight(_lastMove.To, lastMoveMaterial);
            }

            if (!CanPlay) return;

            // Les pièces jouables (avec prise obligatoire, seules celles qui peuvent prendre).
            foreach (Square from in _game.LegalMoves.Select(m => m.From).Distinct())
                boardView.SetHighlight(from, movableMaterial);

            if (_selected.HasValue)
            {
                boardView.SetHighlight(_selected.Value, selectedMaterial);
                foreach (Move m in _game.MovesFrom(_selected.Value))
                    boardView.SetHighlight(m.To, targetMaterial);
            }
        }
    }
}
