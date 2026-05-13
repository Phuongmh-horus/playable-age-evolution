using System;
using GamePlay.Items;

[Serializable]
public abstract class ItemUnitPropertyOverride
{
	public abstract void ApplyOverrides(ItemUnit itemUnit);
}
