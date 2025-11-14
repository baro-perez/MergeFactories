namespace AlvaroPerez.MergeFactories.Model
{
    /// <summary>
    /// Holds the information to create an <see cref="ActiveProducer"/>
    /// </summary>
    public class ActiveProducerClass : IItemComponentClass
    {
        public ItemClass NewItemClass { get; private set; }
        public int MaxCharges { get; private set; }
        public float ChargeCooldown { get; private set; }
        public int NewItemLevel { get; private set; }

        public ActiveProducerClass()
        {
        }

        public void Setup(ItemClass newItemClass, int maxCharges, float chargeCooldown, int newItemLevel)
        {
            this.NewItemClass = newItemClass;
            this.MaxCharges = maxCharges;
            this.ChargeCooldown = chargeCooldown;
            this.NewItemLevel = newItemLevel;
        }

        public IItemComponent Create()
        {
            return new ActiveProducer(this);
        }
    }
}
