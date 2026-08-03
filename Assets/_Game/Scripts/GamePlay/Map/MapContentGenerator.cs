using System.Collections;
using System.Collections.Generic;
using GamePlay.Entities;
using GamePlay.Items;
using GamePlay.Roads;
using Pools;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GamePlay.Map
{
    /// <summary>
    /// Runtime content spawner for a generated map.
    /// [FIX] All PoolManager.Get() calls are now wrapped with try-catch fallback to Instantiate()
    public class MapContentGenerator : MonoBehaviour
    {
        public Vector3 Position => transform.position;

        [Header("Data")]
        [SerializeField] private ContentDataSO contentData;
        [SerializeField] private ContentDataSO contentTowerZoneData;
        [SerializeField] private MapGenerator mapGenerator;
        [Header("Startup Performance")]
        [SerializeField, Min(1)] private int spawnItemsPerFrame = 20;

        public readonly List<ItemUnit> generatedObjects = new List<ItemUnit>();
        public readonly HashSet<float> MilestonePoints = new HashSet<float>();

        public Transform GateNewEraTrans { get; private set; }

        [Header("Random Content Generation (Optional)")]
        [SerializeField] private List<GameObject> spawnablePrefabs;
        [SerializeField] private float laneWidth = 4f;
        [SerializeField] private float spawnChance = 0.3f;
        [SerializeField] private float minDistanceBetweenObjects = 5f;

        private readonly Dictionary<GameObject, GameObject> instanceToPrefabMap = new Dictionary<GameObject, GameObject>();

        private static ItemUnit SafeSpawnItemUnit(ItemUnit prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            if (prefab == null) return null;

            // Try Pools.Spawn extension first (if it exists on the type)
            try
            {
                var spawned = prefab.Spawn(pos, rot, parent);
                if (spawned != null) return spawned;
            }
            catch { }

            // Direct Instantiate fallback — always works in Luna
            return Instantiate(prefab, pos, rot, parent);
        }

        private static MilestoneOnMap SafeSpawnMilestone(MilestoneOnMap prefab)
        {
            if (prefab == null) return null;
            try
            {
                var spawned = prefab.Spawn();
                if (spawned != null) return spawned;
            }
            catch { }
            return Instantiate(prefab);
        }

        public void GenerateContentData(ContentDataSO contentDataSo, bool initializeItems = true)
        {
            contentData = contentDataSo;
            contentTowerZoneData = null;
            SpawnObjectsFromContent(destroyImmediate: true, initializeItems: initializeItems);
        }

        public void GenerateContentData(ContentDataSO contentDataSo, ContentDataSO towerZoneDataSo, bool initializeItems = true)
        {
            contentData = contentDataSo;
            contentTowerZoneData = towerZoneDataSo;
            SpawnObjectsFromContent(destroyImmediate: true, initializeItems: initializeItems);
        }

        public IEnumerator GenerateContentDataAsync(ContentDataSO contentDataSo, bool initializeItems = true, int customBatchSize = -1)
        {
            contentData = contentDataSo;
            contentTowerZoneData = null;
            int batchSize = customBatchSize > 0 ? customBatchSize : spawnItemsPerFrame;
            yield return CoSpawnObjectsFromContentBatched(destroyImmediate: true, initializeItems: initializeItems, batchSize: batchSize);
        }

        public IEnumerator GenerateContentDataAsync(
            ContentDataSO contentDataSo,
            ContentDataSO towerZoneDataSo,
            bool initializeItems = true,
            int customBatchSize = -1)
        {
            contentData = contentDataSo;
            contentTowerZoneData = towerZoneDataSo;
            int batchSize = customBatchSize > 0 ? customBatchSize : spawnItemsPerFrame;
            yield return CoSpawnObjectsFromContentBatched(destroyImmediate: true, initializeItems: initializeItems, batchSize: batchSize);
        }

        public void ClearContent()
        {
            ClearGeneratedContent(destroyImmediate: true);
        }

        public bool HasPrebakedContent()
        {
            if (mapGenerator != null)
            {
                var segments = mapGenerator.GetActiveSegments();
                if (segments != null)
                {
                    foreach (var seg in segments)
                    {
                        if (seg == null) continue;
                        for (int i = 0; i < seg.Transform.childCount; i++)
                        {
                            var child = seg.Transform.GetChild(i);
                            if (child != null && child.GetComponent<ItemUnit>() != null && !IsRoadSegmentRoot(child))
                                return true;
                        }
                    }
                }
            }
            return false;
        }

        public void UsePrebakedContent(bool initializeItems)
        {
            MilestonePoints.Clear();
            generatedObjects.Clear();
            instanceToPrefabMap.Clear();
            GateNewEraTrans = null;

            if (mapGenerator != null)
            {
                var segments = mapGenerator.GetActiveSegments();
                if (segments != null)
                {
                    foreach (var seg in segments)
                    {
                        if (seg == null) continue;
                        for (int i = 0; i < seg.Transform.childCount; i++)
                        {
                            var child = seg.Transform.GetChild(i);
                            if (child == null) continue;
                            var item = child.GetComponent<ItemUnit>();
                            if (item == null) continue;
                            if (IsRoadSegmentRoot(item.transform)) continue;

                            if (initializeItems && Application.isPlaying)
                                item.Initialize();

                            generatedObjects.Add(item);

                            if (item.EntityType == EntityType.GateNewEra)
                                GateNewEraTrans = item.transform;

                            if (item.EntityType == EntityType.FinishTower)
                            {
                                float positionOnMap = item.transform.position.z - Position.z;
                                MilestonePoints.Add(positionOnMap);
                            }
                        }
                    }
                }
            }
        }

        private static bool IsRoadSegmentRoot(Transform target)
        {
            if (target == null) return false;
            var segment = target.GetComponent<RoadSegment>();
            return segment != null;
        }

        public void SetPositionOnMap(Transform trans, float positionOnMap)
        {
            if (trans == null) return;
            Vector3 spawnPosition = Position + Vector3.forward * positionOnMap;
            trans.position = spawnPosition;
            trans.rotation = Quaternion.identity;
        }

        public bool TryGetFarthestFinishTowerWorldPosition(out Vector3 worldPosition)
        {
            worldPosition = default;

            if (generatedObjects == null || generatedObjects.Count == 0)
            {
                return false;
            }

            bool found = false;
            float maxZ = float.MinValue;

            for (int i = 0; i < generatedObjects.Count; i++)
            {
                var item = generatedObjects[i];
                if (item == null || item.EntityType != EntityType.FinishTower)
                {
                    continue;
                }

                Vector3 candidate = item.transform.position;
                if (!found || candidate.z > maxZ)
                {
                    found = true;
                    maxZ = candidate.z;
                    worldPosition = candidate;
                }
            }

            return found;
        }

        // [FIX] Use SafeSpawnMilestone to avoid pool registry exceptions
        public MilestoneOnMap SpawnMilestoneItem(MilestoneOnMap milestonePrefab)
        {
            if (milestonePrefab == null) return null;

            float positionOnMap = 0f;
            if (MilestonePoints.Count > 0)
            {
                bool hasValue = false;
                foreach (float value in MilestonePoints)
                {
                    if (!hasValue || value < positionOnMap)
                    {
                        positionOnMap = value;
                        hasValue = true;
                    }
                }
            }

            MilestoneOnMap result = SafeSpawnMilestone(milestonePrefab);

            result.transform.SetParent(transform);
            SetPositionOnMap(result.transform, positionOnMap);
            return result;
        }

        #region Spawn from ContentDataSO

        [ContextMenu("Spawn Objects From Content Data")]
        private void SpawnObjectsFromContentData()
        {
            SpawnObjectsFromContent(destroyImmediate: true, initializeItems: true);
        }

        private void SpawnObjectsFromContent(bool destroyImmediate, bool initializeItems)
        {
            if (contentData == null && contentTowerZoneData == null)
            {
                Debug.LogWarning("[MapContentGenerator] ContentData and TowerZoneData are not set.");
                return;
            }

            ClearGeneratedContent(destroyImmediate);
            SpawnFromContentData(contentData, initializeItems, false);
            SpawnFromContentData(contentTowerZoneData, initializeItems, true);
        }

        
        private void SpawnFromContentData(ContentDataSO sourceData, bool initializeItems, bool isTowerZone)
        {
            if (sourceData == null)
                return;

            if (sourceData.Segments != null && sourceData.Segments.Count > 0)
            {
                for (int segIdx = 0; segIdx < sourceData.Segments.Count; segIdx++)
                {
                    var seg = sourceData.Segments[segIdx];
                    Transform parentSegment = transform;
                    if (mapGenerator != null && mapGenerator.GetActiveSegments().Count > 0)
                    {
                        int targetIndex = segIdx;
                        if (isTowerZone && contentData != null && contentData.Segments != null)
                        {
                            targetIndex += contentData.Segments.Count;
                        }

                        if (targetIndex < mapGenerator.GetActiveSegments().Count)
                            parentSegment = mapGenerator.GetActiveSegments()[targetIndex].Transform;
                        else
                            parentSegment = mapGenerator.GetActiveSegments()[mapGenerator.GetActiveSegments().Count - 1].Transform;
                    }

                    if (seg.SpawnableObjects != null)
                    {
                        for (int i = 0; i < seg.SpawnableObjects.Count; i++)
                        {
                            var spawnable = seg.SpawnableObjects[i];
                            SpawnSingleObject(spawnable, parentSegment, initializeItems, sourceData, segIdx, i);
                        }
                    }
                }
            }

            if (sourceData.SpawnableObjects != null && sourceData.SpawnableObjects.Count > 0)
            {
                Transform parentSegment = transform;
                if (mapGenerator != null && mapGenerator.GetActiveSegments().Count > 0)
                {
                    if (isTowerZone)
                    {
                        var segments = mapGenerator.GetActiveSegments();
                        parentSegment = segments[segments.Count - 1].Transform;
                    }
                    else
                    {
                        parentSegment = mapGenerator.GetActiveSegments()[0].Transform;
                    }
                }

                for (int i = 0; i < sourceData.SpawnableObjects.Count; i++)
                {
                    var spawnable = sourceData.SpawnableObjects[i];
                    SpawnSingleObject(spawnable, parentSegment, initializeItems, sourceData, -1, i);
                }
            }
        }

        
        private void SpawnSingleObject(SpawnableObject spawnable, Transform parentSegment, bool initializeItems, ContentDataSO sourceData = null, int segmentIdx = -1, int itemIdx = -1)
        {
            if (spawnable == null || spawnable.Prefab == null) return;

            if (spawnable.Prefab.EntityType == EntityType.FinishTower)
                MilestonePoints.Add(spawnable.PositionOnMap);

            Vector3 segmentBasePos = Position;
            if (parentSegment != transform && parentSegment != null)
            {
                segmentBasePos = parentSegment.position;
            }

            Vector3 spawnPosition = segmentBasePos + Vector3.forward * spawnable.PositionOnMap + spawnable.PositionOffset;
            Quaternion spawnRotation = Quaternion.Euler(spawnable.Rotation);

            ItemUnit itemUnit = SafeSpawnItemUnit(spawnable.Prefab, spawnPosition, spawnRotation, parentSegment);

            if (itemUnit == null)
            {
                Debug.LogError($"[MapContentGenerator] Failed to spawn object from data.");
                return;
            }

            itemUnit.transform.localScale = spawnable.Scale;
            spawnable.ApplyPropertyOverrides(itemUnit);

#if UNITY_EDITOR
            if (sourceData != null)
            {
                var linker = itemUnit.gameObject.GetComponent<ContentDataLinker>();
                if (linker == null) linker = itemUnit.gameObject.AddComponent<ContentDataLinker>();
                linker.Link(sourceData, segmentIdx, itemIdx, spawnable.PositionOnMap, spawnable.Scale);
            }
#endif

            if (initializeItems && Application.isPlaying)
                itemUnit.Initialize();

            generatedObjects.Add(itemUnit);
            instanceToPrefabMap[itemUnit.gameObject] = spawnable.Prefab.gameObject;

            if (itemUnit.EntityType == EntityType.GateNewEra)
                GateNewEraTrans = itemUnit.transform;
        }

        
        private struct SpawnTask
        {
            public SpawnableObject Spawnable;
            public Transform Parent;
            public ContentDataSO SourceData;
            public int SegmentIndex;
            public int ItemIndex;
        }

        private IEnumerator CoSpawnObjectsFromContentBatched(bool destroyImmediate, bool initializeItems, int batchSize)
        {
            if (contentData == null && contentTowerZoneData == null)
            {
                Debug.LogWarning("[MapContentGenerator] ContentData and TowerZoneData are not set.");
                yield break;
            }

            ClearGeneratedContent(destroyImmediate);

            int safeBatchSize = Mathf.Max(1, batchSize);
            int spawnedThisBatch = 0;
            Vector3 basePosition = Position;

            List<SpawnTask> allTasks = new List<SpawnTask>();

            void EnqueueData(ContentDataSO data, bool isTowerZone)
            {
                if (data != null)
                {
                    if (data.Segments != null && data.Segments.Count > 0)
                    {
                        for (int segIdx = 0; segIdx < data.Segments.Count; segIdx++)
                        {
                            Transform parentSegment = transform;
                            if (mapGenerator != null && mapGenerator.GetActiveSegments().Count > 0)
                            {
                                int targetIndex = segIdx;
                                if (isTowerZone && contentData != null && contentData.Segments != null)
                                {
                                    targetIndex += contentData.Segments.Count;
                                }

                                if (targetIndex < mapGenerator.GetActiveSegments().Count)
                                    parentSegment = mapGenerator.GetActiveSegments()[targetIndex].Transform;
                                else
                                    parentSegment = mapGenerator.GetActiveSegments()[mapGenerator.GetActiveSegments().Count - 1].Transform;
                            }

                            var seg = data.Segments[segIdx];
                            if (seg.SpawnableObjects != null)
                            {
                                for (int i = 0; i < seg.SpawnableObjects.Count; i++)
                                {
                                    allTasks.Add(new SpawnTask { Spawnable = seg.SpawnableObjects[i], Parent = parentSegment, SourceData = data, SegmentIndex = segIdx, ItemIndex = i });
                                }
                            }
                        }
                    }

                    if (data.SpawnableObjects != null && data.SpawnableObjects.Count > 0)
                    {
                        Transform parentSegment = transform;
                        if (mapGenerator != null && mapGenerator.GetActiveSegments().Count > 0)
                        {
                            if (isTowerZone)
                            {
                                var activeSegs = mapGenerator.GetActiveSegments();
                                parentSegment = activeSegs[activeSegs.Count - 1].Transform;
                            }
                            else
                            {
                                parentSegment = mapGenerator.GetActiveSegments()[0].Transform;
                            }
                        }

                        for (int i = 0; i < data.SpawnableObjects.Count; i++)
                        {
                            allTasks.Add(new SpawnTask { Spawnable = data.SpawnableObjects[i], Parent = parentSegment, SourceData = data, SegmentIndex = -1, ItemIndex = i });
                        }
                    }
                }
            }

            EnqueueData(contentData, false);
            EnqueueData(contentTowerZoneData, true);

            if (generatedObjects.Capacity < allTasks.Count)
            {
                generatedObjects.Capacity = allTasks.Count;
            }

            for (int index = 0; index < allTasks.Count; index++)
            {
                var task = allTasks[index];
                var spawnable = task.Spawnable;
                var parentTrans = task.Parent;

                if (spawnable == null || spawnable.Prefab == null) continue;

                if (spawnable.Prefab.EntityType == EntityType.FinishTower)
                    MilestonePoints.Add(spawnable.PositionOnMap);

                Vector3 segmentBasePos = basePosition;
                if (parentTrans != transform && parentTrans != null)
                {
                    segmentBasePos = parentTrans.position;
                }

                Vector3 spawnPosition = segmentBasePos + Vector3.forward * spawnable.PositionOnMap + spawnable.PositionOffset;
                Quaternion spawnRotation = Quaternion.Euler(spawnable.Rotation);

                ItemUnit itemUnit = SafeSpawnItemUnit(spawnable.Prefab, spawnPosition, spawnRotation, parentTrans);

                if (itemUnit == null)
                {
                    Debug.LogError("[MapContentGenerator] Failed to spawn object.");
                    continue;
                }

                itemUnit.transform.localScale = spawnable.Scale;
                spawnable.ApplyPropertyOverrides(itemUnit);

#if UNITY_EDITOR
                if (task.SourceData != null)
                {
                    var linker = itemUnit.gameObject.GetComponent<ContentDataLinker>();
                    if (linker == null) linker = itemUnit.gameObject.AddComponent<ContentDataLinker>();
                    linker.Link(task.SourceData, task.SegmentIndex, task.ItemIndex, spawnable.PositionOnMap, spawnable.Scale);
                }
#endif

                if (initializeItems && Application.isPlaying)
                    itemUnit.Initialize();

                generatedObjects.Add(itemUnit);
                instanceToPrefabMap[itemUnit.gameObject] = spawnable.Prefab.gameObject;

                if (itemUnit.EntityType == EntityType.GateNewEra)
                    GateNewEraTrans = itemUnit.transform;

                spawnedThisBatch++;
                if (spawnedThisBatch >= safeBatchSize)
                {
                    spawnedThisBatch = 0;
                    yield return null;
                }
            }
        }

        private void ClearGeneratedContent(bool destroyImmediate)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying && destroyImmediate)
            {
                var toDelete = new List<GameObject>();
                if (mapGenerator != null)
                {
                    var segments = mapGenerator.GetActiveSegments();
                    if (segments != null)
                    {
                        foreach (var seg in segments)
                        {
                            if (seg == null) continue;
                            for (int i = 0; i < seg.Transform.childCount; i++)
                            {
                                var child = seg.Transform.GetChild(i);
                                if (child == null) continue;
                                if (IsRoadSegmentRoot(child)) continue;
                                if (child.GetComponent<ItemUnit>() != null)
                                    toDelete.Add(child.gameObject);
                            }
                        }
                    }
                }

                foreach (var obj in toDelete)
                {
                    if (obj == null) continue;
                    Undo.DestroyObjectImmediate(obj);
                }
            }
            else
#endif
            {
                foreach (var item in generatedObjects)
                {
                    if (item != null)
                        Destroy(item.gameObject);
                }
            }

            MilestonePoints.Clear();
            generatedObjects.Clear();
            instanceToPrefabMap.Clear();
            GateNewEraTrans = null;
        }

