using GamePlay.CollisionSystems;
using UnityEngine;
using GamePlay.ComponentSystems;
using Pools;
using System.Collections;
using System.Collections.Generic;

namespace GamePlay.Effects
{
    public class DropCurrencyEffect : MonoBehaviour, IComponent
    {
        [Header("References")]
        [SerializeField] private Transform currencyDropItemPrefab;

        [Header("Spawn Settings")]
        [SerializeField] private int currencyItems = 1;

        public Vector2 CurrencyValue;

        [Tooltip("Nếu true: mỗi drop item sẽ giữ nguyên Amount đã config trên prefab CurrencyDropItem thay vì lấy CurrencyValue của effect chia đều cho số lượng item.")]
        [SerializeField] private bool usePrefabAmount = true;

        [Header("Physics Settings")]
        [SerializeField] private float explosionForce = 5f;
        [SerializeField] private float upwardForce = 3f;

        [Header("Spawn Area Settings")]
        [SerializeField] private float spawnRadius = 1f;

        [SerializeField] private bool flyUp = true;
        [SerializeField] private int sharedPrewarmCount = 20;

        private struct SharedPoolEntry
        {
            public string Key;
            public CurrencyDropItem Prefab;
            public int Count;
        }

        private static readonly Dictionary<string, SharedPoolEntry> s_sharedPools = new Dictionary<string, SharedPoolEntry>(8);
        private static readonly HashSet<string> s_prewarmedPoolKeys = new HashSet<string>();

        private void Awake()
        {
            RegisterSharedPool();
        }

        public void PrewarmSharedPool(int count = 20)
        {
            RegisterSharedPool(count);
        }

        public void RegisterSharedPool(int count = -1)
        {
            RegisterSharedPool(GetCurrencyDropItemPrefab(), count > 0 ? count : sharedPrewarmCount);
        }

        public static void RegisterSharedPool(CurrencyDropItem prefab, int count = 20)
        {
            if (prefab == null)
            {
                return;
            }

            string key = BuildSharedPoolKey(prefab);
            int desiredCount = Mathf.Max(1, count);

            if (s_sharedPools.TryGetValue(key, out var entry))
            {
                if (desiredCount > entry.Count)
                {
                    entry.Count = desiredCount;
                    s_sharedPools[key] = entry;
                }
                return;
            }

            s_sharedPools[key] = new SharedPoolEntry
            {
                Key = key,
                Prefab = prefab,
                Count = desiredCount
            };
        }

        public static IEnumerator PrewarmRegisteredPoolsAsync(int maxPerFrame)
        {
            if (!Application.isPlaying || s_sharedPools.Count == 0)
            {
                yield break;
            }

            int batchSize = Mathf.Max(1, maxPerFrame);
            foreach (var pair in s_sharedPools)
            {
                string key = pair.Key;
                if (s_prewarmedPoolKeys.Contains(key))
                {
                    continue;
                }

                var entry = pair.Value;
                if (entry.Prefab == null)
                {
                    continue;
                }

                yield return PoolSystem.PrewarmAsync(entry.Prefab, entry.Count, batchSize);
                s_prewarmedPoolKeys.Add(key);
            }
        }

        public static CurrencyDropItem ResolveSharedPoolPrefab(CurrencyDropItem prefab)
        {
            if (prefab == null)
            {
                return null;
            }

            string key = BuildSharedPoolKey(prefab);
            if (s_sharedPools.TryGetValue(key, out var entry) && entry.Prefab != null)
            {
                return entry.Prefab;
            }

            RegisterSharedPool(prefab);
            if (s_sharedPools.TryGetValue(key, out entry) && entry.Prefab != null)
            {
                return entry.Prefab;
            }

            return prefab;
        }

        /// <summary>
        /// Spawn currency items với số lượng xác định tại vị trí center
        /// </summary>
        /// <param name="center">Vị trí spawn</param>
        /// <param name="count">Số lượng currency items cần spawn</param>
        public void SpawnCurrency(Vector3 center, int count)
        {
            var spawnPrefab = ResolveSharedPoolPrefab(GetCurrencyDropItemPrefab());
            if (spawnPrefab == null)
            {
                Debug.LogWarning("DropCurrencyEffect: currencyDropItemPrefab is null!");
                return;
            }

            // Reference flow: pick total value once, split across items unless usePrefabAmount is true
            float valuePerItem = -1f;
            if (!usePrefabAmount)
            {
                float totalValue = Random.Range(CurrencyValue.x, CurrencyValue.y);
                valuePerItem = count > 0 ? totalValue / count : 0f;
            }

            for (int i = 0; i < count; i++)
            {
                SpawnCurrencyItem(spawnPrefab, center, valuePerItem);
            }
        }

