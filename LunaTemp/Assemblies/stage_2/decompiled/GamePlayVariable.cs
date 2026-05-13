using GamePlay.Characters;
using GamePlay.ComponentSystems;
using UnityEngine;

[CreateAssetMenu(fileName = "GamePlayVariable", menuName = "ScriptableObjects/GamePlay/GamePlayVariable")]
public class GamePlayVariable : ScriptableObject
{
	[Header("Variables")]
	public WheelVariable WheelVariable;

	public CharacterVariable CharacterVariable;

	public EvolutionVariable EvolutionVariable;

	[Header("Tuning (Playable)")]
	[Tooltip("Mỗi điểm FireRate sẽ giảm Duration của Character MoveVariable (duration càng thấp = fire rate càng cao).")]
	[SerializeField]
	private float fireRateDurationStep = 0.05f;

	[Tooltip("Giới hạn thấp nhất cho Duration để tránh về 0.")]
	[SerializeField]
	private float minFireRateDuration = 0.1f;

	[Tooltip("Mỗi điểm FireRange sẽ cộng vào MaxDistance của Character MoveVariable.")]
	[SerializeField]
	private float fireRangeDistanceStep = 1f;

	[Tooltip("Mỗi điểm MoveSpeed sẽ cộng vào ForwardSpeed của WheelVariable.")]
	[SerializeField]
	private float moveSpeedStep = 0.5f;

	public void ResetNewGame()
	{
	}

	public void ResetCharacterVariable()
	{
		if (CharacterVariable != null)
		{
			CharacterVariable.ResetValues();
		}
	}

	public void ResetWheelVariable()
	{
		if (WheelVariable != null)
		{
			WheelVariable.ResetValues();
		}
	}

	public void ResetWheelVariable_MoveSpeed()
	{
		if (!(WheelVariable == null))
		{
			WheelVariable.ForwardSpeed = WheelVariable.DefaultForwardSpeed;
		}
	}

	public void ResetEvolutionVariable()
	{
		if (EvolutionVariable != null)
		{
			EvolutionVariable.ResetValues();
			SyncCapacityDataToPlayerState();
			GameEventBus.UpdateCapacityBar?.Invoke();
		}
	}

	public void ChangeFireRateVariable(int addPoint)
	{
		if (WheelVariable == null)
		{
			return;
		}
		ItemDataSO dataOnly;
		if (TryResolveItemConfig(out var itemData, out var itemConfig) && itemData.MaxFireRatePoint > 0f)
		{
			float minFireRate2 = itemConfig.MinFireRate;
			float maxFireRate2 = itemConfig.MaxFireRate;
			float fireRatePerPoint2 = (maxFireRate2 - minFireRate2) / itemData.MaxFireRatePoint;
			float addFireRate2 = (float)addPoint * fireRatePerPoint2;
			float newFireRate2 = Mathf.Clamp(WheelVariable.TurnDuration - addFireRate2, minFireRate2, maxFireRate2);
			if (!Mathf.Approximately(newFireRate2, WheelVariable.TurnDuration))
			{
				WheelVariable.TurnDuration = newFireRate2;
			}
		}
		else if (TryResolveItemDataOnly(out dataOnly) && dataOnly.MaxFireRatePoint > 0f)
		{
			float maxFireRate = ((WheelVariable != null) ? WheelVariable.DefaultTurnDuration : WheelVariable.TurnDuration);
			float minFireRate = minFireRateDuration;
			float fireRatePerPoint = (maxFireRate - minFireRate) / dataOnly.MaxFireRatePoint;
			float addFireRate = (float)addPoint * fireRatePerPoint;
			float newFireRate = Mathf.Clamp(WheelVariable.TurnDuration - addFireRate, minFireRate, maxFireRate);
			if (!Mathf.Approximately(newFireRate, WheelVariable.TurnDuration))
			{
				WheelVariable.TurnDuration = newFireRate;
			}
		}
		else
		{
			WheelVariable.TurnDuration = Mathf.Max(minFireRateDuration, WheelVariable.TurnDuration - (float)addPoint * fireRateDurationStep);
		}
	}

	public void ChangeFireRangeVariable(int addPoint)
	{
		if (CharacterVariable == null)
		{
			return;
		}
		MoveVariable mv = CharacterVariable.MoveVariable;
		if (mv == null)
		{
			return;
		}
		ItemDataSO itemDataOnly;
		if (TryResolveItemConfig(out var itemData, out var itemConfig) && itemData.MaxFireRangePoint > 0f)
		{
			float minFireRange2 = itemConfig.MinFireRange;
			float maxFireRange2 = itemConfig.MaxFireRange;
			float fireRangePerPoint = (maxFireRange2 - minFireRange2) / itemData.MaxFireRangePoint;
			float addFireRange = (float)addPoint * fireRangePerPoint;
			float newFireRange2 = Mathf.Clamp(mv.MaxDistance + addFireRange, minFireRange2, maxFireRange2);
			if (!Mathf.Approximately(newFireRange2, mv.MaxDistance))
			{
				mv.MaxDistance = newFireRange2;
			}
		}
		else if (TryResolveItemDataOnly(out itemDataOnly) && itemDataOnly.MaxFireRangePoint > 0f)
		{
			float minFireRange = mv.DefaultMaxDistance;
			float totalIncrease = fireRangeDistanceStep;
			float maxFireRange = minFireRange + totalIncrease;
			if (maxFireRange < minFireRange)
			{
				maxFireRange = minFireRange;
			}
			float perPoint = totalIncrease / Mathf.Max(1f, itemDataOnly.MaxFireRangePoint);
			float newFireRange = Mathf.Clamp(mv.MaxDistance + (float)addPoint * perPoint, minFireRange, maxFireRange);
			if (!Mathf.Approximately(newFireRange, mv.MaxDistance))
			{
				mv.MaxDistance = newFireRange;
			}
		}
		else
		{
			mv.MaxDistance = Mathf.Max(0f, mv.MaxDistance + (float)addPoint * fireRangeDistanceStep);
		}
	}

