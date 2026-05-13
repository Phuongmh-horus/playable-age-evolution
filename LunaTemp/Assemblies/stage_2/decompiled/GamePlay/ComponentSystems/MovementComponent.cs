using System;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public class MovementComponent : BaseComponent, IMover, IComponent
	{
		[Header("Config")]
		[SerializeField]
		protected MoveVariable moveVariable;

		public Vector3 MoveDirection => CacheTransform.forward;

		public float MaxDistance => moveVariable.MaxDistance;

		public float Duration => moveVariable.Duration;

		public event Action OnMovementComplete = delegate
		{
		};

		public override void Initialize()
		{
			this.OnMovementComplete = delegate
			{
			};
		}

		public void OnMovementFinished()
		{
			this.OnMovementComplete?.Invoke();
		}
	}
}
