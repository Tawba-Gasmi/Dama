using System;
using System.Collections;
using System.Collections.Generic;
using Dama.Model;
using UnityEngine;

namespace Dama.View
{
    /// <summary>
    /// Affiche le plateau et les pièces (boucles imbriquées) et suit les événements du modèle :
    /// un coup joué est animé par coroutine, une annulation ou une nouvelle partie reconstruit les pièces.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField] private GameController controller;

        [Header("Matériaux")]
        [SerializeField] private Material lightSquare;
        [SerializeField] private Material darkSquare;
        [SerializeField] private Material whitePiece;
        [SerializeField] private Material blackPiece;
        [SerializeField] private Material crownMaterial;
        [SerializeField] private Material frameMaterial;

        [Header("Dimensions")]
        [SerializeField] private float squareSize = 1f;
        [SerializeField] private float pieceDiameter = 0.8f;
        [SerializeField] private float pieceHeight = 0.16f;

        [Header("Animation")]
        [Tooltip("Durée d'un saut d'une case d'arrivée à la suivante, en secondes.")]
        [SerializeField] private float stepDuration = 0.25f;
        [SerializeField] private float hopHeight = 0.4f;
        [SerializeField] private float vanishDuration = 0.2f;

        private readonly Dictionary<Square, SquareView> _squares = new Dictionary<Square, SquareView>();
        private readonly Dictionary<Square, PieceView> _pieces = new Dictionary<Square, PieceView>();
        private Transform _piecesRoot;
        private Game _game;
        private int _runningAnimations;

        /// <summary>Vrai pendant qu'une pièce se déplace : les clics et l'ordinateur attendent.</summary>
        public bool IsAnimating => _runningAnimations > 0;

        /// <summary>Une animation de coup vient de se terminer.</summary>
        public event Action AnimationFinished;

        private void Awake()
        {
            bool ok = Require.Field(this, controller, nameof(controller))
                      & Require.Field(this, lightSquare, nameof(lightSquare))
                      & Require.Field(this, darkSquare, nameof(darkSquare))
                      & Require.Field(this, whitePiece, nameof(whitePiece))
                      & Require.Field(this, blackPiece, nameof(blackPiece))
                      & Require.Field(this, crownMaterial, nameof(crownMaterial));
            if (!ok) enabled = false;
        }

        private void Start()
        {
            if (!enabled || controller.Game == null) return;
            _game = controller.Game;

            BuildSquares(_game.Board.Size);
            RebuildPieces();

            _game.MoveApplied += OnMoveApplied;
            _game.MoveUndone += OnBoardReplaced;
            _game.GameReset += OnBoardReplaced;
        }

        private void OnDestroy()
        {
            if (_game == null) return;
            _game.MoveApplied -= OnMoveApplied;
            _game.MoveUndone -= OnBoardReplaced;
            _game.GameReset -= OnBoardReplaced;
        }

        /// <summary>Position du centre d'une case, à la surface du plateau.</summary>
        public Vector3 SquareToWorld(Square s)
        {
            float offset = (_game.Board.Size - 1) * 0.5f;
            Vector3 local = new Vector3((s.Col - offset) * squareSize, 0f, (s.Row - offset) * squareSize);
            return transform.TransformPoint(local);
        }

        public void SetHighlight(Square s, Material material)
        {
            if (_squares.TryGetValue(s, out SquareView view)) view.SetHighlight(material);
        }

        public void ClearHighlights()
        {
            foreach (SquareView view in _squares.Values) view.SetHighlight(null);
        }

