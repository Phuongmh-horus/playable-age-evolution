using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WeaponCraft
{
	public sealed class WeaponCraftVisualSystem : MonoBehaviour
	{
		private sealed class VisualEntry
		{
			public WeaponItem Item;

			public GameObject Instance;

			public Transform Transform => (Instance != null) ? Instance.transform : null;

			public RectTransform RectTransform => (Instance != null) ? Instance.GetComponent<RectTransform>() : null;
		}

		private sealed class PendingAddEntry
		{
			public VisualEntry Entry;

			public int TargetIndex;
		}

		[Header("Layout")]
		[SerializeField]
		private List<RectTransform> slots = new List<RectTransform>();

		private WeaponCraftConfigSO config;

		[SerializeField]
		private RectTransform itemRoot;

		private readonly List<VisualEntry> entries = new List<VisualEntry>();

		public void Bind(WeaponCraftConfigSO config)
		{
			this.config = config;
			EnsureRoot();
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
				yield break;
			}
			EnsureRoot();
			List<WeaponCraftOperation> pendingAdds = new List<WeaponCraftOperation>();
			for (int i = 0; i < operations.Count; i++)
			{
				WeaponCraftOperation operation = operations[i];
				if (operation == null)
				{
					continue;
				}
				if (operation.Type == WeaponCraftOperationType.AddItem)
				{
					pendingAdds.Add(operation);
					continue;
				}
				if (pendingAdds.Count > 0)
				{
					yield return StartCoroutine(PlayAddGroup(pendingAdds));
					pendingAdds.Clear();
				}
				if (operation.Type == WeaponCraftOperationType.Merge)
				{
					yield return StartCoroutine(PlayMergeOperation(operation));
				}
			}
			if (pendingAdds.Count > 0)
			{
				yield return StartCoroutine(PlayAddGroup(pendingAdds));
			}
		}

		private IEnumerator PlayAddGroup(List<WeaponCraftOperation> operations)
		{
			if (operations == null || operations.Count == 0)
			{
				yield break;
			}
			List<WeaponCraftOperation> orderedOperations = new List<WeaponCraftOperation>(operations.Count);
			for (int i = 0; i < operations.Count; i++)
			{
				WeaponCraftOperation operation = operations[i];
				if (operation != null && operation.Item != null)
				{
					orderedOperations.Add(operation);
				}
			}
			if (orderedOperations.Count != 0)
			{
				orderedOperations.Sort((WeaponCraftOperation left, WeaponCraftOperation right) => left.TargetIndex.CompareTo(right.TargetIndex));
				List<PendingAddEntry> pendingAdds = new List<PendingAddEntry>(orderedOperations.Count);
				List<VisualEntry> movingEntries = new List<VisualEntry>(orderedOperations.Count);
				Vector3[] startPositions = new Vector3[orderedOperations.Count];
				Vector3[] targetPositions = new Vector3[orderedOperations.Count];
				for (int j = 0; j < orderedOperations.Count; j++)
				{
					WeaponCraftOperation operation2 = orderedOperations[j];
					VisualEntry entry = CreateEntry(operation2.Item, operation2.FlyFromPosition);
					int targetIndex = Mathf.Max(0, operation2.TargetIndex);
					movingEntries.Add(entry);
					pendingAdds.Add(new PendingAddEntry
					{
						Entry = entry,
						TargetIndex = targetIndex
					});
					startPositions[j] = operation2.FlyFromPosition;
					targetPositions[j] = GetSlotLocalPosition(targetIndex);
				}
				yield return StartCoroutine(AnimateEntries(movingEntries, startPositions, targetPositions, GetAddDuration()));
				CommitAddEntries(pendingAdds);
				yield return StartCoroutine(ReflowAllEntries(GetReflowDuration()));
			}
		}

		private void CommitAddEntries(List<PendingAddEntry> pendingAdds)
		{
			if (pendingAdds == null || pendingAdds.Count == 0)
			{
				return;
			}
			List<PendingAddEntry> orderedAdds = new List<PendingAddEntry>(pendingAdds.Count);
			for (int i = 0; i < pendingAdds.Count; i++)
			{
				PendingAddEntry pendingAdd = pendingAdds[i];
				if (pendingAdd != null && pendingAdd.Entry != null)
				{
					orderedAdds.Add(pendingAdd);
				}
			}
			if (orderedAdds.Count == 0)
			{
				return;
			}
			orderedAdds.Sort((PendingAddEntry left, PendingAddEntry right) => left.TargetIndex.CompareTo(right.TargetIndex));
			List<VisualEntry> existingEntries = new List<VisualEntry>(entries);
			entries.Clear();
			int existingIndex = 0;
			int addIndex = 0;
			int totalCount = existingEntries.Count + orderedAdds.Count;
			for (int position = 0; position < totalCount; position++)
			{
				if (addIndex < orderedAdds.Count && orderedAdds[addIndex].TargetIndex == position)
				{
					for (; addIndex < orderedAdds.Count && orderedAdds[addIndex].TargetIndex == position; addIndex++)
					{
						entries.Add(orderedAdds[addIndex].Entry);
					}
				}
				else if (existingIndex < existingEntries.Count)
				{
					entries.Add(existingEntries[existingIndex]);
					existingIndex++;
				}
			}
			for (; addIndex < orderedAdds.Count; addIndex++)
			{
				entries.Add(orderedAdds[addIndex].Entry);
			}
			for (; existingIndex < existingEntries.Count; existingIndex++)
			{
				entries.Add(existingEntries[existingIndex]);
			}
		}

		private IEnumerator PlayMergeOperation(WeaponCraftOperation operation)
		{
			if (operation.Item == null)
			{
				yield break;
			}
			List<VisualEntry> sourceEntries = FindEntries(operation.SourceItems);
			if (sourceEntries.Count != 0)
			{
				int resultIndex = Mathf.Clamp(operation.TargetIndex, 0, Mathf.Max(0, entries.Count - sourceEntries.Count));
				Vector3 targetPosition = GetSlotLocalPosition(resultIndex);
				for (int j = 0; j < sourceEntries.Count; j++)
				{
					PrepareEntryForMove(sourceEntries[j]);
				}
				yield return StartCoroutine(AnimateEntries(sourceEntries, targetPosition, GetMergeMoveDuration()));
				float delay = GetMergeSpawnDelay();
				if (delay > 0f)
				{
					yield return new WaitForSeconds(delay);
				}
				for (int i = 0; i < sourceEntries.Count; i++)
				{
					RemoveEntry(sourceEntries[i]);
				}
				VisualEntry resultEntry = CreateEntry(operation.Item, targetPosition);
				entries.Insert(resultIndex, resultEntry);
				AttachEntryToSlot(resultEntry, resultIndex);
				yield return StartCoroutine(ReflowAllEntries(GetReflowDuration()));
			}
		}

		private VisualEntry CreateEntry(WeaponItem item, Vector3 startPosition)
		{
			EnsureRoot();
			GameObject prefab = ResolvePrefab(item.Tier);
			GameObject instance = ((prefab != null) ? Object.Instantiate(prefab, itemRoot, false) : CreateFallbackInstance(item.Tier));
			instance.name = $"WeaponItem_T{item.Tier}";
			if (instance.TryGetComponent<RectTransform>(out var rect))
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
			return new VisualEntry
			{
				Item = item,
				Instance = instance
			};
		}

		private GameObject CreateFallbackInstance(int tier)
		{
			GameObject fallback = new GameObject($"WeaponItemFallback_T{tier}", typeof(RectTransform));
			fallback.transform.SetParent(itemRoot, false);
			return fallback;
		}

		private IEnumerator ReflowAllEntries(float duration)
		{
			if (entries == null || entries.Count == 0)
			{
				yield break;
			}
			Vector3[] startPositions = new Vector3[entries.Count];
			Vector3[] targetPositions = new Vector3[entries.Count];
			for (int j = 0; j < entries.Count; j++)
			{
				if (entries[j] != null)
				{
					PrepareEntryForMove(entries[j]);
					startPositions[j] = GetEntryPosition(entries[j]);
					targetPositions[j] = GetSlotLocalPosition(j);
				}
			}
			yield return StartCoroutine(AnimateEntries(entries, startPositions, targetPositions, duration));
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries[i] != null)
				{
					AttachEntryToSlot(entries[i], i);
				}
			}
		}

		private IEnumerator AnimateEntries(List<VisualEntry> movingEntries, Vector3 targetPosition, float duration)
		{
			Vector3[] startPositions = new Vector3[movingEntries.Count];
			Vector3[] targetPositions = new Vector3[movingEntries.Count];
			for (int i = 0; i < movingEntries.Count; i++)
			{
				startPositions[i] = GetEntryPosition(movingEntries[i]);
				targetPositions[i] = targetPosition;
			}
			yield return AnimateEntries(movingEntries, startPositions, targetPositions, duration);
		}

		private IEnumerator AnimateEntries(List<VisualEntry> movingEntries, Vector3[] startPositions, Vector3[] targetPositions, float duration)
		{
			if (movingEntries == null || movingEntries.Count == 0)
			{
				yield break;
			}
			int safeCount = Mathf.Min(movingEntries.Count, Mathf.Min(startPositions.Length, targetPositions.Length));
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
			for (int j = 0; j < safeCount; j++)
			{
				SetEntryPosition(movingEntries[j], targetPositions[j]);
			}
		}

		private List<VisualEntry> FindEntries(List<WeaponItem> sourceItems)
		{
			List<VisualEntry> found = new List<VisualEntry>();
			if (sourceItems == null || sourceItems.Count == 0)
			{
				return found;
			}
			for (int i = 0; i < sourceItems.Count; i++)
			{
				WeaponItem sourceItem = sourceItems[i];
				if (sourceItem == null)
				{
					continue;
				}
				for (int j = 0; j < entries.Count; j++)
				{
					if (entries[j].Item == sourceItem)
					{
						found.Add(entries[j]);
						break;
					}
				}
			}
			return found;
		}

		private void RemoveEntry(VisualEntry entry)
		{
			if (entry != null)
			{
				entries.Remove(entry);
				if (entry.Instance != null)
				{
					Object.Destroy(entry.Instance);
				}
			}
		}

		private Vector3 GetSlotLocalPosition(int index)
		{
			RectTransform slot = GetSlotTransform(index);
			if (slot == null || itemRoot == null)
			{
				return Vector3.zero;
			}
			return itemRoot.InverseTransformPoint(slot.position);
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
			if (entry != null)
			{
				if (entry.RectTransform != null)
				{
					entry.RectTransform.SetParent(itemRoot, true);
				}
				else if (entry.Transform != null)
				{
					entry.Transform.SetParent(itemRoot, true);
				}
			}
		}

		private void AttachEntryToSlot(VisualEntry entry, int slotIndex)
		{
			if (entry == null)
			{
				return;
			}
			RectTransform slot = GetSlotTransform(slotIndex);
			if (!(slot == null))
			{
				RectTransform rect = entry.RectTransform;
				if (rect != null)
				{
					rect.SetParent(slot, false);
					rect.localPosition = Vector3.zero;
					rect.localRotation = Quaternion.identity;
					rect.localScale = Vector3.one;
				}
				else if (entry.Transform != null)
				{
					entry.Transform.SetParent(slot, false);
					entry.Transform.localPosition = Vector3.zero;
					entry.Transform.localRotation = Quaternion.identity;
					entry.Transform.localScale = Vector3.one;
				}
			}
		}

		private Vector3 GetEntryPosition(VisualEntry entry)
		{
			if (entry == null)
			{
				return Vector3.zero;
			}
			RectTransform rect = entry.RectTransform;
			if (rect != null)
			{
				return rect.anchoredPosition3D;
			}
			return (entry.Transform != null) ? entry.Transform.localPosition : Vector3.zero;
		}

		private void SetEntryPosition(VisualEntry entry, Vector3 position)
		{
			if (entry != null)
			{
				RectTransform rect = entry.RectTransform;
				if (rect != null)
				{
					rect.anchoredPosition3D = position;
				}
				else if (entry.Transform != null)
				{
					entry.Transform.localPosition = position;
				}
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
			return (config != null) ? config.AddMoveDuration : 0.25f;
		}

		private float GetMergeMoveDuration()
		{
			return (config != null) ? config.MergeMoveDuration : 0.2f;
		}

		private float GetReflowDuration()
		{
			return (config != null) ? config.LayoutReflowDuration : 0.15f;
		}

		private float GetMergeSpawnDelay()
		{
			return (config != null) ? config.MergeSpawnDelay : 0.05f;
		}

		private void EnsureRoot()
		{
			if (!(itemRoot != null))
			{
				RectTransform existing = base.transform.Find("WeaponCraftItems") as RectTransform;
				if (existing != null)
				{
					itemRoot = existing;
					return;
				}
				GameObject root = new GameObject("WeaponCraftItems", typeof(RectTransform));
				root.transform.SetParent(base.transform, false);
				itemRoot = root.GetComponent<RectTransform>();
			}
		}

		private void ClearEntries()
		{
			for (int i = 0; i < entries.Count; i++)
			{
				VisualEntry entry = entries[i];
				if (entry != null && entry.Instance != null)
				{
					Object.Destroy(entry.Instance);
				}
			}
			entries.Clear();
		}
	}
}
