using UnityEngine;
using System.Collections;

namespace MixLab
{
    /// <summary>Palanca que agita la mezcla del vaso.</summary>
    public class ShakeLever : MonoBehaviour
    {
        [SerializeField] MixGlass glass;
        [SerializeField] Transform handle;

        public void Setup(MixGlass g, Transform h) { glass = g; handle = h; }


        public void Pull()
        {
            if (!glass.CanShake) return;
            glass.Shake();
            if (handle) StartCoroutine(Animate());
        }

        IEnumerator Animate()
        {
            Quaternion r0 = handle.localRotation;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
            {
                handle.localRotation = r0 * Quaternion.Euler(Mathf.Sin(t * Mathf.PI) * 70f, 0f, 0f);
                yield return null;
            }
            handle.localRotation = r0;
        }
    }
}
