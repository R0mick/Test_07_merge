#if UNITY_EDITOR
using _Scripts.InventorySystem.Data;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomEditor(typeof(ItemDataSo), true)] // true = inheritance 
    public class ItemDataSoEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var item = (ItemDataSo)target;

            if (item.Width <= 0 || item.Height <= 0)
            {
                EditorGUILayout.HelpBox("Width и Height должны быть больше 0", MessageType.Warning);
                return;
            }
            
            int size = item.Width * item.Height;
            while (item.ShapeData.Count < size)
                item.ShapeData.Add(false);
            while (item.ShapeData.Count > size)
                item.ShapeData.RemoveAt(item.ShapeData.Count - 1);

            EditorGUILayout.LabelField("Shape Mask", EditorStyles.boldLabel);

            for (int y = 0; y < item.Height; y++)
            {
                EditorGUILayout.BeginHorizontal();
                for (int x = 0; x < item.Width; x++)
                {
                    int index = y * item.Width + x;
                    item.ShapeData[index] = EditorGUILayout.Toggle(item.ShapeData[index], GUILayout.Width(20));
                }
                EditorGUILayout.EndHorizontal();
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(item);
            }
        }
    }
}
#endif