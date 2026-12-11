using System;
using System.Threading.Tasks;
using Dama.Model;
using UnityEngine;

namespace Dama.View
{
    /// <summary>
    /// Fait jouer l'ordinateur (facultatif). Le calcul minimax tourne sur un autre thread pour ne pas
    /// figer l'image ; le coup est appliqué sur le thread principal quand l'animation précédente est finie.
    /// </summary>
    public sealed class AiController : MonoBehaviour
    {
        [SerializeField] private GameController controller;
        [SerializeField] private BoardView boardView;

        [SerializeField] private bool playAgainstComputer = false;
        [SerializeField] private PieceColor computerColor = PieceColor.Black;
        [Range(1, 6)]
        [SerializeField] private int depth = 5;
        [Tooltip("Temps de réflexion minimum affiché, en secondes, pour que le coup de l'ordinateur soit lisible.")]
        [SerializeField] private float minThinkTime = 0.5f;
        [SerializeField] private int seed = 12345;

        private Game _game;
        private Task<Move> _thinking;
        private int _generation;      // change à chaque coup / annulation / nouvelle partie
        private int _taskGeneration;
        private float _thinkStart;

        public bool PlayAgainstComputer => playAgainstComputer;
        public bool IsThinking => _thinking != null;

        /// <summary>L'ordinateur est activé ou désactivé.</summary>
        public event Action<bool> ModeChanged;
        /// <summary>L'ordinateur commence ou finit de réfléchir.</summary>
        public event Action<bool> ThinkingChanged;

        private void Awake()
        {
            bool ok = Require.Field(this, controller, nameof(controller))
                      & Require.Field(this, boardView, nameof(boardView));
            if (!ok) enabled = false;
        }

        private void Start()
        {
            if (!enabled || controller.Game == null) return;
            _game = controller.Game;

            _game.MoveApplied += OnPositionChanged;
            _game.MoveUndone += OnPositionChanged;
            _game.GameReset += OnReset;
        }

        private void OnDestroy()
        {
            if (_game == null) return;
            _game.MoveApplied -= OnPositionChanged;
            _game.MoveUndone -= OnPositionChanged;
            _game.GameReset -= OnReset;
        }

        public bool IsActiveFor(PieceColor color) => enabled && playAgainstComputer && color == computerColor;

        public void SetPlayAgainstComputer(bool value)
        {
            if (playAgainstComputer == value) return;
            playAgainstComputer = value;
            CancelThinking();
            ModeChanged?.Invoke(value);
        }

        private void OnPositionChanged(AppliedMove _) => CancelThinking();
        private void OnReset() => CancelThinking();

        private void CancelThinking()
        {
            _generation++;
            if (_thinking != null)
            {
                _thinking = null;
                ThinkingChanged?.Invoke(false);
            }
        }

        private void Update()
        {
            if (_game == null || _game.IsOver || !IsActiveFor(_game.CurrentPlayer)) return;

            if (_thinking == null)
            {
                if (boardView.IsAnimating) return;
                StartThinking();
                return;
            }

            if (!_thinking.IsCompleted || boardView.IsAnimating) return;
            if (Time.unscaledTime - _thinkStart < minThinkTime) return;

            Task<Move> done = _thinking;
            _thinking = null;
            ThinkingChanged?.Invoke(false);

            if (_taskGeneration != _generation) return; // la position a changé entre-temps

            if (done.IsFaulted)
            {
                Debug.LogError($"[AiController] Erreur pendant le calcul de l'ordinateur : {done.Exception}", this);
                return;
            }

            if (!_game.TryApply(done.Result))
                Debug.LogError($"[AiController] L'ordinateur a proposé un coup illégal : {done.Result}", this);
        }

        private void StartThinking()
        {
            // Un nouvel AIPlayer par calcul : un ancien calcul abandonné ne partage rien avec le nouveau.
            var ai = new AIPlayer(_game.Rules, depth, seed + _generation);
            Board snapshot = _game.Board.Clone();   // copie faite sur le thread principal
            PieceColor color = _game.CurrentPlayer;

            _taskGeneration = _generation;
            _thinkStart = Time.unscaledTime;
            _thinking = Task.Run(() => ai.ChooseMove(snapshot, color));
            ThinkingChanged?.Invoke(true);
        }
    }
}
