using System.Collections;
using System.Collections.Generic;
using GamePlay.Characters;
using GamePlay.ComponentSystems;
using GamePlay.Crushers;
using GamePlay.Entities;
using TMPro;
using UnityEngine;

namespace GamePlay.Items
{
	public class CapacityIncreaseGate : StatModifierItem<CapacityIncreaseGateData>
	{
		[Header("Spawn Settings")]
		[SerializeField]
		private Transform[] slots;

		[Header("Playable Options")]
		[Tooltip("Nếu gate đã full slot thì có nuốt (despawn) belt không?")]
		[SerializeField]
		private bool despawnBeltWhenFull = true;

		private readonly Dictionary<int, List<CharacterUnit>> _beltUnits = new Dictionary<int, List<CharacterUnit>>();

		private int _beltUnitCount;

		private bool _hasCollided = false;

		private new void Awake()
		{
			if (_entityType == EntityType.None)
			{
				_entityType = EntityType.CapacityGate;
				Debug.LogWarning("[CapacityIncreaseGate] " + base.gameObject.name + " had EntityType.None! Auto-set to CapacityGate.");
			}
		}

		public override void Initialize()
		{
			_hasCollided = false;
			if (colliderSize.x <= 0f || colliderSize.y <= 0f || colliderSize.z <= 0f)
			{
				colliderSize = new Vector3(5f, 5f, 5f);
			}
			ApplyDepthToTexts();
			ClearBelts();
			base.Initialize();
			if (Data.RequestDataList == null)
			{
				Data.RequestDataList = new List<CardSpawnRequestData>();
			}
			else
			{
				Data.RequestDataList.Clear();
			}
		}

		private void ApplyDepthToTexts()
		{
			StartCoroutine(FixTextDepthDelayed());
		}

		private IEnumerator FixTextDepthDelayed()
		{
			yield return null;
			TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
			if (texts == null || texts.Length == 0)
			{
				yield break;
			}
			MaterialPropertyBlock mbp = new MaterialPropertyBlock();
			TMP_Text[] array = texts;
			foreach (TMP_Text t in array)
			{
				if (t == null)
				{
					continue;
				}
				t.isOverlay = false;
				t.ForceMeshUpdate();
				Renderer renderer = t.GetComponent<Renderer>();
				if (renderer != null)
				{
					renderer.GetPropertyBlock(mbp);
					mbp.SetInt("_ZTest", 4);
					renderer.SetPropertyBlock(mbp);
					renderer.sortingOrder = 0;
					Material shared = renderer.sharedMaterial;
					if (shared != null && shared.renderQueue != 3000)
					{
						shared.renderQueue = 3000;
					}
				}
			}
		}

		private void ClearBelts()
		{
			_beltUnitCount = 0;
			foreach (List<CharacterUnit> subList in _beltUnits.Values)
			{
				if (subList == null)
				{
					continue;
				}
				int innerCount = subList.Count;
				for (int i = 0; i < innerCount; i++)
				{
					CharacterUnit unit = subList[i];
					if (!(unit == null))
					{
						unit.Transform.parent = null;
						unit.Transform.localScale = Vector3.one;
						unit.Despawn();
					}
				}
				subList.Clear();
			}
			_beltUnits.Clear();
		}

		protected override void HandleWheelCollision()
		{
			if (!_hasCollided)
			{
				_hasCollided = true;
				if (Data.RequestDataList == null || Data.RequestDataList.Count <= 0)
				{
					Debug.LogWarning("[Gate] WARNING: RequestDataList is EMPTY or NULL! Cards will NOT be added!");
				}
				MonoSingleton<GameplayManager>.Instance.ChangeStatModifierData(Data);
				DespawnInterval();
			}
		}

		protected override void HandleNonWheelCollision(IAttacker source)
		{
		}

		protected override void DespawnInterval()
		{
			ClearBelts();
			base.DespawnInterval();
		}

		public Transform AddCharacter(CharacterUnit belt)
		{
			if (belt == null)
			{
				Debug.LogWarning("[Gate] AddCharacter ABORTED: belt is null!");
				return null;
			}
			if (slots == null || slots.Length == 0)
			{
				Debug.LogWarning("[Gate] AddCharacter ABORTED: slots is null or empty!");
				return null;
			}
			if (_beltUnitCount >= slots.Length)
			{
				if (despawnBeltWhenFull)
				{
					belt.Transform.parent = null;
					belt.Transform.localScale = Vector3.one;
					belt.Despawn();
				}
				return null;
			}
			if (!_beltUnits.TryGetValue(belt.Level, out var list))
			{
				list = new List<CharacterUnit>();
				_beltUnits.Add(belt.Level, list);
			}
			list.Add(belt);
			_beltUnitCount++;
			AdjustStatModifierValue(belt.Level, 1);
			return slots[_beltUnitCount - 1];
		}

		private void AdjustStatModifierValue(int level, int amount)
		{
			Data.AdjustValue(level, amount);
		}
	}
}
