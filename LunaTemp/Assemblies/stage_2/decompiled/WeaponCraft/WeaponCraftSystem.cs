using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WeaponCraft
{
	public sealed class WeaponCraftSystem : MonoSingleton<WeaponCraftSystem>
	{
		private sealed class IncomingBatch
		{
			public readonly List<WeaponItem> Items;

			public readonly Vector3 FlyFromPosition;

			public IncomingBatch(List<WeaponItem> items, Vector3 flyFromPosition)
			{
				Items = items;
				FlyFromPosition = flyFromPosition;
			}
		}

		[Header("Craft Settings")]
		[SerializeField]
		private WeaponCraftConfigSO config;

		[SerializeField]
		private WeaponCraftVisualSystem visualSystem;

		private readonly List<WeaponItem> items = new List<WeaponItem>();

		private readonly Queue<IncomingBatch> incomingItems = new Queue<IncomingBatch>();

		private readonly Dictionary<WeaponItem, int> sequenceByItem = new Dictionary<WeaponItem, int>();

		private int nextSequence = 1;

		private Coroutine processRoutine;

		private int _lastNotifiedTopTier = -1;

		public List<WeaponItem> Items => items;

		public bool HasItems => items.Count > 0;

		public bool IsProcessing => processRoutine != null;

		public WeaponCraftConfigSO Config => config;

		public WeaponCraftVisualSystem VisualSystem => visualSystem;

		public event Action<WeaponItem> ItemAdded;

		protected override void Awake()
		{
			base.Awake();
			EnsureVisualSystem();
		}

		private void OnEnable()
		{
			EnsureVisualSystem();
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

		public WeaponItem ReceiveItem(WeaponItem item, Vector3 flyFromPosition)
		{
			if (item == null)
			{
				return null;
			}
			WeaponItem runtimeItem = item.Clone();
			EnsureSequence(runtimeItem);
			EnqueueIncomingBatch(new List<WeaponItem>(1) { runtimeItem }, flyFromPosition);
			this.ItemAdded?.Invoke(runtimeItem);
			return runtimeItem;
		}

		public WeaponItem ReceiveItem(WeaponItem item)
		{
			return ReceiveItem(item, base.transform.position);
		}

		public WeaponItem ReceiveItem(int tier, Vector3 flyFromPosition)
		{
			List<WeaponItem> spawnedItems = ReceiveItem(tier, flyFromPosition, 1);
			return (spawnedItems.Count > 0) ? spawnedItems[0] : null;
		}

		public List<WeaponItem> ReceiveItem(int tier, Vector3 flyFromPosition, int count)
		{
			count = Mathf.Max(1, count);
			List<WeaponItem> runtimeItems = new List<WeaponItem>(count);
			for (int i = 0; i < count; i++)
			{
				WeaponItem runtimeItem = new WeaponItem(tier);
				EnsureSequence(runtimeItem);
				runtimeItems.Add(runtimeItem);
				this.ItemAdded?.Invoke(runtimeItem);
			}
			EnqueueIncomingBatch(runtimeItems, flyFromPosition);
			return runtimeItems;
		}

		private void EnqueueIncomingBatch(List<WeaponItem> runtimeItems, Vector3 flyFromPosition)
		{
			if (runtimeItems == null || runtimeItems.Count == 0)
			{
				Debug.LogWarning("[WeaponCraftSystem] EnqueueIncomingBatch skipped: runtimeItems is null or empty.");
				return;
			}
			incomingItems.Enqueue(new IncomingBatch(runtimeItems, flyFromPosition));
			TryStartProcessing();
		}

		public WeaponItem GetFirstItemOrDefault()
		{
			return (items.Count > 0) ? items[0] : null;
		}

		public WeaponItem EnsureStarterItem()
		{
			WeaponItem firstItem = GetFirstItemOrDefault();
			if (firstItem != null)
			{
				return firstItem;
			}
			List<WeaponItem> starterItem = ReceiveItem(1, base.transform.position, 1);
			return (starterItem.Count > 0) ? starterItem[0] : null;
		}

		private Vector3 GetScreenCenterWorldPosition()
		{
			Camera cam = Camera.main;
			if (cam == null)
			{
				return base.transform.position;
			}
			float depth = Vector3.Dot(base.transform.position - cam.transform.position, cam.transform.forward);
			if (depth <= cam.nearClipPlane)
			{
				depth = Mathf.Max(1f, cam.nearClipPlane + 1f);
			}
			return cam.ScreenToWorldPoint(new Vector3((float)Screen.width * 0.5f, (float)Screen.height * 0.5f, depth));
		}

		private void EnsureVisualSystem()
		{
			if (visualSystem == null)
			{
				visualSystem = GetComponentInChildren<WeaponCraftVisualSystem>(true);
			}
			if (visualSystem == null)
			{
				GameObject visualRoot = new GameObject("WeaponCraftVisual");
				visualRoot.transform.SetParent(base.transform, false);
				visualSystem = visualRoot.AddComponent<WeaponCraftVisualSystem>();
			}
			visualSystem.Bind(config);
		}

		private void TryStartProcessing()
		{
			if (base.isActiveAndEnabled && incomingItems.Count != 0)
			{
				processRoutine = StartCoroutine(ProcessQueue());
			}
		}

		private IEnumerator ProcessQueue()
		{
			while (incomingItems.Count > 0)
			{
				IncomingBatch incoming = incomingItems.Dequeue();
				List<WeaponCraftOperation> batch = BuildBatch(incoming);
				if (visualSystem != null && batch.Count > 0)
				{
					yield return visualSystem.PlayBatch(batch);
				}
				NotifyMainWeaponChanged();
			}
			processRoutine = null;
		}

		private void NotifyMainWeaponChanged()
		{
			if (items.Count == 0)
			{
				return;
			}
			WeaponItem topItem = items[0];
			if (topItem.Tier != _lastNotifiedTopTier)
			{
				_lastNotifiedTopTier = topItem.Tier;
				GameplayManager manager = MonoSingleton<GameplayManager>.Instance;
				if (manager != null)
				{
					manager.SetMainWeapon(topItem);
				}
			}
		}

		private List<WeaponCraftOperation> BuildBatch(IncomingBatch incoming)
		{
			List<WeaponCraftOperation> operations = new List<WeaponCraftOperation>(8);
			if (incoming == null || incoming.Items == null || incoming.Items.Count == 0)
			{
				return operations;
			}
			HashSet<WeaponItem> incomingLookup = new HashSet<WeaponItem>(incoming.Items);
			for (int k = 0; k < incoming.Items.Count; k++)
			{
				WeaponItem runtimeItem = incoming.Items[k];
				items.Add(runtimeItem);
				EnsureSequence(runtimeItem);
			}
			SortItems();
			for (int j = 0; j < items.Count; j++)
			{
				WeaponItem runtimeItem2 = items[j];
				if (incomingLookup.Contains(runtimeItem2))
				{
					operations.Add(WeaponCraftOperation.CreateAdd(runtimeItem2, incoming.FlyFromPosition, j));
				}
			}
			while (true)
			{
				int craftTier = FindLowestCraftableTier();
				if (craftTier < 0)
				{
					break;
				}
				int mergeCount = GetMergeCount();
				List<WeaponItem> sources = CollectSources(craftTier, mergeCount);
				if (sources.Count < mergeCount)
				{
					break;
				}
				int resultTier = craftTier + 1;
				if (resultTier > GetMaxTier())
				{
					break;
				}
				for (int i = 0; i < sources.Count; i++)
				{
					WeaponItem source = sources[i];
					items.Remove(source);
					sequenceByItem.Remove(source);
				}
				WeaponItem resultItem = new WeaponItem(resultTier);
				EnsureSequence(resultItem);
				items.Add(resultItem);
				SortItems();
				operations.Add(WeaponCraftOperation.CreateMerge(resultItem, sources, items.IndexOf(resultItem)));
			}
			return operations;
		}

		private int FindLowestCraftableTier()
		{
			if (items.Count < GetMergeCount())
			{
				return -1;
			}
			Dictionary<int, int> counts = new Dictionary<int, int>();
			for (int i = 0; i < items.Count; i++)
			{
				int currentTier = items[i].Tier;
				if (counts.TryGetValue(currentTier, out var count))
				{
					counts[currentTier] = count + 1;
				}
				else
				{
					counts[currentTier] = 1;
				}
			}
			int lowestTier = int.MaxValue;
			foreach (KeyValuePair<int, int> pair in counts)
			{
				if (pair.Key < GetMaxTier() && pair.Value >= GetMergeCount() && pair.Key < lowestTier)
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
			Dictionary<int, int> counts = new Dictionary<int, int>();
			for (int i = 0; i < items.Count; i++)
			{
				int currentTier = items[i].Tier;
				if (counts.TryGetValue(currentTier, out var count))
				{
					counts[currentTier] = count + 1;
				}
				else
				{
					counts[currentTier] = 1;
				}
			}
			int lowestTier = int.MaxValue;
			foreach (KeyValuePair<int, int> pair in counts)
			{
				if (pair.Key < GetMaxTier() && pair.Value >= GetMergeCount() && pair.Key < lowestTier)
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
			List<WeaponItem> sources = new List<WeaponItem>(count);
			int i = items.Count - 1;
			while (i >= 0 && sources.Count < count)
			{
				if (items[i].Tier == tier)
				{
					sources.Add(items[i]);
				}
				i--;
			}
			sources.Reverse();
			return sources;
		}

		private void SortItems()
		{
			items.Sort(CompareItems);
		}

		private int CompareItems(WeaponItem left, WeaponItem right)
		{
			if (left == right)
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

		private int GetSequence(WeaponItem item)
		{
			if (item == null)
			{
				return int.MaxValue;
			}
			int sequence;
			return sequenceByItem.TryGetValue(item, out sequence) ? sequence : int.MaxValue;
		}

		private void EnsureSequence(WeaponItem item)
		{
			if (item != null && !sequenceByItem.ContainsKey(item))
			{
				sequenceByItem[item] = nextSequence++;
			}
		}

		private int GetMergeCount()
		{
			return (config != null) ? config.MergeCount : 3;
		}

		private int GetMaxTier()
		{
			return (config != null) ? config.MaxTier : int.MaxValue;
		}
	}
}
