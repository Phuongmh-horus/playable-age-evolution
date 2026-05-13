using GamePlay.Entities;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public abstract class BaseComponent : MonoBehaviour, IComponent
	{
		[SerializeField]
		[HideInInspector]
		public Transform CacheTransform;

		[SerializeField]
		[HideInInspector]
		protected PoolEntity poolEntity;

		public Vector3 CachePosition => (CacheTransform != null) ? CacheTransform.position : base.transform.position;

		public Quaternion CacheRotation => (CacheTransform != null) ? CacheTransform.rotation : base.transform.rotation;

		public EntityType EntityType => (poolEntity != null) ? poolEntity.EntityType : EntityType.None;

		public Transform Transform => base.transform;

		protected virtual void Awake()
		{
			if (CacheTransform == null)
			{
				CacheTransform = base.transform;
			}
			if (poolEntity == null)
			{
				poolEntity = GetComponentInParent<PoolEntity>();
			}
		}

		public virtual void Initialize()
		{
		}

		public virtual void Dispose()
		{
		}
	}
}
