using AlvaroPerez.MergeFactories.Model;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.View
{
    public static class Constants
    {
        public const string AssetBasePath = "AlvaroPerez-MergeFactories/View/";
    }

    [CreateAssetMenu(fileName = AssetFileName, menuName = Constants.AssetBasePath + AssetFileName, order = 1)]
    public class ViewConfiguration : ScriptableObject
    {
        public const string AssetFileName = nameof(ViewConfiguration);

        [Serializable]
        public struct ItemPrefabData
        {
            [SerializeField] private string itemId;
            [SerializeField] private ItemView[] prefabsPerLevel;

            public string TypeId => itemId;
            public IReadOnlyList<ItemView> PrefabsPerLevel => prefabsPerLevel;
        }

        [Header("Board")]
        [SerializeField] private Vector2 cellSize = Vector2.one;
        [Space]
        [Header("Prefabs")]
        [SerializeField] private ItemPrefabData[] itemPrefabDatas;
        [SerializeField] private ItemView defaultItemPrefab;
        [Space]
        [Header("Dragging ghost")]
        [SerializeField] private float ghostDarken = 0.75f;
        [Header("Shake")]
        [SerializeField] private float shakeFrequencyFactor = 7.5f;
        [SerializeField] private Vector2 shakeFrequency = new Vector2(11f, 7f);
        [SerializeField] private Vector2 shakeAmplitude = new Vector2(0.025f, 0.0125f);
        [Header("Input")]
        [SerializeField] private float clickThreshold = 0.2f;

        public Vector2 CellSize => cellSize;
        public float ClickThreshold => clickThreshold;
        public float GhostDarken => ghostDarken;

        public Vector2 ShakeFrequency => shakeFrequencyFactor * shakeFrequency;
        public Vector2 ShakeAmplitude => shakeAmplitude;

        public ItemView GetItemViewPrefab(Item item)
        {
            foreach(var prefabData in itemPrefabDatas)
            {
                if (prefabData.TypeId == item.ItemClass.TypeId)
                {
                    var prefabsPerLevel = prefabData.PrefabsPerLevel;
                    var itemView = prefabsPerLevel[Math.Min(prefabsPerLevel.Count - 1, item.Level)];
                    if (itemView == null)
                    {
                        break;
                    }
                    else
                    {
                        return itemView;
                    }
                }
            }

            return defaultItemPrefab;
        }
    }
}
