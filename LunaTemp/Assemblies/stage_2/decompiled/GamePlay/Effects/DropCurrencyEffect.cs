using GamePlay.CollisionSystems;
using GamePlay.ComponentSystems;
using Pools;
using UnityEngine;

namespace GamePlay.Effects
{
	public class DropCurrencyEffect : MonoBehaviour, IComponent
	{
		[Header("References")]
		[SerializeField]
		private CurrencyDropItem currencyDropItemPrefab;

		[Header("Spawn Settings")]
		[SerializeField]
		private int minCurrencyItems = 1;

		[SerializeField]
		private int maxCurrencyItems = 1;

		public Vector2 CurrencyValue;

		[Header("Physics Settings")]
		[SerializeField]
		private float explosionForce = 5f;

		[SerializeField]
		private float upwardForce = 3f;

		[Header("Spawn Area Settings")]
		[SerializeField]
		private float spawnRadius = 1f;

		[SerializeField]
		private bool flyUp = true;

		public Transform Transform => base.transform;

		public void SpawnCurrency(Vector3 center, int count)
		{
			if (currencyDropItemPrefab == null)
			{
				Debug.LogWarning("DropCurrencyEffect: currencyDropItemPrefab is null!");
				return;
			}
			float totalValue = Random.Range(CurrencyValue.x, CurrencyValue.y);
			float valuePerItem = ((count > 0) ? (totalValue / (float)count) : 0f);
			for (int i = 0; i < count; i++)
			{
				SpawnCurrencyItem(center, valuePerItem);
			}
		}

		public void SpawnCurrencyAt(Vector3 position, float value)
		{
			if (currencyDropItemPrefab == null)
			{
				Debug.LogWarning("DropCurrencyEffect: currencyDropItemPrefab is null!");
			}
			else
			{
				SpawnCurrencyItem(position, value, false);
			}
		}

		public void SpawnCurrency(Vector3 center)
		{
			int count = Random.Range(minCurrencyItems, maxCurrencyItems + 1);
			SpawnCurrency(center, 3);
		}

		private void SpawnCurrencyItem(Vector3 center, float value, bool useRandomPosition = true)
		{
			base.transform.localScale = Vector3.one;
			Vector3 randomPos = (useRandomPosition ? GetRandomPositionInRadius(center) : center);
			CurrencyDropItem itemObj = currencyDropItemPrefab.Spawn();
			itemObj.Initialize();
			CollisionSystem.Register(itemObj.Pack.Hitable, itemObj.transform);
			itemObj.transform.SetPositionAndRotation(randomPos, Random.rotation);
			itemObj.gameObject.SetActive(true);
			Vector3 direction = (randomPos - center).normalized;
			if (direction == Vector3.zero)
			{
				direction = Random.onUnitSphere;
			}
			Vector3 velocity = direction * explosionForce;
			velocity.y += upwardForce;
			itemObj.Initialize(velocity, value, flyUp);
		}

		private Vector3 GetRandomPositionInRadius(Vector3 center)
		{
			Vector3 randomPoint = Random.insideUnitSphere * spawnRadius;
			Vector3 result = center + randomPoint;
			result.y = Mathf.Max(result.y, 2f);
			return result;
		}

		public void SpawnItem()
		{
			SpawnCurrency(base.transform.position);
		}

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}
	}
}
