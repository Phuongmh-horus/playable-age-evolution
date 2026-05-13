using System;
using GamePlay.Items;
using UnityEngine;

public static class GameEventBus
{
	public static Action OnShowCTA;

	public static Action OnCTAClicked;

	public static Action OnGameStart;

	public static Action<bool> OnGameEnd;

	public static Action<int> OnCharacterSpawned;

	public static Action<int> OnGatePassed;

	public static Action OnWheelKnockback;

	public static Action<int> OnEraChanged;

	public static Action<StatModifierData> OnStatModifierApplied;

	public static Action UpdateCapacityBar;

	public static Action<int> UpgradeCapacity;

	public static Func<Vector3> GetCapacityBarPosition;

	public static Action OnAddWheelCard;

	public static Action OnBoostWheelCard;

	public static Action OnBoostWheelCardLevelUpOnly;

	public static Action<int, int> OnCurrencyChanged;

	public static Action OnGainGold;

	public static Action OnCashChange;

	public static Action OnGemChange;

	public static Action<float> OnChangeSound;

	public static Action<float> OnChangeSoundFx;

	public static Action OnCompleteGamePlayTutorial;

	public static Action OnNewLevel;

	public static void ClearAll()
	{
		OnShowCTA = null;
		OnCTAClicked = null;
		OnGameStart = null;
		OnGameEnd = null;
		OnCharacterSpawned = null;
		OnGatePassed = null;
		OnWheelKnockback = null;
		OnEraChanged = null;
		OnStatModifierApplied = null;
		UpdateCapacityBar = null;
		UpgradeCapacity = null;
		GetCapacityBarPosition = null;
		OnAddWheelCard = null;
		OnBoostWheelCard = null;
		OnBoostWheelCardLevelUpOnly = null;
		OnCurrencyChanged = null;
		OnGainGold = null;
		OnCashChange = null;
		OnGemChange = null;
		OnChangeSound = null;
		OnChangeSoundFx = null;
		OnCompleteGamePlayTutorial = null;
		OnNewLevel = null;
	}

	public static void SubscribeStatModifierEvents()
	{
		StatModifierItem<StatModifierData>.OnAppliedToWheel += HandleStatModifierApplied;
	}

	public static void UnsubscribeStatModifierEvents()
	{
		StatModifierItem<StatModifierData>.OnAppliedToWheel -= HandleStatModifierApplied;
	}

	private static void HandleStatModifierApplied(StatModifierData data)
	{
		OnStatModifierApplied?.Invoke(data);
	}
}
