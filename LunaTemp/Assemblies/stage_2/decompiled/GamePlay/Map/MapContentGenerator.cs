using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GamePlay.Entities;
using GamePlay.Items;
using GamePlay.Roads;
using Pools;
using UnityEngine;

namespace GamePlay.Map
{
	public class MapContentGenerator : MonoBehaviour
	{
		[Header("Data")]
		[SerializeField]
		private ContentDataSO contentData;

		[SerializeField]
		private MapGenerator mapGenerator;

		[Header("Startup Performance")]
		[SerializeField]
		[Min(1f)]
		private int spawnItemsPerFrame = 20;

		public readonly List<ItemUnit> generatedObjects = new List<ItemUnit>();

		public readonly HashSet<float> MilestonePoints = new HashSet<float>();

		[Header("Random Content Generation (Optional)")]
		[SerializeField]
		private List<GameObject> spawnablePrefabs;

		[SerializeField]
		private float laneWidth = 4f;

		[SerializeField]
		private float spawnChance = 0.3f;

		[SerializeField]
		private float minDistanceBetweenObjects = 5f;

		private readonly Dictionary<GameObject, GameObject> instanceToPrefabMap = new Dictionary<GameObject, GameObject>();

		[Header("Grid Spawn Settings (Optional)")]
		[SerializeField]
		private GameObject gridPrefab;

		[SerializeField]
		private float gridSpacingX = 2f;

		[SerializeField]
		private float gridSpacingY = 5f;

		[SerializeField]
		private int gridRows = 5;

		public Vector3 Position => base.transform.position;

		public Transform GateNewEraTrans { get; private set; }

		public void GenerateContentData(ContentDataSO contentDataSo, bool initializeItems = true)
		{
			contentData = contentDataSo;
			SpawnObjectsFromContent(true, initializeItems);
		}

		public IEnumerator GenerateContentDataAsync(ContentDataSO contentDataSo, bool initializeItems = true, int customBatchSize = -1)
		{
			contentData = contentDataSo;
			int batchSize = ((customBatchSize > 0) ? customBatchSize : spawnItemsPerFrame);
			yield return CoSpawnObjectsFromContentBatched(true, initializeItems, batchSize);
		}

		public void ClearContent()
		{
			ClearGeneratedContent(true);
		}

		public bool HasPrebakedContent()
		{
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Transform child = base.transform.GetChild(i);
				if (!(child == null) && !(child.GetComponent<RoadSegment>() != null) && child.GetComponent<ItemUnit>() != null)
				{
					return true;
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
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Transform child = base.transform.GetChild(i);
				if (child == null || child.GetComponent<RoadSegment>() != null)
				{
					continue;
				}
				ItemUnit item = child.GetComponent<ItemUnit>();
				if (!(item == null))
				{
					if (initializeItems && Application.isPlaying)
					{
						item.Initialize();
					}
					generatedObjects.Add(item);
					if (item.EntityType == EntityType.GateNewEra)
					{
						GateNewEraTrans = item.transform;
					}
					if (item.EntityType == EntityType.FinishTower)
					{
						float positionOnMap = item.transform.position.z - Position.z;
						MilestonePoints.Add(positionOnMap);
					}
				}
			}
		}

		public void SetPositionOnMap(Transform trans, float positionOnMap)
		{
			if (!(trans == null))
			{
				Vector3 spawnPosition = (trans.position = Position + Vector3.forward * positionOnMap);
				trans.rotation = Quaternion.identity;
			}
		}

		public MilestoneOnMap SpawnMilestoneItem(MilestoneOnMap milestonePrefab)
		{
			if (milestonePrefab == null)
			{
				return null;
			}
			float positionOnMap = ((MilestonePoints.Count > 0) ? MilestonePoints.Min() : 0f);
			MilestoneOnMap result = null;
			try
			{
				result = milestonePrefab.Spawn();
			}
			catch
			{
				result = Object.Instantiate(milestonePrefab);
			}
			result.transform.SetParent(base.transform);
			SetPositionOnMap(result.transform, positionOnMap);
			return result;
		}

		[ContextMenu("Spawn Objects From Content Data")]
		private void SpawnObjectsFromContentData()
		{
			SpawnObjectsFromContent(true, true);
		}

