using System.Collections;
using UnityEngine;

namespace Dama.View
{
    /// <summary>Une pièce affichée : se déplace par coroutine, peut porter une couronne, disparaît quand elle est prise.</summary>
    public sealed class PieceView : MonoBehaviour
    {
        [SerializeField] private GameObject crown;

        public void Init(GameObject crownObject)
        {
            crown = crownObject;
            SetKing(false);
        }

        public void SetKing(bool isKing)
        {
            if (crown != null) crown.SetActive(isKing);
        }

        /// <summary>
        /// Glisse jusqu'à <paramref name="target"/> en <paramref name="duration"/> secondes avec un petit saut.
        /// Utilise Time.deltaTime : même durée à 30 et à 144 images par seconde.
        /// </summary>
        public IEnumerator MoveTo(Vector3 target, float duration, float hopHeight)
        {
            Vector3 start = transform.position;
            float t = 0f;
            while (t < 1f)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / Mathf.Max(0.01f, duration));
                float eased = Mathf.SmoothStep(0f, 1f, t);
                Vector3 pos = Vector3.Lerp(start, target, eased);
                pos.y += Mathf.Sin(t * Mathf.PI) * hopHeight;
                transform.position = pos;
                yield return null;
            }
            transform.position = target;
        }

        /// <summary>Rétrécit puis détruit la pièce prise.</summary>
        public IEnumerator Vanish(float duration)
        {
            Vector3 startScale = transform.localScale;
            float t = 0f;
            while (t < 1f)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / Mathf.Max(0.01f, duration));
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
