using System;
using UnityEngine;

namespace GamePlay.Entities
{
	public class PoolEntity : MonoBehaviour, IPoolable
	{
		[SerializeField]
		protected Transform _transform;

		[SerializeField]
		protected EntityType _entityType;

		public EntityType EntityType => _entityType;

		public Transform Transform => (_transform != null) ? _transform : base.transform;

		protected virtual void Awake()
		{
			if (_transform == null)
			{
				_transform = base.transform;
			}
		}

		public virtual void New()
		{
		}

		public virtual void Free()
		{
		}

		public void Despawn()
		{
			PoolSystem.Despawn(this);
		}

		[Obsolete("Use New() instead.")]
		public void OnSpawn()
		{
			New();
		}

		[Obsolete("Use Free() instead.")]
		public void OnDespawn()
		{
			Free();
		}
	}
}