        private void BuildSquares(int size)
        {
            var squaresRoot = new GameObject("Cases").transform;
            squaresRoot.SetParent(transform, false);

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    var square = new Square(row, col);
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.name = $"Case {square}";
                    cube.transform.SetParent(squaresRoot, false);
                    cube.transform.position = SquareToWorld(square) + Vector3.down * 0.1f;
                    cube.transform.localScale = new Vector3(squareSize, 0.2f, squareSize);

                    var view = cube.AddComponent<SquareView>();
                    view.Init(square, Board.IsPlayable(square) ? darkSquare : lightSquare);
                    _squares[square] = view;
                }
            }

            if (frameMaterial != null)
            {
                GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
                frame.name = "Cadre";
                frame.transform.SetParent(transform, false);
                float side = size * squareSize + 0.6f;
                frame.transform.localPosition = new Vector3(0f, -0.16f, 0f);
                frame.transform.localScale = new Vector3(side, 0.2f, side);
                frame.GetComponent<Renderer>().sharedMaterial = frameMaterial;
                // Le cadre ne doit pas intercepter les clics destinés aux cases.
                Destroy(frame.GetComponent<Collider>());
            }
        }

        /// <summary>Détruit toutes les pièces affichées et les recrée d'après le modèle.</summary>
        private void RebuildPieces()
        {
            StopAllCoroutines();
            _runningAnimations = 0;

            if (_piecesRoot != null) Destroy(_piecesRoot.gameObject);
            _piecesRoot = new GameObject("Pièces").transform;
            _piecesRoot.SetParent(transform, false);
            _pieces.Clear();

            Board board = _game.Board;
            for (int row = 0; row < board.Size; row++)
            {
                for (int col = 0; col < board.Size; col++)
                {
                    var square = new Square(row, col);
                    Piece piece = board.Get(square);
                    if (piece != null) _pieces[square] = CreatePiece(square, piece);
                }
            }
        }

        private PieceView CreatePiece(Square square, Piece piece)
        {
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            body.name = $"{(piece.Color == PieceColor.White ? "Blanc" : "Noir")} {square}";
            body.transform.SetParent(_piecesRoot, false);
            // Un cylindre Unity fait 2 m de haut : l'échelle y vaut la moitié de la hauteur voulue.
            body.transform.localScale = new Vector3(pieceDiameter, pieceHeight * 0.5f, pieceDiameter);
            body.transform.position = SquareToWorld(square) + Vector3.up * pieceHeight * 0.5f;
            body.GetComponent<Renderer>().sharedMaterial = piece.Color == PieceColor.White ? whitePiece : blackPiece;
            // Les pièces ne prennent pas les clics : le rayon atteint la case dessous.
            Destroy(body.GetComponent<Collider>());

            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            crown.name = "Couronne";
            crown.transform.SetParent(body.transform, false);
            crown.transform.localScale = new Vector3(0.55f, 0.9f, 0.55f);
            crown.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            crown.GetComponent<Renderer>().sharedMaterial = crownMaterial;
            Destroy(crown.GetComponent<Collider>());

            var view = body.AddComponent<PieceView>();
            view.Init(crown);
            view.SetKing(piece.IsKing);
            return view;
        }

        private void OnBoardReplaced(AppliedMove _) => RebuildPieces();
        private void OnBoardReplaced() => RebuildPieces();

        private void OnMoveApplied(AppliedMove applied)
        {
            Move move = applied.Move;
            if (!_pieces.TryGetValue(move.From, out PieceView mover))
            {
                Debug.LogWarning($"[BoardView] Pas de pièce affichée en {move.From} : reconstruction du plateau.", this);
                RebuildPieces();
                return;
            }

            var captured = new List<PieceView>();
            foreach (Square s in move.Captured)
            {
                if (_pieces.TryGetValue(s, out PieceView v)) captured.Add(v);
                _pieces.Remove(s);
            }
            _pieces.Remove(move.From);
            _pieces[move.To] = mover;

            StartCoroutine(AnimateMove(mover, move, captured, applied.WasPromoted));
        }

        private IEnumerator AnimateMove(PieceView mover, Move move, List<PieceView> captured, bool promoted)
        {
            _runningAnimations++;
            float y = pieceHeight * 0.5f;
            for (int i = 0; i < move.Path.Count; i++)
            {
                Vector3 target = SquareToWorld(move.Path[i]) + Vector3.up * y;
                yield return mover.MoveTo(target, stepDuration, hopHeight);
                if (i < captured.Count && captured[i] != null)
                    StartCoroutine(captured[i].Vanish(vanishDuration));
            }
            if (promoted) mover.SetKing(true);
            _runningAnimations--;
            AnimationFinished?.Invoke();
        }
    }
}
