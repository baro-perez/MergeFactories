using AlvaroPerez.MergeFactories.Model;
using System.Collections.Generic;

namespace AlvaroPerez.MergeFactories.DataModel
{
    /// <summary>
    /// During creation, this class will cache all the created model classes
    /// </summary>
    public class ModelClassLibrary
    {
        private Dictionary<ItemClassSerializable, ItemClass> itemClasses =
            new Dictionary<ItemClassSerializable, ItemClass>();

        private Dictionary<string, ItemClass> itemClassesByTypeId =
            new Dictionary<string, ItemClass>();

        private Dictionary<ItemComponentClassSerializable, IItemComponentClass> componentClasses =
            new Dictionary<ItemComponentClassSerializable, IItemComponentClass>();

        public Dictionary<string, ItemClass> ItemClassesByTypeId => itemClassesByTypeId;

        public IItemComponentClass GetOrCreate(ItemComponentClassSerializable c)
        {
            if (!componentClasses.TryGetValue(c, out var componentClass))
            {
                // Instantiate, then add, then setup, to prevent issues due to circular dependencies
                componentClass = c.Instantiate();
                componentClasses.Add(c, componentClass);
                c.Setup(componentClass, this);
            }
            return componentClass;
        }

        public ItemClass GetOrCreate(ItemClassSerializable c)
        {
            if (!itemClasses.TryGetValue(c, out var itemClass))
            {
                // Instantiate, then add, then setup, to prevent issues due to circular dependencies
                itemClass = new ItemClass();
                itemClasses.Add(c, itemClass);
                itemClassesByTypeId.Add(c.TypeId, itemClass);
                c.Setup(itemClass, this);
            }
            return itemClass;
        }
    }
}
