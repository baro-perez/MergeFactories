using AlvaroPerez.MergeFactories.Model;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.DataModel
{
    public abstract class ItemComponentClassSerializable : ScriptableObject
    {
        public abstract IItemComponentClass Instantiate();
        public abstract void Setup(
            IItemComponentClass componentClass,
            ModelClassLibrary modelLibrary);
    }
}
