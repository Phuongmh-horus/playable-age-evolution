using System;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace GamePlay.Items
{
	public abstract class StatModifierItem<TData> : ItemUnit where TData : StatModifierData
	{
		[Header("Data Settings")]
		[SerializeField]
		public TData Data;

		public static event Action<StatModifierData> OnAppliedToWheel;

		public override void Initialize()
		{
			base.Initialize();
			AdjustStatModifierValue();
		}

		protected override void HandleWheelCollision()
		{
			if (Data != null)
			{
				MonoSingleton<GameplayManager>.Instance.ChangeStatModifierData(Data);
				StatModifierItem<TData>.OnAppliedToWheel?.Invoke(Data);
			}
			base.HandleWheelCollision();
		}

		protected override void HandleNonWheelCollision(IAttacker source)
		{
			base.HandleNonWheelCollision(source);
			if (source != null)
			{
				AdjustStatModifierValue(source.Damage);
			}
		}

		protected virtual void AdjustStatModifierValue(int value = 0)
		{
			if (Data != null)
			{
				Data.AdjustValue(value);
			}
		}
	}
}
