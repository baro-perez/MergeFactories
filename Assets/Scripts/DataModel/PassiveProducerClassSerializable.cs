using AlvaroPerez.MergeFactories.Model;
using System;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.DataModel
{
    [CreateAssetMenu(fileName = AssetFileName, menuName = Constants.AssetBasePath + AssetFileName, order = 1)]
    public class PassiveProducerClassSerializable : ItemComponentClassSerializable
    {
        public const string AssetFileName = "PassiveProducer";

        [SerializeField] private ItemClassSerializable newItemClass = null;
        [SerializeField] private float cooldown = 10f;
        [SerializeField] private int newItemLevel = 0;

        public override IItemComponentClass Instantiate()
        {
            return new PassiveProducerClass();
        }

        public override void Setup(
            IItemComponentClass componentClass,
            ModelClassLibrary modelLibrary)
        {
            if (!(componentClass is PassiveProducerClass producerClass))
            {
                throw new System.ArgumentOutOfRangeException(nameof(componentClass));
            }

            producerClass.Setup(modelLibrary.GetOrCreate(newItemClass), cooldown, newItemLevel);
        }
    }
}
