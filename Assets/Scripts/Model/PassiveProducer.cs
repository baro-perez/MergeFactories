
using AlvaroPerez.MergeFactories.Utils;
using System;
using System.Text;

namespace AlvaroPerez.MergeFactories.Model
{
    public class PassiveProducer : IItemComponent
    {
        private PassiveProducerClass producerClass;
        public IItemComponentClass ComponentClass => producerClass;

        private float cooldownTimer;

        private ItemClass NewItemClass => producerClass.NewItemClass;
        private int NewItemLevel => producerClass.NewItemLevel;
        public float Cooldown => producerClass.Cooldown;
        public float CooldownTimer => cooldownTimer;

        #region events
        public readonly struct OnItemProducedEventArgs
        {
            public readonly Item newItem;

            public OnItemProducedEventArgs(Item newItem)
            {
                this.newItem = newItem;
            }
        }
        public delegate void OnItemProducedFn(Board board, OnItemProducedEventArgs args);
        public event OnItemProducedFn OnItemProduced;
        #endregion

        public PassiveProducer(PassiveProducerClass producerClass)
        {
            this.producerClass = producerClass;
            this.cooldownTimer = Cooldown;
        }

        public bool CanBeMerged(Board board, Item thisItem, Item otherItem)
        {
            return true;
        }

        public void OnMerge(Board board, Item newItem, ref IntVector2 position, Item sourceA, Item sourceB)
        {
        }

        public void Tick(Board board, Item item, float deltaTime)
        {
            cooldownTimer -= deltaTime;

            if (cooldownTimer <= 0)
            {
                ProduceNewItem(board, item);
                cooldownTimer += Cooldown;
            }
        }

        private void ProduceNewItem(Board board, Item item)
        {
            if (NewItemClass == null)
            {
                return;
            }

            var position = board.FindEmptyPosition(item.Position);
            if (position.HasValue)
            {
                var newItem = NewItemClass.Create(NewItemLevel);
                board.PlaceItem(newItem, position.Value);
                OnItemProduced?.Invoke(board, new OnItemProducedEventArgs(newItem));
            }
        }

        public void Activate(Board board, Item item)
        {
        }


        #region Serialization

        public string Serialize()
        {
            var sb = new StringBuilder();
            sb.Append(cooldownTimer.ToString("R"));
            return sb.ToString();
        }

        public static PassiveProducer Deserialize(PassiveProducerClass componentClass, string token)
        {
            int tokenStart = 0;
            var producer = new PassiveProducer(componentClass);
            producer.cooldownTimer = SerializationUtils.DeserializeFloat(token, ref tokenStart);
            return producer;
        }

        #endregion
    }
}
