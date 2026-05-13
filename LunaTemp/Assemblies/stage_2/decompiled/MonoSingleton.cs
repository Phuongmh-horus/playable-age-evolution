using UnityEngine;

public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T _instance;

	private static bool _isQuitting;

	public static Transform CachedTransform => ((Object)Instance != (Object)null) ? Instance.transform : null;

	public static GameObject CachedGameObject => ((Object)Instance != (Object)null) ? Instance.gameObject : null;

	public static Vector3 Position => (CachedTransform != null) ? CachedTransform.position : Vector3.zero;

	public static Quaternion Rotation => (CachedTransform != null) ? CachedTransform.rotation : Quaternion.identity;

	public static T Instance
	{
		get
		{
			if ((Object)_instance != (Object)null)
			{
				return _instance;
			}
			if (_isQuitting)
			{
				return null;
			}
			if (!Application.isPlaying)
			{
				return null;
			}
			GameObject go = new GameObject(typeof(T).Name + "(Singleton)");
			_instance = go.AddComponent<T>();
			return _instance;
		}
	}

	protected virtual void Awake()
	{
		if ((Object)_instance != (Object)null && _instance != this)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			_instance = this as T;
		}
	}

	protected virtual void OnApplicationQuit()
	{
		_isQuitting = true;
		_instance = null;
	}
}
