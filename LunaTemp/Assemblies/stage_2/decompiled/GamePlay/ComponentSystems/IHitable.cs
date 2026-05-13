using System;
using GamePlay.Entities;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public interface IHitable : IComponent
	{
		bool IsActive { get; }

		Vector3 Position { get; }

		EntityType EntityType { get; }

		event Action<IAttacker> OnHitComplete;

		ColliderData GetColliderData();

		void OnHit(IAttacker source);
	}
}