	public void ChangeMoveSpeedVariable(int addPoint)
	{
		if (!(WheelVariable == null))
		{
			WheelVariable.ForwardSpeed = Mathf.Max(0f, WheelVariable.ForwardSpeed + (float)addPoint * moveSpeedStep);
		}
	}

	private static bool TryResolveItemConfig(out ItemDataSO itemData, out ItemConfigSO itemConfig)
	{
		itemData = null;
		itemConfig = null;
		if (MonoSingleton<ConfigHolder>.Instance != null)
		{
			itemData = MonoSingleton<ConfigHolder>.Instance.GetCurrentItemConfig();
			itemConfig = MonoSingleton<ConfigHolder>.Instance.ItemConfigSO;
		}
		if (itemData == null && MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.PlayableEra != null)
		{
			itemData = MonoSingleton<GameplayManager>.Instance.PlayableEra.ItemConfig;
		}
		if (itemConfig == null)
		{
			itemConfig = Resources.Load<ItemConfigSO>("ItemConfigSO");
		}
		return itemData != null && itemConfig != null;
	}

	private static bool TryResolveItemDataOnly(out ItemDataSO itemData)
	{
		itemData = null;
		if (MonoSingleton<ConfigHolder>.Instance != null)
		{
			itemData = MonoSingleton<ConfigHolder>.Instance.GetCurrentItemConfig();
		}
		if (itemData == null && MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.PlayableEra != null)
		{
			itemData = MonoSingleton<GameplayManager>.Instance.PlayableEra.ItemConfig;
		}
		return itemData != null;
	}

	public void ChangeEvolutionPointVariable(int addPoint)
	{
		if (EvolutionVariable == null)
		{
			return;
		}
		EvolutionVariable.ProgressPoint = Mathf.Max(0, EvolutionVariable.ProgressPoint + addPoint);
		int previousCapacity = EvolutionVariable.Capacity;
		EvolutionConfigSO evoConfig = ResolveEvolutionConfig();
		if (evoConfig != null)
		{
			int maxLevel = evoConfig.GetMaxLevel();
			while (EvolutionVariable.Capacity < maxLevel)
			{
				int required = evoConfig.GetPointsRequiredForLevel(EvolutionVariable.Capacity + 1);
				if (required <= 0 || EvolutionVariable.ProgressPoint < required)
				{
					break;
				}
				EvolutionVariable.ProgressPoint -= required;
				EvolutionVariable.Capacity++;
			}
		}
		if (EvolutionVariable.Capacity > previousCapacity)
		{
			GameEventBus.UpgradeCapacity?.Invoke(EvolutionVariable.Capacity);
		}
		SyncCapacityDataToPlayerState();
		GameEventBus.UpdateCapacityBar?.Invoke();
	}

	public void ChangeCapacityVariable(int addPoint)
	{
		if (!(EvolutionVariable == null))
		{
			EvolutionVariable.Capacity = Mathf.Max(0, EvolutionVariable.Capacity + addPoint);
			SyncCapacityDataToPlayerState();
		}
	}

	private EvolutionConfigSO ResolveEvolutionConfig()
	{
		if (MonoSingleton<ConfigHolder>.Instance != null)
		{
			EvolutionConfigSO cfg = MonoSingleton<ConfigHolder>.Instance.GetCurrentEvolutionConfig();
			if (cfg != null)
			{
				return cfg;
			}
		}
		if (MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.PlayableEra != null)
		{
			return MonoSingleton<GameplayManager>.Instance.PlayableEra.EvolutionConfig;
		}
		return null;
	}

	private void SyncCapacityDataToPlayerState()
	{
		if (!(EvolutionVariable == null) && DataManager.PlayerData != null)
		{
			if (DataManager.PlayerData.CapacityData == null)
			{
				DataManager.PlayerData.CapacityData = new CapacityData();
			}
			DataManager.PlayerData.CapacityData.Capacity = Mathf.Max(1, EvolutionVariable.Capacity);
			DataManager.PlayerData.CapacityData.Level = Mathf.Max(1, EvolutionVariable.Capacity);
			DataManager.PlayerData.CapacityData.Progress = Mathf.Max(0, EvolutionVariable.ProgressPoint);
		}
	}
}
