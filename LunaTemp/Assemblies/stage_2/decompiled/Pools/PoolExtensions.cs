using System.Collections;
using UnityEngine;

namespace Pools
{
	public static class PoolExtensions
	{
		public static T Spawn<T>(this T prefab, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), Transform parent = null) where T : MonoBehaviour, IPoolable
		{
			return PoolSystem.Spawn(prefab, position, rotation, parent);
		}

		public static T Spawn<T>(this T prefab, Transform parent) where T : MonoBehaviour, IPoolable
		{
			return PoolSystem.Spawn(prefab, parent);
		}

		public static void Despawn<T>(this T instance) where T : MonoBehaviour, IPoolable
		{
			if (!((Object)instance == (Object)null))
			{
				PoolSystem.Despawn(instance);
			}
		}

		public static void Despawn<T>(this T instance, float delay) where T : MonoBehaviour, IPoolable
		{
			if (!((Object)instance == (Object)null))
			{
				if (delay <= 0f)
				{
					PoolSystem.Despawn(instance);
				}
				else if (instance.gameObject.activeInHierarchy)
				{
					instance.StartCoroutine(DespawnDelayed(instance, delay));
				}
			}
		}

		private static IEnumerator DespawnDelayed<T>(T instance, float delay) where T : MonoBehaviour, IPoolable
		{
			yield return new WaitForSeconds(delay);
			if ((Object)instance != (Object)null)
			{
				PoolSystem.Despawn(instance);
			}
		}
	}
}
