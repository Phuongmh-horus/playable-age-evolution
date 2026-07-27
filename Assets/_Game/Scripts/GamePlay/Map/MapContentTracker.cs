using GamePlay.Entities;
using GamePlay.Items;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay.Map
{
    /// <summary>
    /// Component attach vào mỗi spawned object để track metadata
    /// Enables bidirectional lookup: scene instance ↔ ContentDataSO
    /// </summary>
    public class MapContentTracker : MonoBehaviour
    {
        [SerializeField] private GameObject originalPrefab;
        [SerializeField] private int dataIndex = -1;
        [SerializeField] private EntityType objectType;

        /// <summary>
        /// Property overrides stored in scene (temporary until bake)
        /// This prevents direct modification of ContentDataSO
        /// </summary>
        [SerializeReference]
        public List<ItemUnitPropertyOverride> propertyOverrides = new List<ItemUnitPropertyOverride>();

        public GameObject OriginalPrefab => originalPrefab;
        public int DataIndex
        {
            get => dataIndex;
            set => dataIndex = value;
        }
        public EntityType ObjectType => objectType;

        /// <summary>
        /// Initialize tracker với metadata
        /// </summary>
        public void Initialize(GameObject prefab, int index, EntityType type)
        {
            originalPrefab = prefab;
            dataIndex = index;
            objectType = type;
        }

        /// <summary>
        /// Update khi object được move trong editor
        /// </summary>
        public void MarkDirty()
        {
            // Mark for sync
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(gameObject);
#endif
        }
    }
}
