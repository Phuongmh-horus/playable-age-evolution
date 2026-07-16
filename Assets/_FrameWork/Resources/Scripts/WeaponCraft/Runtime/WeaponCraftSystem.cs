using System;
using System.Collections;
using System.Collections.Generic;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace WeaponCraft
{
    public sealed class WeaponCraftSystem : MonoSingleton<WeaponCraftSystem>
    {
        private struct IncomingItem
        {
            public readonly WeaponItem Item;
            public readonly Vector3 FlyFromPosition;

            public IncomingItem(WeaponItem item, Vector3 flyFromPosition)
            {
                Item = item;
                FlyFromPosition = flyFromPosition;
            }
        }

        [Header("Craft Settings")]
        [SerializeField] private WeaponCraftConfigSO config;
        [SerializeField] private WeaponCraftVisualSystem visualSystem;
        [SerializeField] private EffectComponent upgradeEffectComponent;
        [SerializeField] private AudioClipName fallbackMergeSfx = AudioClipName.SFX_Merge_Weapon;

        private readonly List<WeaponItem> items = new List<WeaponItem>();
        private readonly Queue<IncomingItem> incomingItems = new Queue<IncomingItem>();
        private readonly Dictionary<WeaponItem, int> sequenceByItem = new Dictionary<WeaponItem, int>();
        private int nextSequence = 1;
        private Coroutine processRoutine;
        private int _equippedTopTier = -1;

        // --- GC Optimization Buffers ---
        private readonly List<WeaponCraftOperation> _operationsBuffer = new List<WeaponCraftOperation>(16);
        private readonly HashSet<WeaponItem> _incomingLookupBuffer = new HashSet<WeaponItem>();
        private readonly List<IncomingItem> _incomingItemsBuffer = new List<IncomingItem>(16);
        private readonly Dictionary<int, int> _countsBuffer = new Dictionary<int, int>();
        private readonly List<WeaponItem> _sourcesBuffer = new List<WeaponItem>(8);
        private readonly ItemComparer _itemComparer = new ItemComparer();

        public event Action<WeaponItem> ItemAdded;

        public List<WeaponItem> Items => items;
        public bool HasItems => items.Count > 0;
        public bool IsProcessing => processRoutine != null;
        public WeaponCraftConfigSO Config => config;
        public WeaponCraftVisualSystem VisualSystem => visualSystem;

        protected override void Awake()
        {
            base.Awake();
            EnsureVisualSystem();
        }

        private void OnEnable()
        {
            EnsureVisualSystem();
            if (visualSystem != null)
            {
                visualSystem.SyncVisuals(items);
            }
            TryStartProcessing();
        }

        private void OnDisable()
        {
            if (processRoutine != null)
            {
                StopCoroutine(processRoutine);
                processRoutine = null;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (visualSystem == null)
            {
                visualSystem = GetComponentInChildren<WeaponCraftVisualSystem>(true);
            }
        }
#endif

        public WeaponItem ReceiveItem(WeaponItem item, Vector3 flyFromPosition)
        {
            if (item == null)
            {
                return null;
            }

            var runtimeItem = item.Clone();
            EnsureSequence(runtimeItem);
            incomingItems.Enqueue(new IncomingItem(runtimeItem, flyFromPosition));
            TryStartProcessing();
            ItemAdded?.Invoke(runtimeItem);
            return runtimeItem;
        }

        public WeaponItem ReceiveItem(WeaponItem item)
        {
            return ReceiveItem(item, transform.position);
        }

        public WeaponItem ReceiveItem(int tier, Vector3 flyFromPosition)
        {
            int safeTier = Mathf.Clamp(tier, 1, GetMaxTier());
            var runtimeItem = new WeaponItem(safeTier);
            EnsureSequence(runtimeItem);
            incomingItems.Enqueue(new IncomingItem(runtimeItem, flyFromPosition));
            TryStartProcessing();
            ItemAdded?.Invoke(runtimeItem);
            return runtimeItem;
        }

        public void Prewarm()
        {
            if (visualSystem != null)
            {
                visualSystem.PrewarmWeapons();
            }
        }

        public void ReceiveItem(int tier, Vector3 flyFromPosition, int count)
        {
            count = Mathf.Max(1, count);
            int safeTier = Mathf.Clamp(tier, 1, GetMaxTier());

            for (int i = 0; i < count; i++)
            {
                var runtimeItem = new WeaponItem(safeTier);
                EnsureSequence(runtimeItem);
                incomingItems.Enqueue(new IncomingItem(runtimeItem, flyFromPosition));
                ItemAdded?.Invoke(runtimeItem);
            }

            TryStartProcessing();
        }

        public WeaponItem GetFirstItemOrDefault()
        {
            return items.Count > 0 ? items[0] : null;
        }

        public WeaponItem EnsureStarterItem()
        {
            var firstItem = GetFirstItemOrDefault();
            if (firstItem != null)
            {
                return firstItem;
            }

            var runtimeItem = new WeaponItem(1);
            EnsureSequence(runtimeItem);
            items.Add(runtimeItem);
            SortItems();

            if (visualSystem != null)
            {
                visualSystem.AddInstant(runtimeItem, items.IndexOf(runtimeItem));
            }

            ItemAdded?.Invoke(runtimeItem);
            NotifyMainWeaponChanged();
            return runtimeItem;
        }

#if UNITY_EDITOR
        [ContextMenu("Test Receive 1 Item From Screen Center")]
        private void TestReceiveOneItemFromScreenCenter()
        {
            ReceiveItem(1, GetScreenCenterWorldPosition());
        }

        [ContextMenu("Test Receive 3 Items From Screen Center")]
        private void TestReceiveThreeItemsFromScreenCenter()
        {
            ReceiveItem(1, GetScreenCenterWorldPosition(), 3);
        }
#endif

        private Camera _mainCamera;

        private Vector3 GetScreenCenterWorldPosition()
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }
            var cam = _mainCamera;
            if (cam == null)
            {
                return transform.position;
            }

            float depth = Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward);
            if (depth <= cam.nearClipPlane)
            {
                depth = Mathf.Max(1f, cam.nearClipPlane + 1f);
            }

            return cam.ScreenToWorldPoint(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, depth));
        }

        private void EnsureVisualSystem()
        {
            ResolveUpgradeEffectComponent();

            if (visualSystem == null)
            {
                visualSystem = GetComponentInChildren<WeaponCraftVisualSystem>(true);
            }

            if (visualSystem == null)
            {
                var visualRoot = new GameObject("WeaponCraftVisual");
                visualRoot.transform.SetParent(transform, false);
                visualSystem = visualRoot.AddComponent<WeaponCraftVisualSystem>();
            }

            visualSystem.MergeVisualCompleted -= HandleMergeVisualCompleted;
            visualSystem.MergeVisualCompleted += HandleMergeVisualCompleted;
            visualSystem.Bind(config);
        }

        private void TryStartProcessing()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            if (processRoutine != null || incomingItems.Count == 0)
            {
                return;
            }

            processRoutine = StartCoroutine(ProcessQueue());
        }

        private IEnumerator ProcessQueue()
        {
            while (incomingItems.Count > 0)
            {
                var batch = BuildBatch();

                EnsureVisualSystem();
                if (visualSystem != null && batch.Count > 0)
                {
                    yield return visualSystem.PlayBatch(batch);
                    visualSystem.EnsureSyncedWith(items);
                }

                // Return operations to pool
                for (int i = 0; i < batch.Count; i++)
                {
                    batch[i].Release();
                }

                NotifyMainWeaponChanged();
            }
            processRoutine = null;
        }

        /// <summary>
        /// Called after each craft batch completes. If the top-tier weapon has changed,
        /// notifies GameplayManager to update its main weapon state.
        /// </summary>
        private void NotifyMainWeaponChanged()
        {
            if (items.Count == 0)
            {
                return;
            }

            var topItem = items[0];
            TryEquipIfHigher(topItem);
        }

        private void HandleMergeVisualCompleted(WeaponItem mergedItem)
        {
            bool isNewTopTier = false;
            if (mergedItem != null)
            {
                int candidateTier = Mathf.Max(1, mergedItem.Tier);
                if (candidateTier > _equippedTopTier)
                {
                    isNewTopTier = true;
                }
            }

            if (isNewTopTier)
            {
                if (!PlayLocalUpgradeEffect())
                {
                    if (fallbackMergeSfx != AudioClipName.None &&
                        SoundManager.Instance != null &&
                        SoundManager.Instance.TryPlayOneShot(fallbackMergeSfx))
                    {
                        // Audio fallback is enough when the craft prefab has no local effect component.
                    }

                    if (GameplayManager.Instance != null)
                    {
                        GameplayManager.Instance.RunUpgradeEffectAt(transform.position, transform);
                    }
                }
            }

            TryEquipIfHigher(mergedItem);
        }

        private bool PlayLocalUpgradeEffect()
        {
            var effectComponent = ResolveUpgradeEffectComponent();
            if (effectComponent == null)
            {
                return false;
            }

            effectComponent.PlayEffect(EffectType.Upgrade, transform.position, transform.rotation, transform, 0f);
            return true;
        }

        private EffectComponent ResolveUpgradeEffectComponent()
        {
            if (upgradeEffectComponent != null)
            {
                return upgradeEffectComponent;
            }

            upgradeEffectComponent = GetComponentInChildren<EffectComponent>(true);
            return upgradeEffectComponent;
        }

        private void TryEquipIfHigher(WeaponItem candidate)
        {
            if (candidate == null)
            {
                return;
            }

            int candidateTier = Mathf.Max(1, candidate.Tier);
            if (candidateTier <= _equippedTopTier)
            {
                return;
            }

            _equippedTopTier = candidateTier;

            var manager = GameplayManager.Instance;
            if (manager != null)
            {
                manager.SetMainWeapon(candidate);
            }
        }

        private List<WeaponCraftOperation> BuildBatch()
        {
            _operationsBuffer.Clear();
            _incomingLookupBuffer.Clear();

            int count = incomingItems.Count;
            if (count == 0) return _operationsBuffer;

            // Extract all currently queued items
            _incomingItemsBuffer.Clear();
            while (incomingItems.Count > 0)
            {
                _incomingItemsBuffer.Add(incomingItems.Dequeue());
            }

            for (int i = 0; i < _incomingItemsBuffer.Count; i++)
            {
                var incoming = _incomingItemsBuffer[i];
                var runtimeItem = incoming.Item;
                _incomingLookupBuffer.Add(runtimeItem);
                items.Add(runtimeItem);
                EnsureSequence(runtimeItem);
            }

            SortItems();

            for (int i = 0; i < items.Count; i++)
            {
                var runtimeItem = items[i];
                if (!_incomingLookupBuffer.Contains(runtimeItem))
                {
                    continue;
                }

                // Find which IncomingItem it corresponds to, to get FlyFromPosition
                Vector3 flyPos = Vector3.zero;
                for (int j = 0; j < _incomingItemsBuffer.Count; j++)
                {
                    if (_incomingItemsBuffer[j].Item == runtimeItem)
                    {
                        flyPos = _incomingItemsBuffer[j].FlyFromPosition;
                        break;
                    }
                }

                _operationsBuffer.Add(WeaponCraftOperation.CreateAdd(runtimeItem, flyPos, i));
            }

            while (true)
            {
                int craftTier = FindLowestCraftableTier();
                if (craftTier < 0)
                {
                    break;
                }

                var mergeCount = GetMergeCount();
                var sources = CollectSources(craftTier, mergeCount);
                if (sources.Count < mergeCount)
                {
                    break;
                }

                var resultTier = craftTier + 1;
                if (resultTier > GetMaxTier())
                {
                    Debug.Log($"[WeaponCraftSystem] Reached max tier {GetMaxTier()}, breaking merge loop.");
                    break;
                }

                Debug.Log($"[WeaponCraftSystem] Merging {sources.Count} items to Tier {resultTier}");

                for (int i = 0; i < sources.Count; i++)
                {
                    var source = sources[i];
                    items.Remove(source);
                    sequenceByItem.Remove(source);
                }

                var resultItem = new WeaponItem(resultTier);
                EnsureSequence(resultItem);
                items.Add(resultItem);
                SortItems();
                _operationsBuffer.Add(WeaponCraftOperation.CreateMerge(resultItem, sources, items.IndexOf(resultItem)));
            }

            // Return a copy because the visual system coroutine processes it over multiple frames
            return new List<WeaponCraftOperation>(_operationsBuffer);
        }

        private int FindLowestCraftableTier()
        {
            if (items.Count < GetMergeCount())
            {
                return -1;
            }

            _countsBuffer.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                var currentTier = items[i].Tier;
                if (_countsBuffer.TryGetValue(currentTier, out int count))
                {
                    _countsBuffer[currentTier] = count + 1;
                }
                else
                {
                    _countsBuffer[currentTier] = 1;
                }
            }

            int lowestTier = int.MaxValue;
            foreach (var pair in _countsBuffer)
            {
                if (pair.Key >= GetMaxTier())
                {
                    continue;
                }

                if (pair.Value >= GetMergeCount() && pair.Key < lowestTier)
                {
                    lowestTier = pair.Key;
                }
            }

            if (lowestTier == int.MaxValue)
            {
                return -1;
            }

            return lowestTier;
        }

        private bool TryFindLowestCraftableTier(out int tier)
        {
            tier = -1;
            if (items.Count < GetMergeCount())
            {
                return false;
            }

            var counts = new Dictionary<int, int>();
            for (int i = 0; i < items.Count; i++)
            {
                var currentTier = items[i].Tier;
                if (counts.TryGetValue(currentTier, out int count))
                {
                    counts[currentTier] = count + 1;
                }
                else
                {
                    counts[currentTier] = 1;
                }
            }

            int lowestTier = int.MaxValue;
            foreach (var pair in counts)
            {
                if (pair.Key >= GetMaxTier())
                {
                    continue;
                }

                if (pair.Value >= GetMergeCount() && pair.Key < lowestTier)
                {
                    lowestTier = pair.Key;
                }
            }

            if (lowestTier == int.MaxValue)
            {
                return false;
            }

            tier = lowestTier;
            return true;
        }

        private List<WeaponItem> CollectSources(int tier, int count)
        {
            _sourcesBuffer.Clear();
            for (int i = items.Count - 1; i >= 0 && _sourcesBuffer.Count < count; i--)
            {
                if (items[i].Tier == tier)
                {
                    _sourcesBuffer.Add(items[i]);
                }
            }

            _sourcesBuffer.Reverse();
            return new List<WeaponItem>(_sourcesBuffer);
        }

        private void SortItems()
        {
            items.Sort(_itemComparer);
        }

        private int CompareItems(WeaponItem left, WeaponItem right)
        {
            if (ReferenceEquals(left, right))
            {
                return 0;
            }

            int tierCompare = right.Tier.CompareTo(left.Tier);
            if (tierCompare != 0)
            {
                return tierCompare;
            }

            return GetSequence(left).CompareTo(GetSequence(right));
        }

        private struct ItemComparer : IComparer<WeaponItem>
        {
            public int Compare(WeaponItem x, WeaponItem y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (x == null) return 1;
                if (y == null) return -1;

                int tierCompare = y.Tier.CompareTo(x.Tier);
                if (tierCompare != 0) return tierCompare;

                var system = Instance;
                if (system != null)
                {
                    return system.GetSequence(x).CompareTo(system.GetSequence(y));
                }
                return 0;
            }
        }

        private int GetSequence(WeaponItem item)
        {
            if (item == null)
            {
                return int.MaxValue;
            }

            return sequenceByItem.TryGetValue(item, out int sequence) ? sequence : int.MaxValue;
        }

        private void EnsureSequence(WeaponItem item)
        {
            if (item == null || sequenceByItem.ContainsKey(item))
            {
                return;
            }

            sequenceByItem[item] = nextSequence++;
        }

        private int GetMergeCount()
        {
            return config != null ? config.MergeCount : 3;
        }

        private int GetMaxTier()
        {
            int maxTier = config != null ? config.MaxTier : 1;

            if (config != null && config.TierVisuals != null)
            {
                for (int i = 0; i < config.TierVisuals.Count; i++)
                {
                    var entry = config.TierVisuals[i];
                    if (entry == null) continue;
                    if (entry.Tier > maxTier)
                    {
                        maxTier = entry.Tier;
                    }
                }
            }

            var manager = GameplayManager.Instance;
            var characterList = manager != null && manager.PlayableEra != null ? manager.PlayableEra.CharacterList : null;
            var lookup = characterList != null ? characterList.GetCharacterLookup() : null;
            if (lookup != null)
            {
                foreach (var level in lookup.Keys)
                {
                    if (level > maxTier)
                    {
                        maxTier = level;
                    }
                }
            }

            return Mathf.Max(1, maxTier);
        }
    }
}
