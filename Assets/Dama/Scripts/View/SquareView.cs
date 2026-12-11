using Dama.Model;
using UnityEngine;

namespace Dama.View
{
    /// <summary>Une case affichée : connaît ses coordonnées et sait s'éclairer.</summary>
    [RequireComponent(typeof(Renderer))]
    public sealed class SquareView : MonoBehaviour
    {
        private Renderer _renderer;
        private Material _baseMaterial;

        public Square Square { get; private set; }

        public void Init(Square square, Material baseMaterial)
        {
            Square = square;
            _baseMaterial = baseMaterial;
            _renderer = GetComponent<Renderer>();
            _renderer.sharedMaterial = baseMaterial;
        }

        /// <summary>Remplace la couleur de la case ; null remet la couleur normale.</summary>
        public void SetHighlight(Material highlight)
        {
            _renderer.sharedMaterial = highlight != null ? highlight : _baseMaterial;
        }
    }
}
