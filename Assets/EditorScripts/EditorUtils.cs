
using UnityEngine;
using UnityEditor;

namespace AlvaroPerez.MergeFactories.Editor
{
    public static class EditorUtils
    {
        public static void DrawScriptProperty(SerializedObject serializedObject)
        {
            var prevEnabled = GUI.enabled;
            GUI.enabled = false;
            EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
            GUI.enabled = prevEnabled;
        }
    }
}
