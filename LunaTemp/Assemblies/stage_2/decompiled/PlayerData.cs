using System;

[Serializable]
public class PlayerData
{
	public CurrencyData Currency;

	public WheelData WheelData;

	public CapacityData CapacityData;

	public int IncomeLevel = 1;

	public LevelSaveData LevelSaveData;

	public int LevelDisplay = 1;

	public PlayerData()
	{
		Currency = new CurrencyData();
		WheelData = new WheelData();
		CapacityData = new CapacityData();
		LevelSaveData = new LevelSaveData();
	}
}
