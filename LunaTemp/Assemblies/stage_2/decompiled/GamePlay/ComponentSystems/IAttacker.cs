using System;
using GamePlay.Entities;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public interface IAttacker : IComponent
	{
		EntityType EntityType { get; }

		Vector2 Size { get; }

		int Damage { get; }

		uint TargetMask { get; }

		Vector3 Position { get; }

		event Action<IHitable> OnAttackComplete;

		void OnAttackSucceed(IHitable target);

		void Setup(int damage);
	}
}