		private void SpawnObjectsFromContent(bool destroyImmediate, bool initializeItems)
		{
			if (contentData == null)
			{
				Debug.LogWarning("[MapContentGenerator] ContentData is not set.");
				return;
			}
			ClearGeneratedContent(destroyImmediate);
			if (contentData.SpawnableObjects == null || contentData.SpawnableObjects.Count == 0)
			{
				return;
			}
			for (int i = 0; i < contentData.SpawnableObjects.Count; i++)
			{
				SpawnableObject spawnable = contentData.SpawnableObjects[i];
				if (spawnable == null || spawnable.Prefab == null)
				{
					continue;
				}
				if (spawnable.Prefab.EntityType == EntityType.FinishTower)
				{
					MilestonePoints.Add(spawnable.PositionOnMap);
				}
				Vector3 spawnPosition = Position + Vector3.forward * spawnable.PositionOnMap + spawnable.PositionOffset;
				Quaternion spawnRotation = Quaternion.Euler(spawnable.Rotation);
				ItemUnit itemUnit = null;
				try
				{
					itemUnit = spawnable.Prefab.Spawn(spawnPosition, spawnRotation, base.transform);
				}
				catch
				{
					itemUnit = Object.Instantiate(spawnable.Prefab, spawnPosition, spawnRotation, base.transform);
				}
				if (itemUnit == null)
				{
					Debug.LogError($"[MapContentGenerator] Failed to spawn object at index {i}.");
					continue;
				}
				itemUnit.transform.localScale = spawnable.Scale;
				spawnable.ApplyPropertyOverrides(itemUnit);
				if (initializeItems && Application.isPlaying)
				{
					itemUnit.Initialize();
				}
				generatedObjects.Add(itemUnit);
				instanceToPrefabMap[itemUnit.gameObject] = spawnable.Prefab.gameObject;
				if (itemUnit.EntityType == EntityType.GateNewEra)
				{
					GateNewEraTrans = itemUnit.transform;
				}
			}
		}

