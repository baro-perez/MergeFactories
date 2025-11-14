using System;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.Utils.Unity
{
    public class ClickCapture : MonoBehaviour
    {
        public event Action OnMouseUpEv;
        public event Action OnMouseDownEv;
        public event Action OnMouseExitEv;
        public event Action OnMouseOverEv;
        public event Action OnMouseUpAsButtonEv;
        public event Action OnMouseEnterEv;
        public event Action OnMouseDragEv;

        private void OnMouseUp()
        {
            OnMouseUpEv?.Invoke();
        }

        private void OnMouseDown()
        {
            OnMouseDownEv?.Invoke();
        }

        private void OnMouseExit()
        {
            OnMouseExitEv?.Invoke();
        }

        private void OnMouseOver()
        {
            OnMouseOverEv?.Invoke();
        }

        private void OnMouseUpAsButton()
        {
            OnMouseUpAsButtonEv?.Invoke();
        }

        private void OnMouseEnter()
        {
            OnMouseEnterEv?.Invoke();
        }

        private void OnMouseDrag()
        {
            OnMouseDragEv?.Invoke();
        }
    }
}
