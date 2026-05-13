using System;
using GamePlay.Items;

[Serializable]
public class CapacityPillarOverride : ItemUnitPropertyOverride
{
	public bool overrideValue;

	public int Armor = 10;

	public override void ApplyOverrides(ItemUnit itemUnit)
	{
		CapacityIncreasePillar target = itemUnit as CapacityIncreasePillar;
		if (!(target == null) && target.Data != null)
		{
			target.Data.Armor = Armor;
		}
	}
}
