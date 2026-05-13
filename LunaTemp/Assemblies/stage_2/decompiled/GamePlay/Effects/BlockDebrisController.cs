using System;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace GamePlay.Effects
{
	public class BlockDebrisController : MonoBehaviour
	{
		[Header("References")]
		[SerializeField]
		private HitComponent hitComponent;

		[SerializeField]
		private DebrisBlock debrisPrefab;

		[Header("Spawn Settings")]
		[SerializeField]
		private int minBlocks = 10;

		[SerializeField]
		private int maxBlocks = 20;

		[Header("Physics Settings")]
		[SerializeField]
		private float explosionForce = 5f;

		[SerializeField]
		private float upwardForce = 3f;

		[SerializeField]
		private float lifetime = 2f;

		[Header("Block Settings")]
		[SerializeField]
		private Vector2 blockScaleRange = new Vector2(0.1f, 0.3f);

		public Color BaseColor;

		public void TriggerDebrisEffect()
		{
			if (hitComponent == null || debrisPrefab == null)
			{
				Debug.LogWarning("BlockDebrisController: Missing references!");
				return;
			}
			Vector3 center = hitComponent.Position;
			int blockCount = UnityEngine.Random.Range(minBlocks, maxBlocks + 1);
			for (int i = 0; i < blockCount; i++)
			{
				SpawnDebrisBlock(center);
			}
		}

		private void SpawnDebrisBlock(Vector3 center)
		{
			Vector3 randomPos = GetRandomPositionInShape(center);
			DebrisBlock blockObj = PoolManager.Instance.Get(debrisPrefab);
			blockObj.transform.SetParent(PoolManager.Instance.transform);
			blockObj.transform.SetPositionAndRotation(randomPos, UnityEngine.Random.rotation);
			blockObj.gameObject.SetActive(true);
			float scale = UnityEngine.Random.Range(blockScaleRange.x, blockScaleRange.y);
			blockObj.transform.localScale = Vector3.one * scale;
			Vector3 direction = (randomPos - center).normalized;
			if (direction == Vector3.zero)
			{
				direction = UnityEngine.Random.onUnitSphere;
			}
			Vector3 velocity = direction * explosionForce;
			velocity.y += upwardForce;
			blockObj.SetColor(BaseColor);
			blockObj.Initialize(velocity, lifetime);
		}

		private Vector3 GetRandomPositionInShape(Vector3 center)
		{
			ShapeType shapeType = hitComponent.shapeType;
			Vector3 colliderSize = hitComponent.colliderSize;
			switch (shapeType)
			{
			case ShapeType.Sphere:
				return GetRandomPositionInSphere(center, colliderSize);
			case ShapeType.Box:
				return GetRandomPositionInBox(center, colliderSize);
			case ShapeType.Cylinder:
				return GetRandomPositionInCylinder(center, colliderSize);
			default:
				return center;
			}
		}

		private Vector3 GetRandomPositionInSphere(Vector3 center, Vector3 size)
		{
			float radius = size.x * 0.5f;
			Vector3 sphereCenter = center + new Vector3(0f, size.y, 0f);
			Vector3 randomPoint = UnityEngine.Random.insideUnitSphere * radius;
			return sphereCenter + randomPoint;
		}

		private Vector3 GetRandomPositionInBox(Vector3 center, Vector3 size)
		{
			Vector3 boxCenter = center + new Vector3(0f, size.y, 0f);
			Vector3 randomPoint = new Vector3(UnityEngine.Random.Range(0f - size.x, size.x), UnityEngine.Random.Range(0f - size.y, size.y), UnityEngine.Random.Range(0f - size.z, size.z));
			return boxCenter + randomPoint;
		}

		private Vector3 GetRandomPositionInCylinder(Vector3 center, Vector3 size)
		{
			float radius = size.x;
			float halfHeight = size.y;
			Vector3 cylinderCenter = center + new Vector3(0f, halfHeight, 0f);
			float angle = UnityEngine.Random.Range(0f, 3.14159265f * 2f);
			float r = Mathf.Sqrt(UnityEngine.Random.Range(0f, 1f)) * radius;
			float x = r * Mathf.Cos(angle);
			float z = r * Mathf.Sin(angle);
			float y = UnityEngine.Random.Range(0f - halfHeight, halfHeight);
			return cylinderCenter + new Vector3(x, y, z);
		}
	}
}
