using UnityEngine;
using UnityEngine.InputSystem;

namespace Dama.View
{
    /// <summary>
    /// Outil de test (règle commune : tester à 30 et à 144 images par seconde).
    /// F1 = 30 i/s, F2 = 144 i/s, F3 = sans limite.
    /// </summary>
    public sealed class FrameRateSwitcher : MonoBehaviour
    {
        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.f1Key.wasPressedThisFrame) Set(30);
            if (kb.f2Key.wasPressedThisFrame) Set(144);
            if (kb.f3Key.wasPressedThisFrame) Set(-1);
        }

        private static void Set(int fps)
        {
            QualitySettings.vSyncCount = 0; // sinon la synchro verticale ignore targetFrameRate
            Application.targetFrameRate = fps;
            Debug.Log($"[FrameRateSwitcher] Cadence cible : {(fps < 0 ? "sans limite" : fps + " images/s")}");
        }
    }
}
