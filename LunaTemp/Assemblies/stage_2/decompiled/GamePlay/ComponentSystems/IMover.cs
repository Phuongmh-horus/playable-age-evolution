using System;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public interface IMover : IComponent
	{
		float Duration { get; }

		Vector3 MoveDirection { get; }

		float MaxDistance { get; }

		event Action OnMovementComplete;

		void OnMovementFinished();
	}
}
