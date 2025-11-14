using AlvaroPerez.MergeFactories.Model;
using System;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.View
{
    public class PassiveProducerView : MonoBehaviour
    {
        [SerializeField] private Piston piston;
        [SerializeField] private Spinner spinner;

        private PassiveProducer passiveProducer;

        public PassiveProducer PassiveProducer
        {
            get => passiveProducer;
            set
            {
                if (passiveProducer != null && passiveProducer != value)
                {
                    UnsubscribeEvents(passiveProducer);
                }

                passiveProducer = value;
                if (passiveProducer != null)
                {
                    SubscribeEvents(passiveProducer);
                }
            }
        }

        private void Update()
        {
            UpdatePiston();
        }

        private void SubscribeEvents(PassiveProducer producer)
        {
            producer.OnItemProduced += OnItemProduced;
        }

        private void UnsubscribeEvents(PassiveProducer producer)
        {
            producer.OnItemProduced -= OnItemProduced;
        }

        private void OnItemProduced(Board board, PassiveProducer.OnItemProducedEventArgs args)
        {
            if (spinner != null)
            {
                spinner.Spin();
            }
        }

        private void UpdatePiston()
        {
            if (PassiveProducer != null && piston != null)
            {
                var ratio = 1 - PassiveProducer.CooldownTimer / PassiveProducer.Cooldown;
                piston.UpdatePiston(ratio);
            }
        }
    }
}
