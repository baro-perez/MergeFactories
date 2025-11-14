using UnityEngine;
using UnityEditor;
using AlvaroPerez.MergeFactories.DataModel;
using AlvaroPerez.MergeFactories.View;
using AlvaroPerez.MergeFactories.Model;
using AlvaroPerez.MergeFactories.Utils;

namespace AlvaroPerez.MergeFactories.Editor.DataModel
{
    [CustomEditor(typeof(BoardDefinition))]
    public class BoardDefinitionInspector : UnityEditor.Editor
    {
        private const int CellButtonSize = 50;
        private static readonly Color selectedColor = Color.yellow;
        private Vector2Int? resize;

        private int selectedX;
        private int selectedY;

        public override void OnInspectorGUI()
        {
            EditorUtils.DrawScriptProperty(serializedObject);

            var boardDefinition = target as BoardDefinition;
            if (!resize.HasValue &&
                boardDefinition.Rows.Count > 0)
            {
                resize = boardDefinition.Size;
                DoResize(boardDefinition);
            }

            DrawResize(boardDefinition);
            EditorGUILayout.Separator();
            DrawBoard(boardDefinition);
            EditorGUILayout.Separator();

            DrawEditCellWidget(boardDefinition, selectedX, selectedY);
        }

        private void DrawEditCellWidget(
            BoardDefinition boardDefinition,
            int i, int j)
        {
            var prevColor = GUI.backgroundColor;
            GUI.backgroundColor = selectedColor;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUI.backgroundColor = prevColor;
                var cell = boardDefinition.GetCell(i, j);
                string label = LabelOf(cell);

                if (string.IsNullOrEmpty(label))
                {
                    label = "empty";
                }

                GUILayout.Label($"Editing cell {{{i},{j}}} ({label})");

                cell.ItemClass = EditorGUILayout.ObjectField("Item class", cell.ItemClass,
                    typeof(ItemClassSerializable), false) as ItemClassSerializable;
                cell.Level = cell.ItemClass == null ?
                    EditorGUILayout.IntField("Level", cell.Level) :
                    EditorGUILayout.IntSlider("Level", cell.Level, 0, cell.ItemClass.MaxLevel);
            }
        }

        private void DrawResize(BoardDefinition boardDefinition)
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                var resize = this.resize ?? Vector2Int.zero;
                resize = EditorGUILayout.Vector2IntField("Resize", resize);
                resize.x = Mathf.Max(0, resize.x);
                resize.y = Mathf.Max(0, resize.y);
                this.resize = resize;


                if (GUILayout.Button("Apply", GUILayout.ExpandWidth(false)))
                {
                    DoResize(boardDefinition);
                }
            }
        }

        private void DoResize(BoardDefinition boardDefinition)
        {
            var resize = this.resize ?? Vector2Int.zero;
            boardDefinition.Resize(resize.x, resize.y);
            selectedX = 0;
            selectedY = 0;
        }

        private void DrawBoard(BoardDefinition boardDefinition)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.VerticalScope())
                {
                    var modelLibrary = new ModelClassLibrary();
                    for (var i = 0; i < boardDefinition.Rows.Count; ++i)
                    {
                        using (new EditorGUILayout.HorizontalScope())
                        {
                            var row = boardDefinition.Rows[i];
                            for (var j = 0; j < row.Count; ++j)
                            {
                                DrawCellButton(i, row, j);
                            }
                        }
                    }
                }
            }
        }

        private void DrawCellButton(int i, BoardDefinition.Row row, int j)
        {
            var prevColor = GUI.backgroundColor;
            var isSelected = i == selectedX && j == selectedY;
            if (isSelected)
            {
                GUI.backgroundColor = selectedColor;
            }

            var cell = row.Items[j];
            string label = LabelOf(cell);
            if (GUILayout.Button(label,
                GUILayout.Height(CellButtonSize),
                GUILayout.Width(CellButtonSize)))
            {
                SetCellSelected(i, j, cell);
            }

            if (isSelected)
            {
                GUI.backgroundColor = prevColor;
            }
        }

        private void SetCellSelected(int i, int j, BoardDefinition.Cell cell)
        {
            selectedX = i;
            selectedY = j;
        }

        private string LabelOf(BoardDefinition.Cell cell)
        {
            return cell.ItemClass == null ? "" : $"{cell.ItemClass.TypeId}+{cell.Level}";
        }
    }
}

namespace AlvaroPerez.MergeFactories.Editor.View
{
    [CustomEditor(typeof(GameManager))]
    public class GameManagerInspector : UnityEditor.Editor
    {
        private const int CellButtonSize = 50;
        private static readonly Color selectedColor = Color.yellow;

        private int selectedX;
        private int selectedY;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Separator();
            DrawBoarState();
        }

        private void DrawBoarState()
        {
            var gameManager = target as GameManager;
            var board = gameManager?.Board;
            if (board == null)
            {
                return;
            }

            EditorGUILayout.Separator();
            DrawBoard(board);
            EditorGUILayout.Separator();

            DrawInspectCellWidget(board, selectedX, selectedY);
        }

        private void DrawInspectCellWidget(
            Board boardDefinition,
            int i, int j)
        {
            var prevColor = GUI.backgroundColor;
            GUI.backgroundColor = selectedColor;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUI.backgroundColor = prevColor;
                var item = boardDefinition[new IntVector2(i, j)];
                string label = LabelOf(item);

                if (string.IsNullOrEmpty(label))
                {
                    label = "empty";
                }

                GUILayout.Label($"Inspecting cell {{{i},{j}}} ({label})");

                var prevEnabled = GUI.enabled;
                GUI.enabled = false;
                if (item == null)
                {
                    GUILayout.Label("Cell is empty");
                }
                else
                {
                    EditorGUILayout.LabelField("Item class", item.ItemClass.TypeId);
                    if (item.ItemClass != null)
                    {
                        EditorGUILayout.IntSlider("Level", item.Level, 0, item.ItemClass.MaxLevel);
                    }
                }
                GUI.enabled = prevEnabled;
            }
        }

        private void DrawBoard(Board board)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.VerticalScope())
                {
                    var modelLibrary = new ModelClassLibrary();
                    for (var i = 0; i < board.Items.SizeX; ++i)
                    {
                        using (new EditorGUILayout.HorizontalScope())
                        {
                            for (var j = 0; j < board.Items.SizeY; ++j)
                            {
                                DrawCellButton(board, i, j);
                            }
                        }
                    }
                }
            }
        }

        private void DrawCellButton(Board board, int i, int j)
        {
            var prevColor = GUI.backgroundColor;
            var isSelected = i == selectedX && j == selectedY;
            if (isSelected)
            {
                GUI.backgroundColor = selectedColor;
            }

            var item = board[new IntVector2(i, j)];
            string label = LabelOf(item);
            if (GUILayout.Button(label,
                GUILayout.Height(CellButtonSize),
                GUILayout.Width(CellButtonSize)))
            {
                SetCellSelected(i, j, item);
            }

            if (isSelected)
            {
                GUI.backgroundColor = prevColor;
            }
        }

        private void SetCellSelected(int i, int j, Item item)
        {
            selectedX = i;
            selectedY = j;
        }

        private string LabelOf(Item item)
        {
            return item?.ItemClass == null ? "" : $"{item.ItemClass.TypeId}+{item.Level}";
        }
    }
}