using System.Collections.Generic;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace GamePlay.CollisionSystems
{
	[DisallowMultipleComponent]
	public class CollisionSystem : MonoBehaviour
	{
		private readonly List<IHitable> _targets = new List<IHitable>();

		private readonly List<Transform> _transforms = new List<Transform>();

		private readonly List<uint> _masks = new List<uint>();

		private readonly List<ColliderData> _colliders = new List<ColliderData>();

		private bool _isDirty = false;

		public static CollisionSystem Instance { get; private set; }

		public int Count => _targets.Count;

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Object.Destroy(base.gameObject);
			}
			else
			{
				Instance = this;
			}
		}

		private void OnDestroy()
		{
			if (Instance == this)
			{
				Instance = null;
			}
		}

		public static void Register(IHitable target, Transform transform)
		{
			EnsureInstance();
			if (Instance == null)
			{
				Debug.LogError("[CollisionSystem] Register FAILED: Instance is still NULL after EnsureInstance!");
			}
			else
			{
				Instance.AddTarget(target, transform);
			}
		}

		private static void EnsureInstance()
		{
			if (!(Instance != null))
			{
				GameObject go = new GameObject("CollisionSystem (Auto-Created)");
				Instance = go.AddComponent<CollisionSystem>();
				Object.DontDestroyOnLoad(go);
			}
		}

		public static void Unregister(IHitable target)
		{
			if (!(Instance == null))
			{
				Instance.RemoveTarget(target);
			}
		}

		public static void RegisterBatch(IList<IHitable> targets, IList<Transform> transforms)
		{
			EnsureInstance();
			if (!(Instance == null))
			{
				Instance.AddTargetsBatch(targets, transforms);
			}
		}

		public static void UnregisterAll()
		{
			if (!(Instance == null))
			{
				Instance.RemoveAllTargets();
			}
		}

		public IHitable GetTargetBySortedIndex(int sortedIndex)
		{
			if (sortedIndex < 0 || sortedIndex >= _targets.Count)
			{
				return null;
			}
			return _targets[sortedIndex];
		}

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
			CompactInvalidEntries();
			for (int i = 0; i < _targets.Count; i++)
			{
				if (_targets[i] == target || object.Equals(_targets[i], target))
				{
					_transforms[i] = tr;
					_masks[i] = (uint)(1 << (int)target.EntityType);
					_colliders[i] = target.GetColliderData();
					_isDirty = true;
					return;
				}
			}
			_targets.Add(target);
			_transforms.Add(tr);
			_masks.Add((uint)(1 << (int)target.EntityType));
			ColliderData colData = target.GetColliderData();
			_colliders.Add(colData);
			_isDirty = true;
		}

		private void AddTargetsBatch(IList<IHitable> targets, IList<Transform> transforms)
		{
			if (targets != null && transforms != null && targets.Count == transforms.Count)
			{
				for (int i = 0; i < targets.Count; i++)
				{
					AddTarget(targets[i], transforms[i]);
				}
			}
		}

		private void RemoveTarget(IHitable target)
		{
			if (IsUnityNull(target))
			{
				return;
			}
			bool removedAny = false;
			for (int i = _targets.Count - 1; i >= 0; i--)
			{
				if (_targets[i] == target || object.Equals(_targets[i], target))
				{
					RemoveAtSwapBack(i);
					removedAny = true;
				}
			}
			if (removedAny)
			{
				_isDirty = true;
			}
		}

		private void RemoveAllTargets()
		{
			_targets.Clear();
			_transforms.Clear();
			_masks.Clear();
			_colliders.Clear();
			_isDirty = false;
		}

		public void EnsureDataIsReady()
		{
			if ((_isDirty || (Time.frameCount & 0x1F) == 0) && CompactInvalidEntries())
			{
				_isDirty = true;
			}
			if (_isDirty)
			{
				ManualUpdate();
			}
		}

		public void ManualUpdate()
		{
			_isDirty = false;
			for (int i = _targets.Count - 1; i >= 0; i--)
			{
				IHitable t = _targets[i];
				Transform tr = _transforms[i];
				if (IsUnityNull(t) || tr == null || IsUnityNull(tr))
				{
					RemoveAtSwapBack(i);
				}
				else
				{
					_masks[i] = (uint)(1 << (int)t.EntityType);
					_colliders[i] = t.GetColliderData();
				}
			}
		}

		private bool CompactInvalidEntries()
		{
			bool removedAny = false;
			for (int i = _targets.Count - 1; i >= 0; i--)
			{
				IHitable t = _targets[i];
				Transform tr = _transforms[i];
				if (IsUnityNull(t) || !(tr != null) || IsUnityNull(tr))
				{
					RemoveAtSwapBack(i);
					removedAny = true;
				}
			}
			return removedAny;
		}

		private void RemoveAtSwapBack(int index)
		{
			int last = _targets.Count - 1;
			if (index >= 0 && index <= last)
			{
				if (index != last)
				{
					_targets[index] = _targets[last];
					_transforms[index] = _transforms[last];
					_masks[index] = _masks[last];
					_colliders[index] = _colliders[last];
				}
				_targets.RemoveAt(last);
				_transforms.RemoveAt(last);
				_masks.RemoveAt(last);
				_colliders.RemoveAt(last);
			}
		}

		private static bool IsUnityNull(object obj)
		{
			if (obj == null)
			{
				return true;
			}
			if (obj is Object unityObject)
			{
				return unityObject == null;
			}
			return false;
		}

		public Transform GetTransform(int index)
		{
			if (index < 0 || index >= _transforms.Count)
			{
				return null;
			}
			return _transforms[index];
		}

		public uint GetMask(int index)
		{
			if (index < 0 || index >= _masks.Count)
			{
				return 0u;
			}
			return _masks[index];
		}

		public ColliderData GetColliderData(int index)
		{
			if (index < 0 || index >= _colliders.Count)
			{
				return default(ColliderData);
			}
			return _colliders[index];
		}
	}
}
