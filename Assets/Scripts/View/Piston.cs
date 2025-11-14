using UnityEngine;

namespace AlvaroPerez.MergeFactories.View
{
    public class Piston : MonoBehaviour
    {
        [SerializeField] private AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 1);
        [SerializeField] private Transform piston = null;
        [SerializeField] private float minY = 0;
        [SerializeField] private float maxY = 1;

        public void UpdatePiston(float ratio)
        {
            var localPosition = piston.localPosition;
            localPosition.y = Mathf.Lerp(minY, maxY, curve.Evaluate(ratio));
            piston.localPosition = localPosition;
        }
    }
}
