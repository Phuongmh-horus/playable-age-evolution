using UnityEngine;

public static class DataManager
{
	public static PlayerData PlayerData { get; private set; }

	public static bool IsInitialized { get; private set; }

	public static void InitData()
	{
		if (!IsInitialized)
		{
			PlayerData = new PlayerData();
			ResetToDefault();
			IsInitialized = true;
			Debug.Log("[DataManager] Playable data initialized");
		}
	}

	public static void ResetToDefault()
	{
		if (PlayerData == null)
		{
			PlayerData = new PlayerData();
		}
		PlayerData playerData = PlayerData;
		if (playerData.Currency == null)
		{
			playerData.Currency = new CurrencyData();
		}
		PlayerData.Currency.Cash = 1000;
		PlayerData.Currency.Gem = 0;
		playerData = PlayerData;
		if (playerData.WheelData == null)
		{
			playerData.WheelData = new WheelData();
		}
		PlayerData.WheelData.CardCount = 1;
		PlayerData.WheelData.CardLevel = 1;
		PlayerData.WheelData.CardStar = 0;
		playerData = PlayerData;
		if (playerData.CapacityData == null)
		{
			playerData.CapacityData = new CapacityData();
		}
		PlayerData.CapacityData.Level = 1;
		PlayerData.CapacityData.Capacity = 1;
		PlayerData.CapacityData.Progress = 0;
		PlayerData.IncomeLevel = 1;
		playerData = PlayerData;
		if (playerData.LevelSaveData == null)
		{
			playerData.LevelSaveData = new LevelSaveData();
		}
		PlayerData.LevelSaveData.EraId = 1;
		PlayerData.LevelSaveData.ContentId = 0;
	}

	public static void ChangeCash(int amount)
	{
		if (PlayerData?.Currency != null)
		{
			int oldValue = PlayerData.Currency.Cash;
			PlayerData.Currency.Cash = Mathf.Max(0, PlayerData.Currency.Cash + amount);
			GameEventBus.OnCurrencyChanged?.Invoke(oldValue, PlayerData.Currency.Cash);
			GameEventBus.OnCashChange?.Invoke();
			if (amount > 0)
			{
				GameEventBus.OnGainGold?.Invoke();
			}
		}
	}

	public static void ChangeGem(int amount)
	{
		if (PlayerData?.Currency != null)
		{
			PlayerData.Currency.Gem = Mathf.Max(0, PlayerData.Currency.Gem + amount);
			GameEventBus.OnGemChange?.Invoke();
		}
	}

	public static bool HasEnoughCash(int amount)
	{
		return PlayerData?.Currency != null && PlayerData.Currency.Cash >= amount;
	}

	public static bool HasEnoughGem(int amount)
	{
		return PlayerData?.Currency != null && PlayerData.Currency.Gem >= amount;
	}

	public static bool TrySpendCash(int amount)
	{
		if (!HasEnoughCash(amount))
		{
			return false;
		}
		ChangeCash(-amount);
		return true;
	}

	public static bool TrySpendGem(int amount)
	{
		if (!HasEnoughGem(amount))
		{
			return false;
		}
		ChangeGem(-amount);
		return true;
	}

	public static void AddWheelCard()
	{
		if (PlayerData?.WheelData != null)
		{
			PlayerData.WheelData.CardCount++;
			GameEventBus.OnAddWheelCard?.Invoke();
		}
	}

	public static void BoostWheelCard()
	{
		if (PlayerData?.WheelData != null)
		{
			PlayerData.WheelData.CardStar++;
			if (PlayerData.WheelData.CardStar >= 3)
			{
				PlayerData.WheelData.CardStar = 0;
				PlayerData.WheelData.CardLevel++;
				GameEventBus.OnBoostWheelCardLevelUpOnly?.Invoke();
				GameEventBus.OnBoostWheelCard?.Invoke();
			}
		}
	}

	public static void SetWheelData(int cardCount, int cardLevel, int cardStar)
	{
		if (PlayerData?.WheelData != null)
		{
			PlayerData.WheelData.CardCount = Mathf.Max(1, cardCount);
			PlayerData.WheelData.CardLevel = Mathf.Max(1, cardLevel);
			PlayerData.WheelData.CardStar = Mathf.Clamp(cardStar, 0, 2);
		}
	}

	public static void AddCapacityProgress(int amount)
	{
		if (PlayerData?.CapacityData != null)
		{
			PlayerData.CapacityData.Progress += amount;
			int progressPerLevel = 10;
			while (PlayerData.CapacityData.Progress >= progressPerLevel)
			{
				PlayerData.CapacityData.Progress -= progressPerLevel;
				PlayerData.CapacityData.Level++;
				PlayerData.CapacityData.Capacity++;
			}
			GameEventBus.UpdateCapacityBar?.Invoke();
		}
	}

	public static void UpgradeCapacity()
	{
		if (PlayerData?.CapacityData != null)
		{
			PlayerData.CapacityData.Level++;
			PlayerData.CapacityData.Capacity++;
			GameEventBus.UpgradeCapacity?.Invoke(PlayerData.CapacityData.Level);
		}
	}

	public static void UpgradeIncome()
	{
		if (PlayerData != null)
		{
			PlayerData.IncomeLevel++;
		}
	}

	public static int GetIncomeAmount()
	{
		if (PlayerData == null)
		{
			return 10;
		}
		return 10 + PlayerData.IncomeLevel * 5;
	}

	public static void ChangeLevel(bool isWin)
	{
		if (PlayerData?.LevelSaveData != null)
		{
			if (isWin)
			{
				PlayerData.LevelSaveData.ContentId++;
				GameEventBus.OnNewLevel?.Invoke();
			}
			else
			{
				PlayerData.LevelSaveData.ContentId = 0;
			}
		}
	}

	public static void ResetForNewEra()
	{
		if (PlayerData != null)
		{
			if (PlayerData.WheelData != null)
			{
				PlayerData.WheelData.CardCount = 1;
				PlayerData.WheelData.CardLevel = 1;
				PlayerData.WheelData.CardStar = 0;
			}
			if (PlayerData.CapacityData != null)
			{
				PlayerData.CapacityData.Level = 1;
				PlayerData.CapacityData.Capacity = 1;
				PlayerData.CapacityData.Progress = 0;
			}
			PlayerData.IncomeLevel = 1;
		}
	}

	public static void SavePlayerData()
	{
	}
}
