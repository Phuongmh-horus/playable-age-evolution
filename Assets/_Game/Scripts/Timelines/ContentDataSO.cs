using System.Collections.Generic;
using GamePlay.Entities;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewContent", menuName = "Game Config/Content", order = 4)]
public class ContentDataSO : ScriptableObject
{
    [Header("Content Information")]
    [Tooltip("ID duy nhất của content")]
    public int ContentId;

    [Tooltip("Tên content (để dễ quản lý)")]
    public string ContentName;

    [Tooltip("Mô tả content")]
    [TextArea(2, 4)]
    public string Description;

    [System.Serializable]
    public class SegmentData
    {
        public string SegmentName = "Main";
        public float Length = 100f;
        public float HeightOffset = 0f;
        public float RoadLength = -1f;
        public Color SegmentColor = new Color(0.7f, 0.85f, 1f, 0.25f);
        public List<SpawnableObject> SpawnableObjects = new List<SpawnableObject>();
    }

    [Header("Segments")]
    public List<SegmentData> Segments = new List<SegmentData>();

    [Header("Legacy Content (Fallback)")]
    [Tooltip("Dữ liệu cũ nếu chưa dùng Segments")]
    public List<SpawnableObject> SpawnableObjects = new List<SpawnableObject>();

    /// <summary>
    /// Lấy tất cả objects theo loại
    /// </summary>
    public List<SpawnableObject> GetObjectsByType(EntityType type)
    {
        List<SpawnableObject> results = new List<SpawnableObject>();
        foreach (var seg in Segments)
        {
            if (seg.SpawnableObjects != null)
                results.AddRange(seg.SpawnableObjects.FindAll(obj => obj.Prefab != null && obj.Prefab.EntityType == type));
        }
        return results;
    }

    /// <summary>
    /// Lấy object tại vị trí gần nhất
    /// </summary>
    public SpawnableObject GetObjectAtPosition(float position, float tolerance = 1f)
    {
        foreach (var seg in Segments)
        {
            if (seg.SpawnableObjects == null) continue;
            var found = seg.SpawnableObjects.Find(obj => Mathf.Abs(obj.PositionOnMap - position) <= tolerance);
            if (found != null) return found;
        }
        return null;
    }

    private void OnValidate()
    {
        // AUTO-SORT DISABLED: Prevents items from reordering during editing
        // This was causing DataIndex mismatches when editing property overrides
        // Use the "Sort by Position" button in the inspector to manually sort

        // SpawnableObjects.Sort((a, b) => a.PositionOnMap.CompareTo(b.PositionOnMap));

#if UNITY_EDITOR
        // Validate and fix shared property override references
        ValidatePropertyOverrideReferences();
#endif
    }

#if UNITY_EDITOR
    /// <summary>
    /// Manually sort SpawnableObjects by PositionOnMap
    /// Call this when you want to reorder items
    /// </summary>
    [ContextMenu("Sort by Position")]
    public void SortByPosition()
    {
        foreach (var seg in Segments)
        {
            if (seg.SpawnableObjects != null)
                seg.SpawnableObjects.Sort((a, b) => a.PositionOnMap.CompareTo(b.PositionOnMap));
        }
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif

#if UNITY_EDITOR
    /// <summary>
    /// Validate that no property overrides are shared between multiple SpawnableObjects
    /// </summary>
    private void ValidatePropertyOverrideReferences()
    {
        var seenReferences = new System.Collections.Generic.HashSet<ItemUnitPropertyOverride>();
        bool foundShared = false;

        foreach (var seg in Segments)
        {
            if (seg.SpawnableObjects == null) continue;
            foreach (var obj in seg.SpawnableObjects)
            {
                if (obj.propertyOverrides != null)
                {
                    foreach (var propertyOverride in obj.propertyOverrides)
                    {
                        if (propertyOverride != null)
                        {
                            if (!seenReferences.Add(propertyOverride))
                            {
                                // Shared reference detected!
                                foundShared = true;
                                Debug.LogWarning($"[ContentDataSO] Shared property override reference detected! This can cause unexpected behavior.");
                            }
                        }
                    }
                }
            }
        }

        if (foundShared)
        {
            Debug.LogWarning($"[ContentDataSO] Use the 'Fix Shared References' button in the inspector to resolve this issue.");
        }
    }
#endif
}
