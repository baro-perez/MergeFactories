namespace AlvaroPerez.MergeFactories.Model
{
    /// <summary>
    /// Holds the information to create a <see cref="PassiveProducer"/>
    /// </summary>
    public class PassiveProducerClass : IItemComponentClass
    {
        public ItemClass NewItemClass { get; private set; }
        public float Cooldown { get; private set; }
        public int NewItemLevel { get; private set; }

        public PassiveProducerClass()
        {
        }

        public void Setup(ItemClass newItemClass, float cooldown, int newItemLevel)
        {
            this.NewItemClass = newItemClass;
            this.Cooldown = cooldown;
            this.NewItemLevel = newItemLevel;
        }

        public IItemComponent Create()
        {
            return new PassiveProducer(this);
        }
    }
}
