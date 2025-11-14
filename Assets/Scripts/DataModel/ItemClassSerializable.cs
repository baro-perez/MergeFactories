using AlvaroPerez.MergeFactories.Model;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.DataModel
{
    [CreateAssetMenu(fileName = AssetFileName, menuName = Constants.AssetBasePath + AssetFileName, order = 1)]
    public class ItemClassSerializable : ScriptableObject
    {
        public const string AssetFileName = "ItemClass";

        [SerializeField] private int maxLevel = 1;
        [SerializeField] private string typeId = "";
        [SerializeField] private LevelDefinition[] levels = new LevelDefinition[0];

        public string TypeId => typeId;
        public int MaxLevel => maxLevel;

        [System.Serializable]
        public class LevelDefinition
        {
            [SerializeField] private ItemComponentClassSerializable[] components = new ItemComponentClassSerializable[0];

            public ItemClass.Level Create(ModelClassLibrary modelLibrary)
            {
                return new ItemClass.Level(
                    components.Select(c => modelLibrary.GetOrCreate(c)).ToArray()
                    );
            }
        }

        public void Setup(ItemClass itemClass, ModelClassLibrary modelLibrary)
        {
            itemClass.Setup(MaxLevel, TypeId, 
                levels.Select(level => level.Create(modelLibrary)).ToArray());
        }
    }
}