#if UNITY_EDITOR
        [ContextMenu("Save Changes To SO")]
        public void SaveChangesToSO()
        {
            var linkers = FindObjectsOfType<ContentDataLinker>();
            int updatedCount = 0;
            foreach (var linker in linkers)
            {
                if (linker == null || linker.SourceDataSO == null) continue;

                // Find the parent segment to calculate relative Z
                float relativeZ = 0f;
                var parentSegment = linker.transform.parent;
                if (parentSegment != null)
                {
                    relativeZ = linker.transform.position.z - parentSegment.position.z;
                }
                else
                {
                    relativeZ = linker.transform.position.z - Position.z;
                }

                Vector3 newScale = linker.transform.localScale;

                bool changed = false;
                if (linker.SegmentIndex >= 0)
                {
                    if (linker.SegmentIndex < linker.SourceDataSO.Segments.Count)
                    {
                        var seg = linker.SourceDataSO.Segments[linker.SegmentIndex];
                        if (seg.SpawnableObjects != null && linker.ItemIndex < seg.SpawnableObjects.Count)
                        {
                            var spawnable = seg.SpawnableObjects[linker.ItemIndex];
                            if (!Mathf.Approximately(spawnable.PositionOnMap, relativeZ) || spawnable.Scale != newScale)
                            {
                                spawnable.PositionOnMap = relativeZ;
                                spawnable.Scale = newScale;
                                changed = true;
                            }
                        }
                    }
                }
                else
                {
                    // Legacy Content
                    if (linker.SourceDataSO.SpawnableObjects != null && linker.ItemIndex < linker.SourceDataSO.SpawnableObjects.Count)
                    {
                        var spawnable = linker.SourceDataSO.SpawnableObjects[linker.ItemIndex];
                        if (!Mathf.Approximately(spawnable.PositionOnMap, relativeZ) || spawnable.Scale != newScale)
                        {
                            spawnable.PositionOnMap = relativeZ;
                            spawnable.Scale = newScale;
                            changed = true;
                        }
                    }
                }

                if (changed)
                {
                    UnityEditor.EditorUtility.SetDirty(linker.SourceDataSO);
                    linker.OriginalPositionOnMap = relativeZ;
                    linker.OriginalScale = newScale;
                    updatedCount++;
                }
            }

            if (updatedCount > 0)
            {
                UnityEditor.AssetDatabase.SaveAssets();
                Debug.Log($"[MapContentGenerator] Updated {updatedCount} objects to SO!");
            }
            else
            {
                Debug.Log("[MapContentGenerator] No changes detected.");
            }
        }
