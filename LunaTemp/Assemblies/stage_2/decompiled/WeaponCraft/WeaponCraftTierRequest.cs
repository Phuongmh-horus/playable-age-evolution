using System;
using UnityEngine;

namespace WeaponCraft
{
	[Serializable]
	public struct WeaponCraftTierRequest
	{
		[Min(1f)]
		public int Tier;

		[Min(1f)]
		public int Amount;

		public WeaponCraftTierRequest(int tier, int amount = 1)
		{
			Tier = Mathf.Max(1, tier);
			Amount = Mathf.Max(1, amount);
		}
	}
}
