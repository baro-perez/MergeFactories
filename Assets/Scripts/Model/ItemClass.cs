using System;
using System.Collections.Generic;

namespace AlvaroPerez.MergeFactories.Model
{
    /// <summary>
    /// Holds the information to create an <see cref="Item"/>
    /// </summary>
    public class ItemClass
    {
        public readonly struct Level
        {
            public readonly IReadOnlyList<IItemComponentClass> componentClasses;

            public Level(IReadOnlyList<IItemComponentClass> componentClasses)
            {
                this.componentClasses = componentClasses;
            }
        }

        public string TypeId { get; private set; }
        public int MaxLevel { get; private set; }
        public IReadOnlyList<Level> Levels { get; private set; }

        public ItemClass()
        {
        }
        
        public void Setup(int maxLevel, string typeId, IReadOnlyList<Level> levels)
        {
            this.MaxLevel = maxLevel;
            this.TypeId = typeId;
            this.Levels = levels;
        }

        public Item Create(int level)
        {
            var item = new Item(this, level);
            var levelData = GetLevelData(level);

            foreach (var componentClass in levelData.componentClasses)
            {
                item.AddComponent(componentClass.Create());
            }

            return item;
        }

        public Level GetLevelData(int level)
        {
            return Levels[Math.Max(0, Math.Min(Levels.Count - 1, level))];
        }
    }
}
