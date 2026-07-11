using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WeaponCraft
{
    public sealed class WeaponCraftVisualSystem : MonoBehaviour
    {
        public event System.Action<WeaponItem> MergeVisualCompleted;

        private sealed class VisualEntry
        {
            public WeaponItem Item;
            public GameObject Instance;
            public Transform CachedTransform;
            public RectTransform CachedRectTransform;

            public Transform Transform => CachedTransform;
            public RectTransform RectTransform => CachedRectTransform;
            
            private static readonly Stack<VisualEntry> _pool = new Stack<VisualEntry>(64);
            
            public static VisualEntry Get()
            {
                return _pool.Count > 0 ? _pool.Pop() : new VisualEntry();
            }
            
            public void Release()
            {
                Item = null;
                Instance = null;
                CachedTransform = null;
                CachedRectTransform = null;
                _pool.Push(this);
            }
        }

        private sealed class PendingAddEntry
        {
            public VisualEntry Entry;
            public int TargetIndex;
            
            private static readonly Stack<PendingAddEntry> _pool = new Stack<PendingAddEntry>(32);
            
            public static PendingAddEntry Get()
            {
                return _pool.Count > 0 ? _pool.Pop() : new PendingAddEntry();
            }
            
            public void Release()
            {
                Entry = null;
                _pool.Push(this);
            }
        }

        [Header("Layout")]
        [SerializeField] private List<RectTransform> slots = new List<RectTransform>();
        [Header("Speed")]
        [SerializeField, Min(1f)] private float mergeSpeedMultiplier = 1.5f;

        private WeaponCraftConfigSO config;

        [SerializeField]
        private RectTransform itemRoot;
        private readonly List<VisualEntry> entries = new List<VisualEntry>();

        private readonly List<WeaponCraftOperation> _pendingAddsBuffer = new List<WeaponCraftOperation>();
        private readonly List<WeaponCraftOperation> _orderedOperationsBuffer = new List<WeaponCraftOperation>();
        private readonly List<PendingAddEntry> _pendingAddEntriesBuffer = new List<PendingAddEntry>();
        private readonly List<VisualEntry> _movingEntriesBuffer = new List<VisualEntry>();
        private readonly List<Vector3> _startPositionsBuffer = new List<Vector3>();
        private readonly List<Vector3> _targetPositionsBuffer = new List<Vector3>();
        private readonly List<PendingAddEntry> _orderedAddsBuffer = new List<PendingAddEntry>();
        private readonly List<VisualEntry> _existingEntriesBuffer = new List<VisualEntry>();
        private readonly List<VisualEntry> _foundEntriesBuffer = new List<VisualEntry>();
        private Camera _mainCamera;

        private struct OperationTargetIndexComparer : IComparer<WeaponCraftOperation>
        {
            public int Compare(WeaponCraftOperation x, WeaponCraftOperation y)
            {
                if (x == null) return 1;
                if (y == null) return -1;
                return x.TargetIndex.CompareTo(y.TargetIndex);
            }
        }

        private struct PendingAddTargetIndexComparer : IComparer<PendingAddEntry>
        {
            public int Compare(PendingAddEntry x, PendingAddEntry y)
            {
                if (x == null) return 1;
                if (y == null) return -1;
                return x.TargetIndex.CompareTo(y.TargetIndex);
            }
        }

        private readonly OperationTargetIndexComparer _operationComparer = new OperationTargetIndexComparer();
        private readonly PendingAddTargetIndexComparer _pendingAddComparer = new PendingAddTargetIndexComparer();

        public void Bind(WeaponCraftConfigSO config)
        {
            this.config = config;
            EnsureRoot();
        }

                public void AddInstant(WeaponItem item, int targetIndex)
        {
            if (item == null) return;
            EnsureRoot();
            
            Vector3 targetPos = GetSlotLocalPosition(targetIndex);
            var entry = CreateEntry(item, targetPos);
            
            // Insert at the correct visual index
            if (targetIndex >= 0 && targetIndex <= entries.Count)
            {
                entries.Insert(targetIndex, entry);
            }
            else
            {
                entries.Add(entry);
                targetIndex = entries.Count - 1;
            }
            
            _entryMap[item] = entry;
            AttachEntryToSlot(entry, targetIndex);
            
            // If the item has a visual instance, ensure it is active
            if (entry.Instance != null && !entry.Instance.activeSelf)
            {
                entry.Instance.SetActive(true);
            }
        }

        public IEnumerator CoPrewarmWeapons(int maxTierToPrewarm = -1)
        {
            if (config == null || config.TierVisuals == null || PoolManager.Instance == null) yield break;

            int maxTier = maxTierToPrewarm > 0 ? maxTierToPrewarm : config.MaxTier;
            int countToPrewarm = Mathf.Min(maxTier, config.TierVisuals.Count);

            int totalFrames = 60; // 2 seconds at 30 FPS
            int totalItemsToPrewarm = 0;
            
            for (int i = 0; i < countToPrewarm; i++)
            {
                totalItemsToPrewarm += i == 0 ? 128 : (i == 1 ? 64 : (i == 2 ? 32 : 16));
            }

            int itemsPerFrame = Mathf.Max(1, totalItemsToPrewarm / totalFrames);
            int currentFrameItems = 0;

            for (int i = 0; i < countToPrewarm; i++)
            {
                var prefab = ResolvePrefab(config.TierVisuals[i].Tier);
                if (prefab != null)
                {
                    int count = i == 0 ? 128 : (i == 1 ? 64 : (i == 2 ? 32 : 16));
                    for (int j = 0; j < count; j++)
                    {
                        PoolManager.Instance.Prewarm(prefab.gameObject, 1);
                        currentFrameItems++;

                        if (currentFrameItems >= itemsPerFrame)
                        {
                            currentFrameItems = 0;
                            yield return null;
                        }
                    }
                }
            }
        }

        private void Awake()
        {
            EnsureRoot();
        }

        private void OnDisable()
        {
            ClearEntries();
        }

        public IEnumerator PlayBatch(List<WeaponCraftOperation> operations)
        {
            if (operations == null || operations.Count == 0)
            {
                }

            EnsureRoot();

            _pendingAddsBuffer.Clear();
            for (int i = 0; i < operations.Count; i++)
            {
                var operation = operations[i];
                if (operation == null)
                {
                    continue;
                }

                if ((int)operation.Type == (int)WeaponCraftOperationType.AddItem)
                {
                    _pendingAddsBuffer.Add(operation);
                    continue;
                }

                if (_pendingAddsBuffer.Count > 0)
                {
                    yield return StartCoroutine(PlayAddGroup(_pendingAddsBuffer));
                    _pendingAddsBuffer.Clear();
                }

                if ((int)operation.Type == (int)WeaponCraftOperationType.Merge)
                {
                    yield return StartCoroutine(PlayMergeOperation(operation));
                }
            }

            if (_pendingAddsBuffer.Count > 0)
            {
                yield return StartCoroutine(PlayAddGroup(_pendingAddsBuffer));
                _pendingAddsBuffer.Clear();
            }
        }

        private IEnumerator PlayAddGroup(List<WeaponCraftOperation> operations)
        {
            if (operations == null || operations.Count == 0)
            {
                }

            _orderedOperationsBuffer.Clear();
            for (int i = 0; i < operations.Count; i++)
            {
                var operation = operations[i];
                if (operation == null || operation.Item == null)
                {
                    continue;
                }

                _orderedOperationsBuffer.Add(operation);
            }

            if (_orderedOperationsBuffer.Count == 0)
            {
                }

            _orderedOperationsBuffer.Sort(_operationComparer);

            _pendingAddEntriesBuffer.Clear();
            _movingEntriesBuffer.Clear();
            _startPositionsBuffer.Clear();
            _targetPositionsBuffer.Clear();

            for (int i = 0; i < _orderedOperationsBuffer.Count; i++)
            {
                var operation = _orderedOperationsBuffer[i];
                var targetIndex = Mathf.Max(0, operation.TargetIndex);
                var startLocalPosition = ConvertWorldToRootLocalPosition(operation.FlyFromPosition);
                var entry = CreateEntry(operation.Item, startLocalPosition);
                var slot = GetSlotTransform(targetIndex);

                if (slot != null)
                {
                    SetEntryParent(entry, slot);
                    SetEntryPosition(entry, startLocalPosition);
                }

                _movingEntriesBuffer.Add(entry);
                var pendingEntry = PendingAddEntry.Get();
                pendingEntry.Entry = entry;
                pendingEntry.TargetIndex = targetIndex;
                _pendingAddEntriesBuffer.Add(pendingEntry);
                _startPositionsBuffer.Add(slot != null ? GetEntryPosition(entry) : startLocalPosition);
                _targetPositionsBuffer.Add(Vector3.zero);
            }

            yield return StartCoroutine(AnimateEntries(_movingEntriesBuffer, _startPositionsBuffer, _targetPositionsBuffer, GetAddDuration()));

            CommitAddEntries(_pendingAddEntriesBuffer);
            yield return StartCoroutine(ReflowAllEntries(GetReflowDuration()));
        }

        private void CommitAddEntries(List<PendingAddEntry> pendingAdds)
        {
            if (pendingAdds == null || pendingAdds.Count == 0)
            {
                return;
            }

            _orderedAddsBuffer.Clear();
            for (int i = 0; i < pendingAdds.Count; i++)
            {
                var pendingAdd = pendingAdds[i];
                if (pendingAdd == null || pendingAdd.Entry == null)
                {
                    continue;
                }

                _orderedAddsBuffer.Add(pendingAdd);
            }

            if (_orderedAddsBuffer.Count == 0)
            {
                return;
            }

            _orderedAddsBuffer.Sort(_pendingAddComparer);

            _existingEntriesBuffer.Clear();
            _existingEntriesBuffer.AddRange(entries);
            entries.Clear();

            int existingIndex = 0;
            int addIndex = 0;
            int totalCount = _existingEntriesBuffer.Count + _orderedAddsBuffer.Count;

            for (int position = 0; position < totalCount; position++)
            {
                if (addIndex < _orderedAddsBuffer.Count && _orderedAddsBuffer[addIndex].TargetIndex == position)
                {
                    while (addIndex < _orderedAddsBuffer.Count && _orderedAddsBuffer[addIndex].TargetIndex == position)
                    {
                        entries.Add(_orderedAddsBuffer[addIndex].Entry);
                        addIndex++;
                    }

                    continue;
                }

                if (existingIndex < _existingEntriesBuffer.Count)
                {
                    entries.Add(_existingEntriesBuffer[existingIndex]);
                    existingIndex++;
                }
            }

            while (addIndex < _orderedAddsBuffer.Count)
            {
                entries.Add(_orderedAddsBuffer[addIndex].Entry);
                addIndex++;
            }

            while (existingIndex < _existingEntriesBuffer.Count)
            {
                entries.Add(_existingEntriesBuffer[existingIndex]);
                existingIndex++;
            }
            
            // Rebuild map and release pending entries
            _entryMap.Clear();
            for (int i = 0; i < entries.Count; i++)
            {
                _entryMap[entries[i].Item] = entries[i];
            }
            for (int i = 0; i < pendingAdds.Count; i++)
            {
                pendingAdds[i].Release();
            }
        }


        private IEnumerator PlayMergeOperation(WeaponCraftOperation operation)
        {
            if (operation.Item == null)
            {
                }

            var sourceEntries = FindEntries(operation.SourceItems);
            if (sourceEntries.Count == 0)
            {
                }

            int resultIndex = Mathf.Clamp(operation.TargetIndex, 0, Mathf.Max(0, entries.Count - sourceEntries.Count));
            Vector3 targetPosition = GetSlotLocalPosition(resultIndex);
            for (int i = 0; i < sourceEntries.Count; i++)
            {
                PrepareEntryForMove(sourceEntries[i]);
            }

            yield return StartCoroutine(AnimateEntries(sourceEntries, targetPosition, GetMergeMoveDuration()));

            float delay = GetMergeSpawnDelay();
            if (delay > 0f)
            {
                float elapsed = 0f;
                while (elapsed < delay)
                {
                    elapsed += Time.deltaTime;
                    yield return null;
                }
            }

            for (int i = 0; i < sourceEntries.Count; i++)
            {
                RemoveEntry(sourceEntries[i]);
            }

            var resultEntry = CreateEntry(operation.Item, targetPosition);
            entries.Insert(resultIndex, resultEntry);
            _entryMap[resultEntry.Item] = resultEntry;
            AttachEntryToSlot(resultEntry, resultIndex);
            MergeVisualCompleted?.Invoke(operation.Item);

            yield return StartCoroutine(ReflowAllEntries(GetReflowDuration()));
        }

        private VisualEntry CreateEntry(WeaponItem item, Vector3 startPosition)
        {
            EnsureRoot();
            var prefab = ResolvePrefab(item.Tier);
            GameObject instance;
            if (prefab != null)
            {
                instance = PoolManager.Instance.Get(prefab.gameObject);
                instance.transform.SetParent(itemRoot, false);
            }
            else
            {
                instance = CreateFallbackInstance(item.Tier);
            }
            instance.name = $"WeaponItem_T{item.Tier}";

            if (instance.TryGetComponent(out RectTransform rect))
            {
                rect.SetParent(itemRoot, false);
                rect.anchoredPosition3D = startPosition;
                rect.localScale = Vector3.one;
            }
            else
            {
                instance.transform.SetParent(itemRoot, false);
                instance.transform.localPosition = startPosition;
                instance.transform.localScale = Vector3.one;
            }

            var entry = VisualEntry.Get();
            entry.Item = item;
            entry.Instance = instance;
            entry.CachedTransform = instance.transform;
            entry.CachedRectTransform = instance.transform as RectTransform;
            return entry;
        }

        private GameObject CreateFallbackInstance(int tier)
        {
            var fallback = new GameObject($"WeaponItemFallback_T{tier}", typeof(RectTransform));
            fallback.transform.SetParent(itemRoot, false);
            return fallback;
        }

        private IEnumerator ReflowAllEntries(float duration)
        {
            if (entries == null || entries.Count == 0)
            {
                }

            _startPositionsBuffer.Clear();
            _targetPositionsBuffer.Clear();
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] == null)
                {
                    continue;
                }
                PrepareEntryForMove(entries[i]);
                _startPositionsBuffer.Add(GetEntryPosition(entries[i]));
                _targetPositionsBuffer.Add(GetSlotLocalPosition(i));
            }

            yield return StartCoroutine(AnimateEntries(entries, _startPositionsBuffer, _targetPositionsBuffer, duration));

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] == null)
                {
                    continue;
                }
                AttachEntryToSlot(entries[i], i);
            }
        }

        private IEnumerator AnimateEntries(List<VisualEntry> movingEntries, Vector3 targetPosition, float duration)
        {
            _startPositionsBuffer.Clear();
            _targetPositionsBuffer.Clear();
            for (int i = 0; i < movingEntries.Count; i++)
            {
                _startPositionsBuffer.Add(GetEntryPosition(movingEntries[i]));
                _targetPositionsBuffer.Add(targetPosition);
            }

            yield return AnimateEntries(movingEntries, _startPositionsBuffer, _targetPositionsBuffer, duration);
        }

        private IEnumerator AnimateEntries(List<VisualEntry> movingEntries, List<Vector3> startPositions, List<Vector3> targetPositions, float duration)
        {
            if (movingEntries == null || movingEntries.Count == 0)
            {
                }

            int safeCount = Mathf.Min(movingEntries.Count, Mathf.Min(startPositions.Count, targetPositions.Count));
            duration = Mathf.Max(0.0001f, duration);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                for (int i = 0; i < safeCount; i++)
                {
                    SetEntryPosition(movingEntries[i], Vector3.Lerp(startPositions[i], targetPositions[i], t));
                }

                yield return null;
            }

            for (int i = 0; i < safeCount; i++)
            {
                SetEntryPosition(movingEntries[i], targetPositions[i]);
            }
        }

        private readonly Dictionary<WeaponItem, VisualEntry> _entryMap = new Dictionary<WeaponItem, VisualEntry>();

        private List<VisualEntry> FindEntries(List<WeaponItem> sourceItems)
        {
            _foundEntriesBuffer.Clear();
            if (sourceItems == null || sourceItems.Count == 0)
            {
                return _foundEntriesBuffer;
            }

            for (int i = 0; i < sourceItems.Count; i++)
            {
                var sourceItem = sourceItems[i];
                if (sourceItem == null)
                {
                    continue;
                }

                if (_entryMap.TryGetValue(sourceItem, out var entry))
                {
                    _foundEntriesBuffer.Add(entry);
                }
            }

            return _foundEntriesBuffer;
        }

        private void RemoveEntry(VisualEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            entries.Remove(entry);
            _entryMap.Remove(entry.Item);
            
            if (entry.Instance != null)
            {
                if (entry.Instance.GetComponent<ReturnToMyPool>() != null)
                {
                    entry.Instance.SetActive(false);
                }
                else
                {
                    Destroy(entry.Instance);
                }
            }
        }


        private Vector3 GetSlotLocalPosition(int index)
        {
            var slot = GetSlotTransform(index);
            if (slot == null || itemRoot == null)
            {
                return Vector3.zero;
            }

            return itemRoot.InverseTransformPoint(slot.position);
        }

        private Vector3 ConvertWorldToRootLocalPosition(Vector3 worldPosition)
        {
            if (itemRoot == null)
            {
                return worldPosition;
            }

            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }
            Camera sourceCamera = _mainCamera;

            Canvas canvas = itemRoot.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                Vector3 screenPoint = sourceCamera.WorldToScreenPoint(worldPosition);
                Camera eventCamera = null;
                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                {
                    eventCamera = canvas.worldCamera != null ? canvas.worldCamera : sourceCamera;
                }

                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(itemRoot, screenPoint, eventCamera, out Vector2 localPoint))
                {
                    return new Vector3(localPoint.x, localPoint.y, 0f);
                }
            }

            return itemRoot.InverseTransformPoint(worldPosition);
        }

        private RectTransform GetSlotTransform(int index)
        {
            if (slots == null || slots.Count == 0)
            {
                return null;
            }

            int clampedIndex = Mathf.Clamp(index, 0, slots.Count - 1);
            return slots[clampedIndex];
        }

        private void PrepareEntryForMove(VisualEntry entry)
        {
            if (entry == null) return;
            if (entry.RectTransform != null)
            {
                entry.RectTransform.SetParent(itemRoot, true);
                return;
            }
            if (entry.Transform != null)
            {
                entry.Transform.SetParent(itemRoot, true);
            }
        }

        private void AttachEntryToSlot(VisualEntry entry, int slotIndex)
        {
            if (entry == null) return;
            
            var slot = GetSlotTransform(slotIndex);
            if (slot == null) return;

            var rect = entry.RectTransform;
            if (rect != null)
            {
                rect.SetParent(slot, false);
                rect.localPosition = Vector3.zero;
                rect.localRotation = Quaternion.identity;
                rect.localScale = Vector3.one;
                return;
            }
            if (entry.Transform != null)
            {
                entry.Transform.SetParent(slot, false);
                entry.Transform.localPosition = Vector3.zero;
                entry.Transform.localRotation = Quaternion.identity;
                entry.Transform.localScale = Vector3.one;
            }
        }

        private void SetEntryParent(VisualEntry entry, Transform parent)
        {
            if (entry == null || parent == null)
            {
                return;
            }

            if (entry.RectTransform != null)
            {
                entry.RectTransform.SetParent(parent, false);
                return;
            }

            if (entry.Transform != null)
            {
                entry.Transform.SetParent(parent, false);
            }
        }

        private Vector3 GetSlotLocalStartPosition(Transform slot, Vector3 worldPosition)
        {
            if (slot == null)
            {
                return Vector3.zero;
            }

            return slot.InverseTransformPoint(worldPosition);
        }

        private Vector3 GetEntryPosition(VisualEntry entry)
        {
            if (entry == null)
            {
                return Vector3.zero;
            }

            var rect = entry.RectTransform;
            if (rect != null)
            {
                return rect.anchoredPosition3D;
            }

            return entry.Transform != null ? entry.Transform.localPosition : Vector3.zero;
        }

        private void SetEntryPosition(VisualEntry entry, Vector3 position)
        {
            if (entry == null)
            {
                return;
            }

            var rect = entry.RectTransform;
            if (rect != null)
            {
                rect.anchoredPosition3D = position;
                return;
            }

            if (entry.Transform != null)
            {
                entry.Transform.localPosition = position;
            }
        }

        private GameObject ResolvePrefab(int tier)
        {
            if (config == null)
            {
                return null;
            }

            return config.GetPrefabForTier(tier);
        }

        private float GetAddDuration()
        {
            return config != null ? config.AddMoveDuration : 0.25f;
        }

        private float GetMergeMoveDuration()
        {
            float baseDuration = config != null ? config.MergeMoveDuration : 0.2f;
            return Mathf.Max(0.01f, baseDuration / Mathf.Max(1f, mergeSpeedMultiplier));
        }

        private float GetReflowDuration()
        {
            float baseDuration = config != null ? config.LayoutReflowDuration : 0.15f;
            return Mathf.Max(0.01f, baseDuration / Mathf.Max(1f, mergeSpeedMultiplier));
        }

        private float GetMergeSpawnDelay()
        {
            float baseDelay = config != null ? config.MergeSpawnDelay : 0.05f;
            return Mathf.Max(0f, baseDelay / Mathf.Max(1f, mergeSpeedMultiplier));
        }

        private void EnsureRoot()
        {
            if (itemRoot != null)
            {
                return;
            }

            var existing = transform.Find("WeaponCraftItems") as RectTransform;
            if (existing != null)
            {
                itemRoot = existing;
                return;
            }

            var root = new GameObject("WeaponCraftItems", typeof(RectTransform));
            root.transform.SetParent(transform, false);
            itemRoot = root.GetComponent<RectTransform>();
        }

        private void ClearEntries()
        {
            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry.Instance != null)
                {
                    if (entry.Instance.GetComponent<ReturnToMyPool>() != null)
                    {
                        entry.Instance.SetActive(false);
                    }
                    else
                    {
                        Destroy(entry.Instance);
                    }
                }
                entry.Release();
            }

            entries.Clear();
            _entryMap.Clear();
        }
    }
}



