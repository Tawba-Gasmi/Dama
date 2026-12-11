using System;
using Dama.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Dama.View
{
    /// <summary>Au clic gauche, lance un rayon depuis la souris et annonce la case touchée.</summary>
    public sealed class SquareClick : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private float maxDistance = 100f;

        public event Action<Square> SquareClicked;

        private void Awake()
        {
            if (!Require.Field(this, viewCamera, nameof(viewCamera))) enabled = false;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

            // Un clic sur un bouton de l'interface ne doit pas toucher le plateau.
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

            Ray ray = viewCamera.ScreenPointToRay(mouse.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance) &&
                hit.collider.TryGetComponent(out SquareView square))
            {
                SquareClicked?.Invoke(square.Square);
            }
        }
    }
}
