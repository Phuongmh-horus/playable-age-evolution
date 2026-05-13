using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
	private static PoolManager _instance;

	private Dictionary<GameObject, MyPool> dicPools = new Dictionary<GameObject, MyPool>();

	private GameObject tmp;

	private const int HardMaxInactivePerPrefab = 96;

	[SerializeField]
	[Min(1f)]
	private int maxInactivePerPrefab = 96;

	public static PoolManager Instance => _instance;

	private void Awake()
	{
		if (_instance != null)
		{
			Object.DestroyImmediate(base.gameObject);
		}
		else
		{
			_instance = this;
			Object.DontDestroyOnLoad(base.gameObject);
		}
		maxInactivePerPrefab = Mathf.Clamp(maxInactivePerPrefab, 1, 96);
	}

	public GameObject Get(GameObject obj)
	{
		if (!dicPools.ContainsKey(obj))
		{
			dicPools.Add(obj, new MyPool(obj, maxInactivePerPrefab, base.transform));
		}
		return dicPools[obj].Get();
	}

	public GameObject Get(GameObject obj, Vector3 position)
	{
		tmp = Get(obj);
		tmp.transform.position = position;
		return tmp;
	}

	public T Get<T>(T obj) where T : Component
	{
		tmp = Get(obj.gameObject);
		if (tmp == null)
		{
			return null;
		}
		return tmp.GetComponent<T>();
	}

	public T Get<T>(GameObject obj, Vector3 position) where T : Component
	{
		tmp = Get(obj);
		if (tmp == null)
		{
			return null;
		}
		tmp.transform.position = position;
		return tmp.GetComponent<T>();
	}
}
