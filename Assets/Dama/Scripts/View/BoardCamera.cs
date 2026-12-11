using UnityEngine;

namespace Dama.View
{
    /// <summary>Place la caméra pour voir tout le plateau, du côté des blancs, quelle que soit sa taille.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class BoardCamera : MonoBehaviour
    {
        [SerializeField] private RuleSetAsset rules;
        [SerializeField] private Transform board;
        [Tooltip("Angle de vue au-dessus du plateau, en degrés.")]
        [Range(30f, 90f)]
        [SerializeField] private float pitch = 60f;
        [SerializeField] private float margin = 1.35f;
        [Tooltip("Décalage du point visé vers la droite, pour laisser de la place à l'interface à droite.")]
        [SerializeField] private float lateralOffset = 2f;

        private void Awake()
        {
            bool ok = Require.Field(this, rules, nameof(rules)) & Require.Field(this, board, nameof(board));
            if (!ok) return;

            Camera cam = GetComponent<Camera>();
            float size = rules.BoardSize;
            float halfFov = cam.fieldOfView * 0.5f * Mathf.Deg2Rad;
            float distance = size * 0.5f * margin / Mathf.Tan(halfFov);

            Vector3 target = board.position + Vector3.right * lateralOffset;
            Quaternion rotation = Quaternion.Euler(pitch, 0f, 0f);
            transform.SetPositionAndRotation(target - rotation * Vector3.forward * distance, rotation);
        }
    }
}
