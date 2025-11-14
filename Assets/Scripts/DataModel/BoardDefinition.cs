using AlvaroPerez.MergeFactories.Model;
using AlvaroPerez.MergeFactories.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.DataModel
{
    [CreateAssetMenu(fileName = AssetFileName, menuName = Constants.AssetBasePath + AssetFileName, order = 1)]
    public class BoardDefinition : ScriptableObject
    {
        public const string AssetFileName = nameof(BoardDefinition);

        [System.Serializable]
        public class Cell
        {
            [SerializeField] private ItemClassSerializable itemClass = null;
            [SerializeField] private int level = 0;

            public ItemClassSerializable ItemClass { get => itemClass; set => itemClass = value; }
            public int Level { get => level; set => level = value; }
        }

        [System.Serializable]
        public class Row
        {
            [SerializeField] private Cell[] items = new Cell[5];

            public Row()
            {
            }

            public Row(Cell[] items)
            {
                this.items = items;
            }

            public Cell[] Items => items;
            public int Count => items.Length;
        }
         
        [SerializeField] private Row[] rows = new Row[5];

        public IReadOnlyList<Row> Rows => rows;

        public Vector2Int Size => Rows == null ? Vector2Int.zero :
            new Vector2Int(Rows.Count, Rows.Count <= 0 ? 0 : (Rows[0]?.Count ?? 0));

        public ModelClassLibrary PopulateBoard(Board board)
        {
            var modelLibrary = new ModelClassLibrary();
            for (var i = 0; i < rows.Length; ++i)
            {
                var row = rows[i];
                for (var j = 0; j < row.Count; ++j)
                {
                    var cellData = row.Items[j];
                    if (cellData.ItemClass != null)
                    {
                        var itemClass = modelLibrary.GetOrCreate(cellData.ItemClass);
                        var newItem = itemClass.Create(cellData.Level);
                        board.PlaceItem(newItem, new IntVector2(i, j));
                    }
                }
            }

            return modelLibrary;
        }

        public void Resize(int x, int y)
        {
            // Create a new array and populate with existing data
            rows = Enumerable.Range(0, x).Select(i =>
                new Row(Enumerable.Range(0, y).Select(j => 
                    GetCell(i, j) ?? new Cell()
                ).ToArray())).ToArray();
        }

        public Cell GetCell(int i, int j)
        {
            if (i >= rows.Length)
            {
                return null;
            }

            var row = rows[i];
            if (j >= row.Count)
            {
                return null;
            }

            return row.Items[j];
        }
    }
}
