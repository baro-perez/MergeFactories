
using AlvaroPerez.MergeFactories.Utils;
using System;
using System.Text;

namespace AlvaroPerez.MergeFactories.Model
{
    public class ActiveProducer : IItemComponent
    {
        private ActiveProducerClass producerClass;
        public IItemComponentClass ComponentClass => producerClass;

        private ItemClass NewItemClass => producerClass.NewItemClass;
        private int NewItemLevel => producerClass.NewItemLevel;
        private int MaxCharges => producerClass.MaxCharges;
        public float ChargeCooldown => producerClass.ChargeCooldown;
        public float ChargeTimer => chargeTimer;
        public int Charges => charges;

        private float chargeTimer;
        private int charges;

        #region events
        public readonly struct OnItemProducedEventArgs
        {
            public readonly Item newItem;
            public readonly int oldCharges;
            public readonly int newCharges;

            public OnItemProducedEventArgs(Item newItem, int oldCharges, int newCharges)
            {
                this.newItem = newItem;
                this.oldCharges = oldCharges;
                this.newCharges = newCharges;
            }
        }
        public delegate void OnItemProducedFn(Board board, OnItemProducedEventArgs args);
        public event OnItemProducedFn OnItemProduced;

        public readonly struct OnChargedEventArgs
        {
            public readonly int oldCharges;
            public readonly int newCharges;

            public OnChargedEventArgs(int oldCharges, int newCharges)
            {
                this.oldCharges = oldCharges;
                this.newCharges = newCharges;
            }
        }
        public delegate void OnChargedFn(Board board, OnChargedEventArgs args);
        public event OnChargedFn OnCharged;

        #endregion

        public ActiveProducer(ActiveProducerClass producerClass)
        {
            this.producerClass = producerClass;

            this.chargeTimer = ChargeCooldown;
            this.charges = MaxCharges;
        }

        public bool CanBeMerged(Board board, Item thisItem, Item otherItem)
        {
            return true;
        }

        public void Tick(Board board, Item item, float deltaTime)
        {
            if (charges >= MaxCharges)
            {
                return;
            }

            chargeTimer -= deltaTime;
            if (chargeTimer <= 0)
            {
                var oldcharges = charges;
                ++charges;
                chargeTimer = charges >= MaxCharges ? 
                    ChargeCooldown : 
                    chargeTimer + ChargeCooldown;

                OnCharged?.Invoke(board, new OnChargedEventArgs(oldcharges, charges));
            }
        }

        public void OnMerge(Board board, Item newItem, ref IntVector2 position, Item sourceA, Item sourceB)
        {
        }

        private Item ProduceNewItem(Board board, Item item)
        {
            var position = board.FindEmptyPosition(item.Position);
            if (position.HasValue)
            {
                var newItem = NewItemClass.Create(NewItemLevel);
                board.PlaceItem(newItem, position.Value);
                return newItem;
            }
            else
            {
                return null;
            }
        }

        public void Activate(Board board, Item item)
        {
            if (charges > 0)
            {
                var oldcharges = charges;
                var newItem = ProduceNewItem(board, item);
                if (newItem != null)
                {
                    --charges;
                    OnItemProduced?.Invoke(board, new OnItemProducedEventArgs(newItem, oldcharges, charges));
                }
            }
        }

        #region serialization

        public static class Serialization
        {
            public const string Separator = ",";
        }

        public string Serialize()
        {
            var sb = new StringBuilder();
            sb.Append(charges.ToString());
            sb.Append(Serialization.Separator);
            sb.Append(chargeTimer.ToString("R"));
            return sb.ToString();
        }

        public static ActiveProducer Deserialize(ActiveProducerClass componentClass, string token)
        {
            int tokenStart = 0;
            var producer = new ActiveProducer(componentClass);
            producer.charges = SerializationUtils.DeserializeInt(token, ref tokenStart, Serialization.Separator);
            producer.chargeTimer = SerializationUtils.DeserializeFloat(token, ref tokenStart);
            return producer;
        }

        #endregion
    }
}
