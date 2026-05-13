using System.Collections.Generic;
using UnityEngine;

public class MyPool
{
	private Stack<GameObject> stack = new Stack<GameObject>();

	private readonly GameObject baseObj;

	private readonly Transform poolRoot;

	private GameObject tmp;

	private ReturnToMyPool returnPool;

	private readonly int _maxInactiveCount;

	public MyPool(GameObject baseObj, int maxInactiveCount, Transform rootParent)
	{
		this.baseObj = baseObj;
		_maxInactiveCount = Mathf.Max(1, maxInactiveCount);
		poolRoot = CreateOrGetPoolRoot(baseObj, rootParent);
	}

	public GameObject Get()
	{
		while (stack.Count > 0)
		{
			tmp = stack.Pop();
			if (tmp != null)
			{
				returnPool = tmp.GetComponent<ReturnToMyPool>();
				if (returnPool != null)
				{
					returnPool.isInPool = false;
				}
				tmp.SetActive(true);
				return tmp;
			}
			Debug.LogWarning("game object with key " + baseObj.name + " has been destroyed!");
		}
		tmp = Object.Instantiate(baseObj);
		returnPool = tmp.AddComponent<ReturnToMyPool>();
		returnPool.pool = this;
		returnPool.isInPool = false;
		if (poolRoot != null)
		{
			tmp.transform.SetParent(poolRoot, false);
		}
		return tmp;
	}

	public void AddToPool(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		ReturnToMyPool tracker = obj.GetComponent<ReturnToMyPool>();
		if (tracker != null)
		{
			if (tracker.isInPool)
			{
				return;
			}
			tracker.isInPool = true;
		}
		stack.Push(obj);
	}

	private static Transform CreateOrGetPoolRoot(GameObject prefab, Transform rootParent)
	{
		if (prefab == null || rootParent == null)
		{
			return rootParent;
		}
		string poolName = "[Pool]_" + prefab.name;
		Transform existing = rootParent.Find(poolName);
		if (existing != null)
		{
			return existing;
		}
		Transform root = new GameObject(poolName).transform;
		root.SetParent(rootParent, false);
		return root;
	}
}