		private IEnumerator CoSpawnObjectsFromContentBatched(bool destroyImmediate, bool initializeItems, int batchSize)
		{
			if (contentData == null)
			{
				Debug.LogWarning("[MapContentGenerator] ContentData is not set.");
				yield break;
			}
			ClearGeneratedContent(destroyImmediate);
			if (contentData.SpawnableObjects == null || contentData.SpawnableObjects.Count == 0)
			{
				yield break;
			}
			int safeBatchSize = Mathf.Max(1, batchSize);
			int spawnedThisBatch = 0;
			int totalSpawnables = contentData.SpawnableObjects.Count;
			if (generatedObjects.Capacity < totalSpawnables)
			{
				generatedObjects.Capacity = totalSpawnables;
			}
			for (int i = 0; i < totalSpawnables; i++)
			{
				SpawnableObject spawnable = contentData.SpawnableObjects[i];
				if (spawnable == null || spawnable.Prefab == null)
				{
					continue;
				}
				if (spawnable.Prefab.EntityType == EntityType.FinishTower)
				{
					MilestonePoints.Add(spawnable.PositionOnMap);
				}
				Vector3 spawnPosition = Position + Vector3.forward * spawnable.PositionOnMap + spawnable.PositionOffset;
				Quaternion spawnRotation = Quaternion.Euler(spawnable.Rotation);
				ItemUnit itemUnit;
				try
				{
					itemUnit = spawnable.Prefab.Spawn(spawnPosition, spawnRotation, base.transform);
				}
				catch
				{
					itemUnit = Object.Instantiate(spawnable.Prefab, spawnPosition, spawnRotation, base.transform);
				}
				if (itemUnit == null)
				{
					Debug.LogError($"[MapContentGenerator] Failed to spawn object at index {i}.");
					continue;
				}
				itemUnit.transform.localScale = spawnable.Scale;
				spawnable.ApplyPropertyOverrides(itemUnit);
				if (initializeItems && Application.isPlaying)
				{
					itemUnit.Initialize();
				}
				generatedObjects.Add(itemUnit);
				instanceToPrefabMap[itemUnit.gameObject] = spawnable.Prefab.gameObject;
				if (itemUnit.EntityType == EntityType.GateNewEra)
				{
					GateNewEraTrans = itemUnit.transform;
				}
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
			PoolSystem.ClearAllPools();
			foreach (ItemUnit item in generatedObjects)
			{
				if (item != null)
				{
					Object.Destroy(item.gameObject);
				}
			}
			MilestonePoints.Clear();
			generatedObjects.Clear();
			instanceToPrefabMap.Clear();
			GateNewEraTrans = null;
		}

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
				spawnablePrefabs = (from x in contentData.SpawnableObjects?.Where((SpawnableObject x) => x != null && x.Prefab != null)
					select x.Prefab.gameObject).Distinct().ToList();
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
			List<RoadSegment> activeSegments = mapGenerator.GetActiveSegments();
			if (activeSegments == null || activeSegments.Count == 0)
			{
				Debug.LogWarning("[MapContentGenerator] No active road segments. Generate map first.");
				return;
			}
			ClearGeneratedContent(true);
			int totalSegments = activeSegments.Count;
			for (int segmentIndex = 0; segmentIndex < totalSegments; segmentIndex++)
			{
				RoadSegment segment = activeSegments[segmentIndex];
				if (segment == null || segmentIndex < 1 || segmentIndex >= totalSegments - 1)
				{
					continue;
				}
				bool isSecondToLast = segmentIndex == totalSegments - 2;
				Vector3 roadDir = (segment.ExitPoint.position - segment.EntryPoint.position).normalized;
				if (roadDir == Vector3.zero)
				{
					roadDir = Vector3.forward;
				}
				Vector3 roadRight = Vector3.Cross(Vector3.up, roadDir).normalized;
				if (roadRight == Vector3.zero)
				{
					roadRight = Vector3.right;
				}
				if (isSecondToLast && gridPrefab != null)
				{
					RoadSegment lastSegment = activeSegments[totalSegments - 1];
					Vector3 startPosition = lastSegment.ExitPoint.position;
					ItemUnit gridPrefabItemUnit = gridPrefab.GetComponent<ItemUnit>();
					if (gridPrefabItemUnit == null)
					{
						Debug.LogWarning("[MapContentGenerator] Grid Prefab has no ItemUnit. Skipping grid spawn.");
						continue;
					}
					for (int row = 0; row < gridRows; row++)
					{
						for (int col = 0; col < 3; col++)
						{
							Vector3 positionOnLine2 = startPosition - roadDir * ((float)row * gridSpacingY);
							float xOffset = (float)(col - 1) * gridSpacingX;
							Vector3 worldPos2 = positionOnLine2 + roadRight * xOffset;
							ItemUnit itemUnit2 = Object.Instantiate(gridPrefabItemUnit, worldPos2, Quaternion.LookRotation(roadDir), base.transform);
							if (Application.isPlaying)
							{
								itemUnit2.Initialize();
							}
							generatedObjects.Add(itemUnit2);
							instanceToPrefabMap[itemUnit2.gameObject] = gridPrefab;
						}
					}
					continue;
				}
				float segmentLength = segment.Length;
				int steps = Mathf.FloorToInt(segmentLength / Mathf.Max(0.01f, minDistanceBetweenObjects));
				for (int i = 0; i < steps; i++)
				{
					if (Random.value > spawnChance)
					{
						continue;
					}
					float distanceInSegment = (float)i * minDistanceBetweenObjects;
					float t = ((segmentLength > 0f) ? (distanceInSegment / segmentLength) : 0f);
					Vector3 positionOnLine = Vector3.Lerp(segment.EntryPoint.position, segment.ExitPoint.position, t);
					float randomX = Random.Range((0f - laneWidth) / 2f, laneWidth / 2f);
					Vector3 worldPos = positionOnLine + roadRight * randomX;
					GameObject prefab = spawnablePrefabs[Random.Range(0, spawnablePrefabs.Count)];
					ItemUnit prefabItemUnit = ((prefab != null) ? prefab.GetComponent<ItemUnit>() : null);
					if (!(prefabItemUnit == null))
					{
						ItemUnit itemUnit = Object.Instantiate(prefabItemUnit, worldPos, Quaternion.LookRotation(roadDir), base.transform);
						if (Application.isPlaying)
						{
							itemUnit.Initialize();
						}
						generatedObjects.Add(itemUnit);
						instanceToPrefabMap[itemUnit.gameObject] = prefab;
					}
				}
			}
		}
	}
}
