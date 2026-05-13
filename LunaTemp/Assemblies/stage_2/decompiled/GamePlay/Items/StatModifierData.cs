using System;
using UnityEngine;

namespace GamePlay.Items
{
	[Serializable]
	public class StatModifierData
	{
		[Tooltip("Loại Stat")]
		public StatType Type;

		[Tooltip("Giá trị. Dùng số Âm để giảm, Dương để tăng.")]
		public int Value;

		[Tooltip("Giá trị giáp")]
		public int Armor;

		public virtual void AdjustValue(int amount)
		{
			if (Armor > 0)
			{
				Armor--;
			}
			else
			{
				Value += amount;
			}
		}

		public virtual void ResetValue()
		{
		}
	}
}
