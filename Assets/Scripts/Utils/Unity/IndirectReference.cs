using UnityEngine;

namespace AlvaroPerez.MergeFactories.Utils.Unity
{
    public class IndirectReference : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Object reference;
        public UnityEngine.Object Reference { get => reference; set => reference = value; }
    }
}
