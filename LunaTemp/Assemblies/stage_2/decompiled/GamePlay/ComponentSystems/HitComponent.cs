using System;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public class HitComponent : BaseComponent, IHitable, IComponent
	{
		[Header("Collision Settings")]
		public ShapeType shapeType = ShapeType.Sphere;

		public Vector3 colliderSize = new Vector3(1f, 1f, 1f);

		[SerializeField]
		private bool isActive = true;

		[Header("Caster (Optional)")]
		[SerializeField]
		private bool isCustomCaster;

		[SerializeField]
		private Transform hitTransform;

		public bool IsActive => isActive;

		public Vector3 Position
		{
			get
			{
				if (isCustomCaster && hitTransform != null)
				{
					return hitTransform.position;
				}
				return base.CachePosition;
			}
		}

		public event Action<IAttacker> OnHitComplete = delegate
		{
		};

		public override void Initialize()
		{
			base.Initialize();
			isActive = true;
		}

		public override void Dispose()
		{
			base.Dispose();
			isActive = false;
		}

		public void OnHit(IAttacker source)
		{
			this.OnHitComplete?.Invoke(source);
		}

		public ColliderData GetColliderData()
		{
			uint bits = (uint)(1 << (int)(ushort)base.EntityType);
			Vector3 worldScale = base.transform.lossyScale;
			Quaternion rot = base.transform.rotation;
			Vector3 localHalfExtents = Vector3.zero;
			ColliderData result;
			if (shapeType == ShapeType.Sphere)
			{
				float r2 = colliderSize.x * Mathf.Abs(worldScale.x) * 0.5f;
				localHalfExtents = new Vector3(r2, r2, r2);
				float centerOffsetY = colliderSize.y * Mathf.Abs(worldScale.y);
				result = default(ColliderData);
				result.Type = ShapeType.Sphere;
				result.Size = new Vector3(r2, centerOffsetY, r2);
				result.Offset = colliderSize.x;
				result.CategoryBits = bits;
				return result;
			}
			if (shapeType == ShapeType.Cylinder)
			{
				float r = colliderSize.x * Mathf.Abs(worldScale.x) * 0.5f;
				float h = colliderSize.y * Mathf.Abs(worldScale.y) * 0.5f;
				localHalfExtents = new Vector3(r, h, r);
				result = default(ColliderData);
				result.Type = ShapeType.Cylinder;
				result.Size = new Vector3(r, h, r);
				result.Offset = colliderSize.x;
				result.CategoryBits = bits;
				return result;
			}
			localHalfExtents = new Vector3(colliderSize.x * Mathf.Abs(worldScale.x) * 0.5f, colliderSize.y * Mathf.Abs(worldScale.y) * 0.5f, colliderSize.z * Mathf.Abs(worldScale.z) * 0.5f);
			Matrix4x4 i = Matrix4x4.Rotate(rot);
			Vector3 worldHalfExtents = new Vector3(Mathf.Abs(i.m00 * localHalfExtents.x) + Mathf.Abs(i.m01 * localHalfExtents.y) + Mathf.Abs(i.m02 * localHalfExtents.z), Mathf.Abs(i.m10 * localHalfExtents.x) + Mathf.Abs(i.m11 * localHalfExtents.y) + Mathf.Abs(i.m12 * localHalfExtents.z), Mathf.Abs(i.m20 * localHalfExtents.x) + Mathf.Abs(i.m21 * localHalfExtents.y) + Mathf.Abs(i.m22 * localHalfExtents.z));
			result = default(ColliderData);
			result.Type = ShapeType.Box;
			result.Size = worldHalfExtents;
			result.Offset = colliderSize.z;
			result.CategoryBits = bits;
			return result;
		}
	}
}
