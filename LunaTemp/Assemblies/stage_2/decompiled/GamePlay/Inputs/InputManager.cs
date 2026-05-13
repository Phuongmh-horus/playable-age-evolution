using UnityEngine;

namespace GamePlay.Inputs
{
	[DisallowMultipleComponent]
	public class InputManager : MonoBehaviour
	{
		[Header("Settings")]
		[Tooltip("Độ nhạy khi vuốt. Giá trị càng lớn, nhân vật di chuyển càng nhanh.")]
		public float sensitivity = 1f;

		private float _lastFrameX;

		private float _moveFactorX;

		public static InputManager Instance { get; private set; }

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Object.Destroy(base.gameObject);
			}
			else
			{
				Instance = this;
			}
		}

		private void OnDestroy()
		{
			if (Instance == this)
			{
				Instance = null;
			}
		}

		private void Update()
		{
			if (!GameplayManager.IsGameStarted)
			{
				_moveFactorX = 0f;
			}
			else
			{
				HandleInput();
			}
		}

		private void HandleInput()
		{
			if (Time.timeScale == 0f)
			{
				_moveFactorX = 0f;
				_lastFrameX = Input.mousePosition.x;
				return;
			}
			_moveFactorX = 0f;
			if (Input.GetMouseButtonDown(0))
			{
				_lastFrameX = Input.mousePosition.x;
			}
			else if (Input.GetMouseButton(0))
			{
				float currentX = Input.mousePosition.x;
				float pixelDelta = currentX - _lastFrameX;
				_moveFactorX = pixelDelta / Mathf.Max(1f, Screen.width) * sensitivity * 100f;
				_lastFrameX = currentX;
			}
			else if (Input.GetMouseButtonUp(0))
			{
				_moveFactorX = 0f;
			}
		}

		public float GetMoveDelta()
		{
			return _moveFactorX;
		}
	}
}
