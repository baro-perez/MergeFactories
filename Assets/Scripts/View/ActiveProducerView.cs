using AlvaroPerez.MergeFactories.Model;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.View
{
    public class ActiveProducerView : MonoBehaviour
    {
        [SerializeField] private Spinner spinner;
        [SerializeField] private Piston piston;
        [SerializeField] private GameObject[] charges = new GameObject[0];

        private ActiveProducer activeProducer;

        public ActiveProducer ActiveProducer
        {
            get => activeProducer;
            set
            {
                if (activeProducer != null && activeProducer != value)
                {
                    UnsubscribeEvents(activeProducer);
                }
                activeProducer = value;
                if (activeProducer != null)
                {
                    SubscribeEvents(activeProducer);
                    UpdateCharges();
                }
            }
        }

        private void Update()
        {
            UpdatePiston();
        }

        private void SubscribeEvents(ActiveProducer producer)
        {
            producer.OnCharged += OnCharged;
            producer.OnItemProduced += OnItemProduced;
        }

        private void UnsubscribeEvents(ActiveProducer producer)
        {
            producer.OnCharged -= OnCharged;
            producer.OnItemProduced -= OnItemProduced;
        }

        private void OnCharged(Board board, ActiveProducer.OnChargedEventArgs args)
        {
            UpdateCharges();
        }

        private void OnItemProduced(Board board, ActiveProducer.OnItemProducedEventArgs args)
        {
            if (spinner != null)
            {
                spinner.Spin();
            }
            UpdateCharges();
        }

        private void UpdateCharges()
        {
            var currentcharges = activeProducer?.Charges ?? 0;
            for(int i = 0; i < charges.Length; ++i)
            {
                charges[i].SetActive(i < currentcharges);
            }
        }

        private void UpdatePiston()
        {
            if (ActiveProducer != null && piston != null)
            {
                var ratio = 1 - ActiveProducer.ChargeTimer / ActiveProducer.ChargeCooldown;
                piston.UpdatePiston(ratio);
            }
        }
    }
}