#endif

        #endregion

        #region Optional random generation

        [Header("Grid Spawn Settings (Optional)")]
        [SerializeField] private GameObject gridPrefab;
        [SerializeField] private float gridSpacingX = 2f;
        [SerializeField] private float gridSpacingY = 5f;
        [SerializeField] private int gridRows = 5;

        [ContextMenu("Generate Random Content")]
        private void GenerateRandomContent()
        {
            if (contentData == null)
            {
                Debug.LogWarning("[MapContentGenerator] ContentData is not set.");
                return;
            }

            if (spawnablePrefabs == null || spawnablePrefabs.Count == 0)
            {
                if (contentData.Segments != null)
                {
                    spawnablePrefabs = new List<GameObject>();
                    var dedupe = new HashSet<GameObject>();
                    foreach (var seg in contentData.Segments)
                    {
                        if (seg.SpawnableObjects == null) continue;
                        for (int i = 0; i < seg.SpawnableObjects.Count; i++)
                        {
                            var entry = seg.SpawnableObjects[i];
                            if (entry == null || entry.Prefab == null) continue;
                            GameObject prefabGo = entry.Prefab.gameObject;
                            if (prefabGo == null) continue;
                            if (dedupe.Add(prefabGo))
                                spawnablePrefabs.Add(prefabGo);
                        }
                    }
                }
            }

            if (spawnablePrefabs == null || spawnablePrefabs.Count == 0)
            {
                Debug.LogWarning("[MapContentGenerator] No spawnable prefabs available.");
                return;
            }

            if (mapGenerator == null)
            {
                Debug.LogWarning("[MapContentGenerator] MapGenerator not assigned.");
                return;
            }

            var activeSegments = mapGenerator.GetActiveSegments();
            if (activeSegments == null || activeSegments.Count == 0)
            {
                Debug.LogWarning("[MapContentGenerator] No active road segments. Generate map first.");
                return;
            }

            ClearGeneratedContent(destroyImmediate: true);

            int totalSegments = activeSegments.Count;

            for (int segmentIndex = 0; segmentIndex < totalSegments; segmentIndex++)
            {
                var segment = activeSegments[segmentIndex];
                if (segment == null) continue;

                if (segmentIndex < 1) continue;
                if (segmentIndex >= totalSegments - 1) continue;

                bool isSecondToLast = segmentIndex == totalSegments - 2;

                Vector3 roadDir = (segment.ExitPoint.position - segment.EntryPoint.position).normalized;
                if (roadDir == Vector3.zero) roadDir = Vector3.forward;

                Vector3 roadRight = Vector3.Cross(Vector3.up, roadDir).normalized;
                if (roadRight == Vector3.zero) roadRight = Vector3.right;

                if (isSecondToLast && gridPrefab != null)
                {
                    var lastSegment = activeSegments[totalSegments - 1];
                    Vector3 startPosition = lastSegment.ExitPoint.position;

                    var gridPrefabItemUnit = gridPrefab.GetComponent<ItemUnit>();
                    if (gridPrefabItemUnit == null)
                    {
                        Debug.LogWarning("[MapContentGenerator] Grid Prefab has no ItemUnit. Skipping grid spawn.");
                        continue;
                    }

                    for (int row = 0; row < gridRows; row++)
                    {
                        for (int col = 0; col < 3; col++)
                        {
                            Vector3 positionOnLine = startPosition - roadDir * (row * gridSpacingY);
                            float xOffset = (col - 1) * gridSpacingX;
                            Vector3 worldPos = positionOnLine + roadRight * xOffset;

                            var itemUnit = Instantiate(gridPrefabItemUnit, worldPos, Quaternion.LookRotation(roadDir), transform);
                            if (Application.isPlaying) itemUnit.Initialize();

                            generatedObjects.Add(itemUnit);
                            instanceToPrefabMap[itemUnit.gameObject] = gridPrefab;
                        }
                    }
                }
                else
                {
                    float segmentLength = segment.Length;
                    int steps = Mathf.FloorToInt(segmentLength / Mathf.Max(0.01f, minDistanceBetweenObjects));

                    for (int i = 0; i < steps; i++)
                    {
                        if (Random.value > spawnChance) continue;

                        float distanceInSegment = i * minDistanceBetweenObjects;
                        float t = segmentLength > 0 ? distanceInSegment / segmentLength : 0;

                        Vector3 positionOnLine = Vector3.Lerp(segment.EntryPoint.position, segment.ExitPoint.position, t);
                        float randomX = Random.Range(-laneWidth / 2f, laneWidth / 2f);
                        Vector3 worldPos = positionOnLine + roadRight * randomX;

                        GameObject prefab = spawnablePrefabs[Random.Range(0, spawnablePrefabs.Count)];
                        var prefabItemUnit = prefab != null ? prefab.GetComponent<ItemUnit>() : null;
                        if (prefabItemUnit == null) continue;

                        var itemUnit = Instantiate(prefabItemUnit, worldPos, Quaternion.LookRotation(roadDir), transform);
                        if (Application.isPlaying) itemUnit.Initialize();

                        generatedObjects.Add(itemUnit);
                        instanceToPrefabMap[itemUnit.gameObject] = prefab;
                    }
                }
            }
        }

        #endregion
    }
}
