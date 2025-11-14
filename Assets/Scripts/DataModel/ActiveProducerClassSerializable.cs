using AlvaroPerez.MergeFactories.Model;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.DataModel
{
    [CreateAssetMenu(fileName = AssetFileName, menuName = Constants.AssetBasePath + AssetFileName, order = 1)]
    public class ActiveProducerClassSerializable : ItemComponentClassSerializable
    {
        public const string AssetFileName = "ActiveProducer";

        [SerializeField] private ItemClassSerializable newItemClass = null;
        [SerializeField] private int maxCharges = 1;
        [SerializeField] private float chargeCooldown = 10;
        [SerializeField] private int newItemLevel = 0;

        public override IItemComponentClass Instantiate()
        {
            return new ActiveProducerClass();
        }

        public override void Setup(
            IItemComponentClass componentClass,
            ModelClassLibrary modelLibrary)
        {
            if (!(componentClass is ActiveProducerClass producerClass))
            {
                throw new System.ArgumentOutOfRangeException(nameof(componentClass));
            }

            producerClass.Setup(
                modelLibrary.GetOrCreate(newItemClass),
                maxCharges,
                chargeCooldown,
                newItemLevel);
        }
    }
}
