using System.Collections.Generic;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace GamePlay.CollisionSystems
{
    public struct CollisionCandidate
    {
        public IHitable Target;
        public Vector3 Position;
        public ColliderData Collider;
    }

    /// <summary>
    /// Playable-safe CollisionSystem:
    /// - No Unity.Collections, no Jobs, no Mathematics.
    /// - Keeps the same public API surface used by other scripts.
    /// </summary>
    [DisallowMultipleComponent]
    public class CollisionSystem : MonoBehaviour
    {
        private const float SpatialCellSize = 8f;
        private const int CleanupTickInterval = 30;
        public static CollisionSystem Instance { get; private set; }

        // Managed data only
        private readonly List<IHitable> _targets = new List<IHitable>(1024);
        private readonly List<Transform> _transforms = new List<Transform>(1024);
        private readonly List<uint> _masks = new List<uint>(1024);
        private readonly List<ColliderData> _colliders = new List<ColliderData>(1024);
        private readonly List<Vector2Int> _spatialCells = new List<Vector2Int>(1024);
        private readonly List<int> _spatialBucketSlots = new List<int>(1024);
        private readonly List<Vector3> _framePositions = new List<Vector3>(1024);
        private readonly List<int> _positionReadFrames = new List<int>(1024);
        private readonly Dictionary<IHitable, int> _targetIndices = new Dictionary<IHitable, int>(1024);
        private readonly Dictionary<Transform, IHitable> _transformTargets = new Dictionary<Transform, IHitable>(1024);
        private readonly Dictionary<Vector2Int, List<int>> _spatialBuckets = new Dictionary<Vector2Int, List<int>>(64);
        private readonly Stack<List<int>> _spatialBucketPool = new Stack<List<int>>(64);
        private readonly Dictionary<uint, float> _maxExtentByMaskCache = new Dictionary<uint, float>(8);
        private readonly List<uint> _maskedExtentKeysBuffer = new List<uint>(8);

        private float _maxHorizontalColliderExtent;
        private int _nextCleanupFrame;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // ================= API PUBLIC =================

        public static void Register(IHitable target, Transform transform)
        {
            EnsureInstance();
            if (Instance == null)
            {
                Debug.LogError($"[CollisionSystem] Register FAILED: Instance is still NULL after EnsureInstance!");
                return;
            }
            Instance.AddTarget(target, transform);
        }

        private static void EnsureInstance()
        {
            if (Instance != null) return;

            // Create new GameObject with CollisionSystem
            var go = new GameObject("CollisionSystem (Auto-Created)");
            Instance = go.AddComponent<CollisionSystem>();
            DontDestroyOnLoad(go);
        }

        public static void Unregister(IHitable target)
        {
            if (Instance == null) return;
            Instance.RemoveTarget(target);
        }

        public static void NotifyMoved(IHitable target)
        {
            if (Instance == null || IsUnityNull(target)) return;
            if (Instance._targetIndices.TryGetValue(target, out int index))
            {
                Instance.UpdateSpatialCell(index);
            }
        }

        public static void NotifyMovedBatch<T>(IList<T> targets) where T : IHitable
        {
            if (Instance == null || targets == null) return;

            for (int i = 0; i < targets.Count; i++)
            {
                T target = targets[i];
                if (IsUnityNull(target)) continue;
                if (Instance._targetIndices.TryGetValue(target, out int index))
                {
                    Instance.UpdateSpatialCell(index);
                }
            }
        }

        public static void NotifyMoved(Transform transform)
        {
            if (Instance == null || transform == null) return;
            if (Instance._transformTargets.TryGetValue(transform, out var target))
            {
                NotifyMoved(target);
            }
        }

        public static void NotifyColliderChanged(IHitable target)
        {
            if (Instance == null || IsUnityNull(target)) return;
            if (Instance._targetIndices.TryGetValue(target, out int index))
            {
                Instance.RefreshTargetData(index);
            }
        }

        public static void RegisterBatch(IList<IHitable> targets, IList<Transform> transforms)
        {
            EnsureInstance();
            if (Instance == null) return;
            Instance.AddTargetsBatch(targets, transforms);
        }

        public static void UnregisterAll()
        {
            if (Instance == null) return;
            Instance.RemoveAllTargets();
        }

        /// <summary>
        /// Playable: "sorted index" is the same as insertion order index.
        /// </summary>
        public IHitable GetTargetBySortedIndex(int sortedIndex)
        {
            if (sortedIndex < 0 || sortedIndex >= _targets.Count) return null;
            return _targets[sortedIndex];
        }

        /// <summary>
        /// Optional accessors if you need them later.
        /// </summary>
        public int Count => _targets.Count;



        /// <summary>
        /// Fills a caller-owned buffer with registry indices near a swept XZ segment.
        /// Cell membership persists across frames and only changes when an entity crosses
        /// a cell boundary, avoiding a complete grid rebuild for every local query.
        /// </summary>
        public void QueryIndicesNearSegment(Vector3 from, Vector3 to, float padding, List<int> results, uint targetMask = 0xFFFFFFFF)
        {
            if (results == null) return;

            results.Clear();
            if (_targets.Count == 0) return;

            float minX = Mathf.Min(from.x, to.x) - Mathf.Max(0f, padding);
            float maxX = Mathf.Max(from.x, to.x) + Mathf.Max(0f, padding);
            float minZ = Mathf.Min(from.z, to.z) - Mathf.Max(0f, padding);
            float maxZ = Mathf.Max(from.z, to.z) + Mathf.Max(0f, padding);

            int minCellX = Mathf.FloorToInt(minX / SpatialCellSize);
            int maxCellX = Mathf.FloorToInt(maxX / SpatialCellSize);
            int minCellZ = Mathf.FloorToInt(minZ / SpatialCellSize);
            int maxCellZ = Mathf.FloorToInt(maxZ / SpatialCellSize);

            for (int cellX = minCellX; cellX <= maxCellX; cellX++)
            {
                for (int cellZ = minCellZ; cellZ <= maxCellZ; cellZ++)
                {
                    if (!_spatialBuckets.TryGetValue(new Vector2Int(cellX, cellZ), out var bucket)) continue;

                    for (int i = 0; i < bucket.Count; i++)
                    {
                        int index = bucket[i];
                        
                        // Mask check early out
                        if ((_masks[index] & targetMask) == 0) continue;
                        
                        var transform = GetTransform(index);
                        if (transform == null) continue;

                        Vector3 position = GetFramePosition(index);
                        if (position.x < minX || position.x > maxX ||
                            position.z < minZ || position.z > maxZ)
                        {
                            continue;
                        }

                        results.Add(index);
                    }
                }
            }
        }

        // ================= INTERNAL LOGIC =================

        private void AddTarget(IHitable target, Transform tr)
        {
            if (IsUnityNull(target))
            {
                Debug.LogWarning("[CollisionSystem] AddTarget failed: target is null");
                return;
            }
            if (tr == null || IsUnityNull(tr))
            {
                Debug.LogWarning("[CollisionSystem] AddTarget failed: transform is null");
                return;
            }

            // Invalid entries are already reclaimed by the scheduled cleanup pass.
            // Scanning the whole registry here made batched content/army registration
            // quadratic during boot and FireSoldier spawn bursts.
            if (Time.frameCount >= _nextCleanupFrame)
            {
                CompactInvalidEntries();
                _nextCleanupFrame = Time.frameCount + CleanupTickInterval;
            }

            // Prevent duplicate registration of the same IHitable (common in pooled re-init paths).
            if (_targetIndices.TryGetValue(target, out int existingIndex))
            {
                if (existingIndex >= 0 && existingIndex < _targets.Count &&
                    (ReferenceEquals(_targets[existingIndex], target) || Equals(_targets[existingIndex], target)))
                {
                    var previousTransform = _transforms[existingIndex];
                    if (previousTransform != null && previousTransform != tr &&
                        _transformTargets.TryGetValue(previousTransform, out var previousTarget) &&
                        ReferenceEquals(previousTarget, target))
                    {
                        _transformTargets.Remove(previousTransform);
                    }
                    _transforms[existingIndex] = tr;
                    _positionReadFrames[existingIndex] = -1;
                    _transformTargets[tr] = target;
                    uint previousCategoryMask = _masks[existingIndex];
                    float previousExtent = GetHorizontalColliderExtent(_colliders[existingIndex]);
                    uint existingCategoryMask = 1u << (int)target.EntityType;
                    _masks[existingIndex] = existingCategoryMask;
                    _colliders[existingIndex] = target.GetColliderData();
                    float existingExtent = GetHorizontalColliderExtent(_colliders[existingIndex]);
                    if (previousCategoryMask != existingCategoryMask || existingExtent < previousExtent)
                    {
                        InvalidateMaskedExtentCache(previousCategoryMask | existingCategoryMask);
                    }
                    if (existingExtent < previousExtent && previousExtent >= _maxHorizontalColliderExtent)
                    {
                        _needsExtentRecalculation = true;
                    }
                    UpdateMaxHorizontalColliderExtent(_colliders[existingIndex]);
                    ExpandMaskedExtentCache(existingCategoryMask, existingExtent);
                    UpdateSpatialCell(existingIndex);
                    return;
                }

                _targetIndices.Remove(target);
            }

            uint categoryMask = 1u << (int)target.EntityType;
            _targets.Add(target);
            _transforms.Add(tr);
            _masks.Add(categoryMask);

            var colData = target.GetColliderData();
            _colliders.Add(colData);
            Vector3 initialPosition = tr.position;
            _spatialCells.Add(GetSpatialCell(initialPosition));
            _spatialBucketSlots.Add(-1);
            _framePositions.Add(initialPosition);
            _positionReadFrames.Add(Time.frameCount);
            _targetIndices[target] = _targets.Count - 1;
            _transformTargets[tr] = target;
            int newIndex = _targets.Count - 1;
            _spatialBucketSlots[newIndex] = AddToSpatialBucket(_spatialCells[newIndex], newIndex);
            UpdateMaxHorizontalColliderExtent(colData);
            ExpandMaskedExtentCache(categoryMask, GetHorizontalColliderExtent(colData));
        }

        private void AddTargetsBatch(IList<IHitable> targets, IList<Transform> transforms)
        {
            if (targets == null || transforms == null || targets.Count != transforms.Count) return;

            for (int i = 0; i < targets.Count; i++)
            {
                AddTarget(targets[i], transforms[i]);
            }
        }

        private void RemoveTarget(IHitable target)
        {
            if (IsUnityNull(target)) return;

            if (_targetIndices.TryGetValue(target, out int index))
            {
                RemoveAtSwapBack(index);
                return;
            }

            // Fallback keeps compatibility with entries created before the index map existed.
            for (int i = _targets.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(_targets[i], target) && !Equals(_targets[i], target)) continue;
                RemoveAtSwapBack(i);
                return;
            }
        }

        private void RemoveAllTargets()
        {
            _targets.Clear();
            _transforms.Clear();
            _masks.Clear();
            _colliders.Clear();
            _spatialCells.Clear();
            _spatialBucketSlots.Clear();
            _framePositions.Clear();
            _positionReadFrames.Clear();
            _targetIndices.Clear();
            _transformTargets.Clear();
            ClearSpatialBuckets();
            _maxHorizontalColliderExtent = 0f;
            _needsExtentRecalculation = false;
            InvalidateMaskedExtentCache();
        }

        // ================= UPDATE LOGIC =================

        /// <summary>
        /// Kept for compatibility with the original Jobs-based API. Registry updates are
        /// incremental, so callers no longer trigger a full target scan every frame.
        /// </summary>
        public void EnsureDataIsReady()
        {
        }

        private void ClearSpatialBuckets()
        {
            if (_spatialBuckets.Count == 0) return;

            foreach (var bucket in _spatialBuckets.Values)
            {
                bucket.Clear();
                _spatialBucketPool.Push(bucket);
            }

            _spatialBuckets.Clear();
        }

        /// <summary>
        /// Explicit recovery API for exceptional global collider-data changes. Normal
        /// movement and lifecycle paths use NotifyMoved and NotifyColliderChanged.
        /// </summary>
        public void ManualUpdate()
        {
            if (Time.frameCount < _nextCleanupFrame)
            {
                return;
            }

            _nextCleanupFrame = Time.frameCount + CleanupTickInterval;
            for (int i = _targets.Count - 1; i >= 0; i--)
            {
                var t = _targets[i];
                var tr = _transforms[i];
                if (IsUnityNull(t) || tr == null || IsUnityNull(tr))
                {
                    RemoveAtSwapBack(i);
                }
            }
        }

        private bool CompactInvalidEntries()
        {
            bool removedAny = false;
            for (int i = _targets.Count - 1; i >= 0; i--)
            {
                var t = _targets[i];
                var tr = _transforms[i];
                if (!IsUnityNull(t) && tr != null && !IsUnityNull(tr)) continue;

                RemoveAtSwapBack(i);
                removedAny = true;
            }

            return removedAny;
        }

        private bool _needsExtentRecalculation;

        public float MaxHorizontalColliderExtent
        {
            get
            {
                if (_needsExtentRecalculation)
                {
                    RecalculateMaxHorizontalColliderExtent();
                    _needsExtentRecalculation = false;
                }
                return _maxHorizontalColliderExtent;
            }
        }

        /// <summary>
        /// Returns a frame-local target snapshot so callers cross the managed/native
        /// Transform seam once during broad phase instead of reading it again during
        /// every narrow-phase test. The buffer must not be retained across frames.
        /// </summary>
        public void QueryCandidatesNearSegment(
            Vector3 from,
            Vector3 to,
            float padding,
            List<CollisionCandidate> results,
            uint targetMask = 0xFFFFFFFF)
        {
            if (results == null) return;

            results.Clear();
            if (_targets.Count == 0) return;

            float safePadding = Mathf.Max(0f, padding);
            float minX = Mathf.Min(from.x, to.x) - safePadding;
            float maxX = Mathf.Max(from.x, to.x) + safePadding;
            float minZ = Mathf.Min(from.z, to.z) - safePadding;
            float maxZ = Mathf.Max(from.z, to.z) + safePadding;

            int minCellX = Mathf.FloorToInt(minX / SpatialCellSize);
            int maxCellX = Mathf.FloorToInt(maxX / SpatialCellSize);
            int minCellZ = Mathf.FloorToInt(minZ / SpatialCellSize);
            int maxCellZ = Mathf.FloorToInt(maxZ / SpatialCellSize);

            for (int cellX = minCellX; cellX <= maxCellX; cellX++)
            {
                for (int cellZ = minCellZ; cellZ <= maxCellZ; cellZ++)
                {
                    if (!_spatialBuckets.TryGetValue(new Vector2Int(cellX, cellZ), out var bucket)) continue;

                    for (int slot = 0; slot < bucket.Count; slot++)
                    {
                        int index = bucket[slot];
                        if ((_masks[index] & targetMask) == 0) continue;

                        Transform targetTransform = _transforms[index];
                        if (targetTransform == null) continue;

                        Vector3 position = GetFramePosition(index);
                        if (position.x < minX || position.x > maxX ||
                            position.z < minZ || position.z > maxZ)
                        {
                            continue;
                        }

                        IHitable target = _targets[index];
                        if (IsUnityNull(target)) continue;

                        results.Add(new CollisionCandidate
                        {
                            Target = target,
                            Position = position,
                            Collider = _colliders[index]
                        });
                    }
                }
            }
        }

        public float GetMaxHorizontalColliderExtent(uint targetMask)
        {
            if (targetMask == uint.MaxValue)
            {
                return MaxHorizontalColliderExtent;
            }

            if (_maxExtentByMaskCache.TryGetValue(targetMask, out float cachedExtent))
            {
                return cachedExtent;
            }

            float maxExtent = 0f;
            for (int i = 0; i < _colliders.Count; i++)
            {
                if ((_masks[i] & targetMask) == 0) continue;
                maxExtent = Mathf.Max(maxExtent, GetHorizontalColliderExtent(_colliders[i]));
            }

            _maxExtentByMaskCache[targetMask] = maxExtent;
            return maxExtent;
        }

        private void RemoveAtSwapBack(int index)
        {
            int last = _targets.Count - 1;
            if (index < 0 || index > last) return;

            var removedTarget = _targets[index];
            var removedTransform = _transforms[index];
            float removedExtent = GetHorizontalColliderExtent(_colliders[index]);
            uint removedMask = _masks[index];
            if (removedTarget != null)
            {
                _targetIndices.Remove(removedTarget);
            }
            if (removedTransform != null && _transformTargets.TryGetValue(removedTransform, out var mappedTarget) &&
                ReferenceEquals(mappedTarget, removedTarget))
            {
                _transformTargets.Remove(removedTransform);
            }
            RemoveFromSpatialBucket(_spatialCells[index], index, _spatialBucketSlots[index]);

            if (index != last)
            {
                _targets[index] = _targets[last];
                _transforms[index] = _transforms[last];
                _masks[index] = _masks[last];
                _colliders[index] = _colliders[last];
                _spatialCells[index] = _spatialCells[last];
                _spatialBucketSlots[index] = _spatialBucketSlots[last];
                _framePositions[index] = _framePositions[last];
                _positionReadFrames[index] = _positionReadFrames[last];

                var movedTarget = _targets[index];
                if (movedTarget != null)
                {
                    _targetIndices[movedTarget] = index;
                }
                var movedTransform = _transforms[index];
                if (movedTransform != null)
                {
                    _transformTargets[movedTransform] = movedTarget;
                }
                ReplaceSpatialBucketIndex(_spatialCells[index], _spatialBucketSlots[index], last, index);
            }

            _targets.RemoveAt(last);
            _transforms.RemoveAt(last);
            _masks.RemoveAt(last);
            _colliders.RemoveAt(last);
            _spatialCells.RemoveAt(last);
            _spatialBucketSlots.RemoveAt(last);
            _framePositions.RemoveAt(last);
            _positionReadFrames.RemoveAt(last);

            if (removedExtent >= _maxHorizontalColliderExtent)
            {
                _needsExtentRecalculation = true;
            }
            InvalidateMaskedExtentCache(removedMask);
        }

        public static Vector2Int GetSpatialCell(Vector3 position)
        {
            return new Vector2Int(
                Mathf.FloorToInt(position.x / SpatialCellSize),
                Mathf.FloorToInt(position.z / SpatialCellSize));
        }

        private void UpdateSpatialCell(int index)
        {
            Vector3 position = _transforms[index].position;
            _framePositions[index] = position;
            _positionReadFrames[index] = Time.frameCount;
            Vector2Int nextCell = GetSpatialCell(position);
            if (_spatialCells[index] == nextCell) return;

            RemoveFromSpatialBucket(_spatialCells[index], index, _spatialBucketSlots[index]);
            _spatialCells[index] = nextCell;
            _spatialBucketSlots[index] = AddToSpatialBucket(nextCell, index);
        }

        private void RefreshTargetData(int index)
        {
            if (index < 0 || index >= _targets.Count) return;

            var target = _targets[index];
            if (IsUnityNull(target)) return;

            uint previousMask = _masks[index];
            uint categoryMask = 1u << (int)target.EntityType;
            _masks[index] = categoryMask;
            float previousExtent = GetHorizontalColliderExtent(_colliders[index]);
            ColliderData collider = target.GetColliderData();
            _colliders[index] = collider;
            if (previousExtent >= _maxHorizontalColliderExtent && GetHorizontalColliderExtent(collider) < previousExtent)
            {
                _needsExtentRecalculation = true;
            }
            if (categoryMask != previousMask || GetHorizontalColliderExtent(collider) < previousExtent)
            {
                InvalidateMaskedExtentCache(previousMask | categoryMask);
            }
            UpdateMaxHorizontalColliderExtent(collider);
            ExpandMaskedExtentCache(categoryMask, GetHorizontalColliderExtent(collider));
            UpdateSpatialCell(index);
        }

        private int AddToSpatialBucket(Vector2Int cell, int index)
        {
            if (!_spatialBuckets.TryGetValue(cell, out var bucket))
            {
                bucket = _spatialBucketPool.Count > 0 ? _spatialBucketPool.Pop() : new List<int>(8);
                _spatialBuckets.Add(cell, bucket);
            }
            int slot = bucket.Count;
            bucket.Add(index);
            return slot;
        }

        private void RemoveFromSpatialBucket(Vector2Int cell, int index, int slot)
        {
            if (!_spatialBuckets.TryGetValue(cell, out var bucket)) return;
            if (slot < 0 || slot >= bucket.Count || bucket[slot] != index) return;

            int lastSlot = bucket.Count - 1;
            if (slot != lastSlot)
            {
                int movedRegistryIndex = bucket[lastSlot];
                bucket[slot] = movedRegistryIndex;
                _spatialBucketSlots[movedRegistryIndex] = slot;
            }
            bucket.RemoveAt(lastSlot);

            if (bucket.Count != 0) return;
            _spatialBuckets.Remove(cell);
            _spatialBucketPool.Push(bucket);
        }

        private void ReplaceSpatialBucketIndex(Vector2Int cell, int slot, int oldIndex, int newIndex)
        {
            if (!_spatialBuckets.TryGetValue(cell, out var bucket)) return;
            if (slot < 0 || slot >= bucket.Count || bucket[slot] != oldIndex) return;
            bucket[slot] = newIndex;
        }

        private void UpdateMaxHorizontalColliderExtent(ColliderData collider)
        {
            _maxHorizontalColliderExtent = Mathf.Max(_maxHorizontalColliderExtent, GetHorizontalColliderExtent(collider));
        }

        private void RecalculateMaxHorizontalColliderExtent()
        {
            _maxHorizontalColliderExtent = 0f;
            for (int i = 0; i < _colliders.Count; i++)
            {
                UpdateMaxHorizontalColliderExtent(_colliders[i]);
            }
        }

        private static float GetHorizontalColliderExtent(ColliderData collider)
        {
            return Mathf.Max(Mathf.Abs(collider.Size.x), Mathf.Abs(collider.Size.z));
        }

        private void InvalidateMaskedExtentCache()
        {
            _maxExtentByMaskCache.Clear();
        }

        private void InvalidateMaskedExtentCache(uint changedCategoryMask)
        {
            if (_maxExtentByMaskCache.Count == 0 || changedCategoryMask == 0u)
            {
                return;
            }

            _maskedExtentKeysBuffer.Clear();
            foreach (var entry in _maxExtentByMaskCache)
            {
                if ((entry.Key & changedCategoryMask) != 0u)
                {
                    _maskedExtentKeysBuffer.Add(entry.Key);
                }
            }

            for (int i = 0; i < _maskedExtentKeysBuffer.Count; i++)
            {
                _maxExtentByMaskCache.Remove(_maskedExtentKeysBuffer[i]);
            }
        }

        private void ExpandMaskedExtentCache(uint categoryMask, float extent)
        {
            _maskedExtentKeysBuffer.Clear();
            foreach (var entry in _maxExtentByMaskCache)
            {
                if ((entry.Key & categoryMask) != 0 && extent > entry.Value)
                {
                    _maskedExtentKeysBuffer.Add(entry.Key);
                }
            }

            for (int i = 0; i < _maskedExtentKeysBuffer.Count; i++)
            {
                _maxExtentByMaskCache[_maskedExtentKeysBuffer[i]] = extent;
            }
        }

        private Vector3 GetFramePosition(int index)
        {
            int frame = Time.frameCount;
            if (_positionReadFrames[index] != frame)
            {
                Transform targetTransform = _transforms[index];
                _framePositions[index] = targetTransform != null ? targetTransform.position : Vector3.zero;
                _positionReadFrames[index] = frame;
            }

            return _framePositions[index];
        }

        private static bool IsUnityNull(object obj)
        {
            if (obj == null) return true;
            if (obj is Object unityObject) return unityObject == null;
            return false;
        }

        // ================= Data query helpers (optional) =================

        public Transform GetTransform(int index)
        {
            if (index < 0 || index >= _transforms.Count) return null;
            return _transforms[index];
        }

        public uint GetMask(int index)
        {
            if (index < 0 || index >= _masks.Count) return 0;
            return _masks[index];
        }

        public ColliderData GetColliderData(int index)
        {
            if (index < 0 || index >= _colliders.Count) return default;
            return _colliders[index];
        }
    }
}
