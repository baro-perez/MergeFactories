using System;
using System.Collections.Generic;
using System.Text;
using AlvaroPerez.MergeFactories.Utils;

namespace AlvaroPerez.MergeFactories.Model
{
    public class Item
    {
        public ItemClass ItemClass { get; }
        public int Level { get; }
        public int MaxLevel => ItemClass.MaxLevel;

        public void Tick(Board board, float deltaTime)
        {
            foreach (var component in components)
            {
                component.Tick(board, this, deltaTime);
            }
        }

        // If we wanted this code to run in remote, 
        // we'd probably want to reimplement Vector2Int without using Unity's library
        public IntVector2 Position { get; set; } = default;
        public Board Board { get; set; } = default;

        public List<IItemComponent> components = new List<IItemComponent>();

        public Item(ItemClass itemClass, int level)
        {
            ItemClass = itemClass;
            Level = level;
        }

        public IReadOnlyList<IItemComponent> Components => components;

        public bool CanBeMergedWith(Item b)
        {
            var canBeMerged =
                this != b &&
                Level < MaxLevel &&
                ItemClass.Equals(b.ItemClass) && 
                b.Level == Level;

            if (!canBeMerged)
            {
                return false;
            }

            foreach (var component in components)
            {
                if (!component.CanBeMerged(Board, this, b))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Precondition: <see cref="CanBeMergedWith"/>
        /// </summary>
        public Item MergeWith(Item b)
        {
            if (!CanBeMergedWith(b))
            {
                throw new InvalidOperationException($"{this} cannot be merged with {b}");
            }

            var newItem = ItemClass.Create(Level + 1);
            var position = b.Position;

            foreach (var component in components)
            {
                component.OnMerge(Board, newItem, ref position, this, b);
            }

            Board.RemoveItem(this);
            Board.RemoveItem(b);
            Board.PlaceItem(newItem, position);
            return newItem;
        }

        internal void AddComponent(IItemComponent itemComponent)
        {
            components.Add(itemComponent);
        }

        public override string ToString()
        {
            return $"{ItemClass.TypeId} lvl {Level}";
        }

        internal void Activate()
        {
            foreach (var component in components)
            {
                component.Activate(Board, this);
            }
        }

        #region Serialization

        public static class Serialization
        {
            public const string Separator = ",";
            public const string ComponentSeparator = "+";
            public const string ComponentsStart = "(";
            public const string ComponentsEnd = ")";
        }

        public string Serialize()
        {
            var sb = new StringBuilder();
            sb.Append(ItemClass.TypeId.ToString());
            sb.Append(Serialization.Separator);
            sb.Append(Level.ToString());
            sb.Append(Serialization.Separator);
            sb.Append(Position.x.ToString());
            sb.Append(Serialization.Separator);
            sb.Append(Position.y.ToString());
            sb.Append(Serialization.ComponentsStart);

            var componentSerializationHelper = new ComponentSerializationHelper(ItemClass.GetLevelData(Level));

            foreach (var component in components)
            {
                sb.Append(componentSerializationHelper.Serialize(component));
                sb.Append(Serialization.ComponentSeparator);
            }

            if (components.Count > 0)
            {
                sb.Remove(sb.Length - Serialization.ComponentSeparator.Length, Serialization.ComponentSeparator.Length);
            }
            sb.Append(Serialization.ComponentsEnd);

            return sb.ToString();
        }


        public static Item Deserialize(string str,
            IReadOnlyDictionary<string, ItemClass> itemClasses)
        {
            int tokenStart = 0;

            var typeId = SerializationUtils.DeserializeString(str, ref tokenStart, Serialization.Separator);
            var level = SerializationUtils.DeserializeInt(str, ref tokenStart, Serialization.Separator);
            var x = SerializationUtils.DeserializeInt(str, ref tokenStart, Serialization.Separator);
            var y = SerializationUtils.DeserializeInt(str, ref tokenStart, Serialization.ComponentsStart);

            if (!itemClasses.TryGetValue(typeId, out var itemClass))
            {
                throw new InvalidOperationException($"Unknown item class {typeId}");
            }

            var item = itemClass.Create(level);
            item.Position = new IntVector2(x, y);

            var componentSerializationHelper = new ComponentSerializationHelper(itemClass.GetLevelData(level));
            // Items
            SerializationUtils.DeserializeCollection(str,
                Serialization.ComponentsEnd, Serialization.ComponentSeparator, ref tokenStart,
                token =>
                {
                    var component = componentSerializationHelper.Deserialize(token);
                    item.AddComponent(component);
                });

            return item;
        }

        #endregion
    }
}
