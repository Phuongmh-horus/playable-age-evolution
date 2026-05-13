using UnityEngine;

public class ReturnToMyPool : MonoBehaviour
{
	public MyPool pool;

	[HideInInspector]
	public bool isInPool;

	public void OnDisable()
	{
		if (pool != null)
		{
			pool.AddToPool(base.gameObject);
		}
	}
}
