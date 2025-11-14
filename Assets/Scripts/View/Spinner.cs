using System.Collections;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.View
{
    public class Spinner : MonoBehaviour
    {
        [SerializeField] private Transform pivot = null;
        [Space]
        [SerializeField] private AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 1);
        [Tooltip("Time of the spin")]
        [SerializeField] private float time = 1;
        [Tooltip("Factor for the curve amplitude")]
        [SerializeField] private float factor = 360;

        private Coroutine coroutine;

        public void Spin()
        {
            if (pivot != null)
            {
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                coroutine = StartCoroutine(SpinCoroutine());
            }
        }

        private IEnumerator SpinCoroutine()
        {
            var rotation = pivot.localRotation.eulerAngles;
            var initialY = rotation.y;
            for (float t = 0; t < time; t += Time.deltaTime)
            {
                var deltaAngle = factor * curve.Evaluate(t / time);
                rotation.y = initialY + deltaAngle;
                pivot.localRotation = Quaternion.Euler(rotation);
                yield return null;
            }

            // Ensure last frame
            {
                var deltaAngle = factor * curve.Evaluate(1);
                rotation.y = initialY + deltaAngle;
                pivot.localRotation = Quaternion.Euler(rotation);
            }
        }
    }
}
