using System;
using System.Collections.Generic;
using System.Text;
using AlvaroPerez.MergeFactories.Utils;

namespace AlvaroPerez.MergeFactories.Model
{
    public class Board
    {
        private Array2D<Item> items;
        public IReadOnly2DArray<Item> Items => items;

        public Item this[IntVector2 position]
        {
            get => items[position.x, position.y];
            private set => items[position.x, position.y] = value;
        }

        #region Events
        public readonly struct OnItemPlacedEventArgs
        {
            public readonly Item newItem;

            public OnItemPlacedEventArgs(Item newItem)
            {
                this.newItem = newItem;
            }
        }
        public delegate void OnItemPlacedFn(Board board, OnItemPlacedEventArgs args);
        public event OnItemPlacedFn OnItemPlaced;

        public readonly struct OnItemAboutToRemoveEventArgs
        {
            public readonly Item removingItem;

            public OnItemAboutToRemoveEventArgs(Item removingItem)
            {
                this.removingItem = removingItem;
            }
        }
        public delegate void OnItemAboutToRemoveFn(Board board, OnItemAboutToRemoveEventArgs args);
        public event OnItemAboutToRemoveFn OnItemAboutToRemove;
        #endregion


        private HashSet<IntVector2> reusableSet = null;
        private HashSet<IntVector2> ReusableSet => reusableSet ??
            (reusableSet = new HashSet<IntVector2>());

        private Queue<IntVector2> reusableQueue = null;

        public Board(int w, int h)
        {
            this.items = new Array2D<Item>(w, h);
        }

        public void RemoveItem(Item item)
        {
            if (!InRange(item.Position))
            {
                throw new System.ArgumentOutOfRangeException(
                    $"{nameof(item)}.{nameof(item.Position)}");
            }

            if (this[item.Position] == null)
            {
                throw new System.InvalidOperationException(
                    $"Cell {{{item.Position.x}, {item.Position.y}}} was empty");
            }

            OnItemAboutToRemove?.Invoke(this, new OnItemAboutToRemoveEventArgs(item));
            this[item.Position] = null;
            item.Position = default;
        }

        public void PlaceItem(Item item, IntVector2 position)
        {
            if (!InRange(position))
            {
                throw new System.ArgumentOutOfRangeException(nameof(position));
            }

            if (this[position] != null)
            {
                throw new System.InvalidOperationException(
                    $"Cell {{{position.x}, {position.y}}} already occupied by {this[position]}");
            }

            this[position] = item;
            item.Position = position;
            item.Board = this;
            OnItemPlaced?.Invoke(this, new OnItemPlacedEventArgs(item));
        }

        public void Tick(float deltaTime)
        {
            foreach (var item in items)
            {
                item?.Tick(this, deltaTime);
            }
        }

        private Queue<IntVector2> ReusableQueue => reusableQueue ??
            (reusableQueue = new Queue<IntVector2>());

        #region Find Empty Position
        public IntVector2? FindEmptyPosition(IntVector2 referencePosition)
        {
            var visited = ReusableSet;
            visited.Clear();
            var nextVisit = ReusableQueue;
            nextVisit.Clear();
            nextVisit.Enqueue(referencePosition);
            visited.Add(referencePosition);

            // Explore the map by traversing contiguous positions from the source
            while (nextVisit.Count > 0)
            {
                var next = nextVisit.Dequeue();
                if (this[next] == null)
                {
                    return next;
                }
                EnqueueContiguousPositions(visited, nextVisit, next);
            }

            return default;
        }

        private void EnqueueContiguousPositions(
            HashSet<IntVector2> visited,
            Queue<IntVector2> nextVisit, 
            IntVector2 origin)
        {
            EnqueuePosition(visited, nextVisit, origin.x + 1, origin.y);
            EnqueuePosition(visited, nextVisit, origin.x - 1, origin.y);
            EnqueuePosition(visited, nextVisit, origin.x, origin.y + 1);
            EnqueuePosition(visited, nextVisit, origin.x, origin.y - 1);
        }

        private void EnqueuePosition(
            HashSet<IntVector2> visited, 
            Queue<IntVector2> nextVisit,
            int x,
            int y)
        {
            var position = new IntVector2(x, y);
            if (InRange(position) &&
                !visited.Contains(position))
            {
                nextVisit.Enqueue(position);
                visited.Add(position);
            }
        }

        private bool InRange(IntVector2 position)
        {
            return
                position.x >= 0 &&
                position.y >= 0 &&
                position.x < items.SizeX &&
                position.y < items.SizeY;
        }
        #endregion

        #region Serialization

        public static class Serialization
        {
            public const string SizeSeparator = "x";
            public const string ItemSeparator = "|";
            public const string ItemsStart = "{";
            public const string ItemsEnd = "}";
        }

        public string Serialize()
        {
            var sb = new StringBuilder();
            sb.Append(Items.SizeX.ToString());
            sb.Append(Serialization.SizeSeparator);
            sb.Append(Items.SizeY.ToString());
            sb.Append(Serialization.ItemsStart);

            bool anyItems = false;
            foreach(var item in items)
            {
                if (item == null)
                {
                    continue;
                }

                anyItems = true;
                sb.Append(item.Serialize());
                sb.Append(Serialization.ItemSeparator);
            }

            if (anyItems)
            {
                sb.Remove(sb.Length - Serialization.ItemSeparator.Length, Serialization.ItemSeparator.Length);
            }
            sb.Append(Serialization.ItemsEnd);

            return sb.ToString();
        }

        public static Board Deserialize(string str,
            IReadOnlyDictionary<string, ItemClass> itemClasses,
            Action<Board> onBoardCreated)
        {
            int tokenStart = 0;

            var w = SerializationUtils.DeserializeInt(str, ref tokenStart, Serialization.SizeSeparator);
            var h = SerializationUtils.DeserializeInt(str, ref tokenStart, Serialization.ItemsStart);

            var board = new Board(w, h);
            onBoardCreated?.Invoke(board);

            // Items
            SerializationUtils.DeserializeCollection(str,
                Serialization.ItemsEnd, Serialization.ItemSeparator, ref tokenStart,
                token =>
                {
                    var item = Item.Deserialize(token, itemClasses);
                    board.PlaceItem(item, item.Position);
                });

            return board;
        }
        #endregion
    }
}