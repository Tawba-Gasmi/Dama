using UnityEngine;
using UnityEngine.InputSystem;

namespace Dama.View
{
    /// <summary>Raccourcis clavier : U ou Ctrl+Z annule, N recommence une partie.</summary>
    public sealed class KeyboardShortcuts : MonoBehaviour
    {
        [SerializeField] private GameController controller;

        private void Awake()
        {
            if (!Require.Field(this, controller, nameof(controller))) enabled = false;
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            bool ctrlZ = kb.ctrlKey.isPressed && kb.zKey.wasPressedThisFrame;
            if (kb.uKey.wasPressedThisFrame || ctrlZ) controller.Undo();
            if (kb.nKey.wasPressedThisFrame) controller.NewGame();
        }
    }
}