        public void SpawnCurrencyFromPositions(IList<Vector3> positions, float totalValue = -1f)
        {
            if (positions == null || positions.Count == 0)
            {
                return;
            }

            var spawnPrefab = ResolveSharedPoolPrefab(GetCurrencyDropItemPrefab());
            if (spawnPrefab == null)
            {
                Debug.LogWarning("DropCurrencyEffect: currencyDropItemPrefab is null!");
                return;
            }

            float valuePerItem = -1f;
            if (!usePrefabAmount)
            {
                float resolvedTotalValue = totalValue >= 0f ? totalValue : Random.Range(CurrencyValue.x, CurrencyValue.y);
                valuePerItem = resolvedTotalValue / positions.Count;
            }

            Vector3 burstCenter = GetAveragePosition(positions);

            for (int i = 0; i < positions.Count; i++)
            {
                Vector3 spawnPosition = positions[i];
                Vector3 launchDirection = (spawnPosition - burstCenter).normalized;
                SpawnCurrencyItem(spawnPrefab, spawnPosition, valuePerItem, launchDirection);
            }
        }

        /// <summary>
        /// Spawn a single currency item at an exact position.
        /// </summary>
        public void SpawnCurrencyAt(Vector3 position, float value)
        {
            var spawnPrefab = ResolveSharedPoolPrefab(GetCurrencyDropItemPrefab());
            if (spawnPrefab == null)
            {
                Debug.LogWarning("DropCurrencyEffect: currencyDropItemPrefab is null!");
                return;
            }

            float resolvedValue = usePrefabAmount ? -1f : value;
            SpawnCurrencyItem(spawnPrefab, position, resolvedValue, useRandomPosition: false);
        }

        public void SpawnCurrencyAt(Vector3 position, float value, Vector3 launchDirection)
        {
            var spawnPrefab = ResolveSharedPoolPrefab(GetCurrencyDropItemPrefab());
            if (spawnPrefab == null)
            {
                Debug.LogWarning("DropCurrencyEffect: currencyDropItemPrefab is null!");
                return;
            }

            float resolvedValue = usePrefabAmount ? -1f : value;
            SpawnCurrencyItem(spawnPrefab, position, resolvedValue, launchDirection);
        }

        /// <summary>
        /// Spawn currency items với số lượng ngẫu nhiên tại vị trí center
        /// </summary>
        /// <param name="center">Vị trí spawn</param>
        public void SpawnCurrency(Vector3 center)
        {

            SpawnCurrency(center, currencyItems);
        }

        private void SpawnCurrencyItem(CurrencyDropItem spawnPrefab, Vector3 center, float value, bool useRandomPosition = true)
        {
            // Get random position inside spawn radius
            Vector3 randomPos = useRandomPosition ? GetRandomPositionInRadius(center) : center;

            // Calculate explosion direction (from center outward)
            Vector3 direction = (randomPos - center).normalized;
            SpawnCurrencyItem(spawnPrefab, randomPos, value, direction);
        }

        private void SpawnCurrencyItem(CurrencyDropItem spawnPrefab, Vector3 spawnPosition, float value, Vector3 launchDirection)
        {
            Vector3 direction = launchDirection;
            if (direction.sqrMagnitude <= Mathf.Epsilon)
            {
                direction = Random.onUnitSphere;
            }

            direction.Normalize();

            var itemObj = spawnPrefab.Spawn();

            itemObj.Initialize();
            CollisionSystem.Register(itemObj.Pack.Hitable, itemObj.transform);

            itemObj.transform.SetPositionAndRotation(spawnPosition, Random.rotation);
            itemObj.gameObject.SetActive(true);

            Vector3 velocity = direction * explosionForce;
            velocity.y += upwardForce;

            itemObj.Initialize(velocity, value, flyUp);
        }

        private Vector3 GetRandomPositionInRadius(Vector3 center)
        {
            // Random point inside a sphere with spawnRadius
            Vector3 randomPoint = Random.insideUnitSphere * spawnRadius;
            var result = center + randomPoint;
            result.y = Mathf.Max(result.y, 2f);
            return result;
        }

        public void SpawnItem()
        {
            SpawnCurrency(transform.position);
        }

#if UNITY_EDITOR
        [ContextMenu("Test Spawn Currency (Random Count)")]
        private void TestSpawnCurrencyRandom()
        {
            SpawnCurrency(transform.position);
        }

        [ContextMenu("Test Spawn Currency (10 items)")]
        private void TestSpawnCurrency10()
        {
            SpawnCurrency(transform.position, 10);
        }
#endif
        public void Initialize()
        {

        }

        public Transform Transform => transform;

        public void Dispose()
        {

        }

        private CurrencyDropItem GetCurrencyDropItemPrefab()
        {
            if (currencyDropItemPrefab == null)
            {
                return null;
            }

            return currencyDropItemPrefab.GetComponent<CurrencyDropItem>();
        }

        private static string BuildSharedPoolKey(CurrencyDropItem prefab)
        {
            if (prefab == null)
            {
                return string.Empty;
            }

            return string.Concat(prefab.GetType().FullName, "::", prefab.gameObject.name);
        }

        private static Vector3 GetAveragePosition(IList<Vector3> positions)
        {
            Vector3 sum = Vector3.zero;
            for (int i = 0; i < positions.Count; i++)
            {
                sum += positions[i];
            }

            return sum / positions.Count;
        }
    }
}
