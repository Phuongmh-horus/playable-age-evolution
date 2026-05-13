using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class CameraFollow : MonoBehaviour
{
	[Serializable]
	public enum CameraStateName
	{
		TrackPreview,
		Waiting,
		FollowPlayer,
		Finish,
		FollowPlayerBeforeWin,
		LoseState
	}

	[Serializable]
	public enum TransitionMode
	{
		Instant,
		Smooth
	}

	[SerializeField]
	private Camera mainCamera;

	[Header("Transition Settings")]
	[SerializeField]
	private TransitionMode transitionMode = TransitionMode.Smooth;

	[SerializeField]
	private float transitionDuration = 1f;

	[Header("Camera States")]
	[SerializeField]
	private List<CameraState> cameraStates = new List<CameraState>();

	[Header("Runtime")]
	[SerializeField]
	private CameraStateName defaultStateName = CameraStateName.Waiting;

	[SerializeField]
	private CameraState currentState;

	private bool isTransitioning = false;

	private CameraState previousState;

	private Dictionary<CameraStateName, CameraState> cameraStatesCache = new Dictionary<CameraStateName, CameraState>();

	private float transitionElapsedTime = 0f;

	private Vector3 transitionStartPosition;

	private Quaternion transitionStartRotation;

	private float transitionStartFOV;

	private Vector3 _cachedCapacityBarWorldPos;

	private int _capacityBarWorldPosFrame = -1;

	[Header("Capacity Bar Target")]
	[SerializeField]
	private float capacityBarPlaneY = 0f;

	[Header("Track Preview Path (Scene References)")]
	[SerializeField]
	private Transform trackPreviewStartPoint;

	[SerializeField]
	private Transform trackPreviewEndPoint;

	public static CameraFollow Instance { get; private set; }

	private void Reset()
	{
		if (!mainCamera)
		{
			Debug.LogWarning("[CameraFollow] Missing mainCamera on " + base.name + ". Assign in Inspector.");
		}
	}

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		if (!mainCamera)
		{
			Debug.LogError("[CameraFollow] Missing mainCamera on " + base.name + ". Assign in Inspector.");
			base.enabled = false;
		}
		else
		{
			RebuildCameraStatesCache();
		}
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	private void Start()
	{
		InjectTrackPreviewPoints();
		if (currentState == null || currentState.CameraStateName == CameraStateName.Waiting)
		{
			CameraState followState = GetStateByName(CameraStateName.FollowPlayer);
			if (followState != null)
			{
				currentState = followState;
				defaultStateName = CameraStateName.FollowPlayer;
			}
		}
		if (currentState != null)
		{
			SetCameraState(currentState, TransitionMode.Instant);
			return;
		}
		CameraState defaultState = GetStateByName(defaultStateName);
		if (defaultState != null)
		{
			SetCameraState(defaultState, TransitionMode.Instant);
		}
	}

	private void InjectTrackPreviewPoints()
	{
		if (trackPreviewStartPoint == null || trackPreviewEndPoint == null)
		{
			return;
		}
		for (int i = 0; i < cameraStates.Count; i++)
		{
			CameraState state = cameraStates[i];
			if (state is TrackPreviewCameraState trackState)
			{
				if (trackState.startPoint == null)
				{
					trackState.startPoint = trackPreviewStartPoint;
				}
				if (trackState.endPoint == null)
				{
					trackState.endPoint = trackPreviewEndPoint;
				}
			}
		}
	}

	private void RebuildCameraStatesCache()
	{
		cameraStatesCache.Clear();
		for (int i = 0; i < cameraStates.Count; i++)
		{
			CameraState state = cameraStates[i];
			if (!(state == null) && !cameraStatesCache.ContainsKey(state.CameraStateName))
			{
				cameraStatesCache[state.CameraStateName] = state;
			}
		}
	}

	private void LateUpdate()
	{
		if (currentState == null || mainCamera == null)
		{
			return;
		}
		if (isTransitioning)
		{
			transitionElapsedTime += Time.deltaTime;
			float t = Mathf.Clamp01(transitionElapsedTime / Mathf.Max(0.0001f, transitionDuration));
			float easedT = 1f - Mathf.Pow(1f - t, 4f);
			Vector3 targetPosition = currentState.GetTargetPosition(this);
			Quaternion targetRotation = currentState.GetTargetRotation(this);
			float targetFOV = currentState.GetTargetFOV();
			mainCamera.transform.position = Vector3.Lerp(transitionStartPosition, targetPosition, easedT);
			mainCamera.transform.rotation = Quaternion.Slerp(transitionStartRotation, targetRotation, easedT);
			mainCamera.fieldOfView = Mathf.Lerp(transitionStartFOV, targetFOV, easedT);
			if (t >= 1f)
			{
				isTransitioning = false;
				transitionElapsedTime = 0f;
			}
		}
		else
		{
			currentState.OnUpdate(this);
			mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, currentState.GetTargetFOV(), Time.deltaTime * 5f);
		}
	}

	public void SetCameraState(CameraState newState, TransitionMode mode = TransitionMode.Smooth)
	{
		if (newState == null)
		{
			Debug.LogWarning("Attempting to set null camera state!");
		}
		else
		{
			if (currentState == newState && !isTransitioning)
			{
				return;
			}
			previousState = currentState;
			previousState?.OnExit(this);
			currentState = newState;
			transitionMode = mode;
			if (!(mainCamera == null))
			{
				if (mode == TransitionMode.Instant)
				{
					isTransitioning = false;
					currentState.OnEnter(this, mode);
					ApplyTargetTransform();
				}
				else
				{
					StartSmoothTransition(newState);
				}
			}
		}
	}

	private void ApplyTargetTransform()
	{
		if (!(currentState == null) && !(mainCamera == null))
		{
			mainCamera.transform.position = currentState.GetTargetPosition(this);
			mainCamera.transform.rotation = currentState.GetTargetRotation(this);
			mainCamera.fieldOfView = currentState.GetTargetFOV();
		}
	}

	private void StartSmoothTransition(CameraState targetState)
	{
		if (mainCamera == null)
		{
			isTransitioning = false;
			targetState.OnEnter(this, TransitionMode.Instant);
			return;
		}
		transitionStartPosition = mainCamera.transform.position;
		transitionStartRotation = mainCamera.transform.rotation;
		transitionStartFOV = mainCamera.fieldOfView;
		transitionElapsedTime = 0f;
		isTransitioning = true;
		targetState.OnEnter(this, transitionMode);
	}

	public void SetTransitionMode(TransitionMode mode)
	{
		transitionMode = mode;
	}

	public void SetTransitionDuration(float duration)
	{
		transitionDuration = Mathf.Max(0.1f, duration);
	}

	public CameraState GetCurrentState()
	{
		return currentState;
	}

	public CameraStateName? GetCurrentStateName()
	{
		if (currentState == null)
		{
			return null;
		}
		return currentState.CameraStateName;
	}

	public bool IsTransitioning()
	{
		return isTransitioning;
	}

	public Camera GetCamera()
	{
		return mainCamera;
	}

	public void SetPlayerTransform(Transform player)
	{
		bool foundFollowState = false;
		for (int i = 0; i < cameraStates.Count; i++)
		{
			if (cameraStates[i] is FollowPlayerCameraState followState)
			{
				followState.SetPlayerTransform(player);
				foundFollowState = true;
			}
		}
		if (!foundFollowState)
		{
			Debug.LogWarning("[CameraFollow] No FollowPlayerCameraState found in list!");
		}
		if (currentState is FollowPlayerCameraState && !isTransitioning)
		{
			Camera cam = mainCamera;
			if (cam != null)
			{
				cam.transform.position = currentState.GetTargetPosition(this);
				cam.transform.rotation = currentState.GetTargetRotation(this);
				cam.fieldOfView = currentState.GetTargetFOV();
			}
		}
	}

	public Vector3 GetCapacityBarWorldPosition()
	{
		if (_capacityBarWorldPosFrame == Time.frameCount)
		{
			return _cachedCapacityBarWorldPos;
		}
		_capacityBarWorldPosFrame = Time.frameCount;
		Camera cam = mainCamera;
		if (cam == null)
		{
			_cachedCapacityBarWorldPos = base.transform.position + base.transform.forward * 5f;
			return _cachedCapacityBarWorldPos;
		}
		Vector3 screenPos = Vector3.zero;
		bool hasUI = GameEventBus.GetCapacityBarPosition != null;
		if (hasUI)
		{
			screenPos = GameEventBus.GetCapacityBarPosition();
			if (screenPos == Vector3.zero)
			{
				hasUI = false;
			}
		}
		if (!hasUI)
		{
			screenPos = new Vector3((float)Screen.width * 0.1f, (float)Screen.height * 0.5f, 0f);
		}
		float distance = 10f;
		if (MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.Turnable != null)
		{
			distance = new Plane(cam.transform.forward, cam.transform.position).GetDistanceToPoint(MonoSingleton<GameplayManager>.Instance.Turnable.Transform.position);
			distance = Mathf.Abs(distance);
		}
		screenPos.z = Mathf.Max(5f, distance);
		_cachedCapacityBarWorldPos = cam.ScreenToWorldPoint(screenPos);
		return _cachedCapacityBarWorldPos;
	}

	public CameraState GetStateByName(CameraStateName stateName)
	{
		if (cameraStatesCache.Count == 0)
		{
			RebuildCameraStatesCache();
		}
		if (cameraStatesCache.TryGetValue(stateName, out var state))
		{
			return state;
		}
		Debug.LogWarning($"Camera state '{stateName}' not found!");
		return null;
	}

	public void SetStateByName(CameraStateName stateName, TransitionMode mode = TransitionMode.Smooth)
	{
		CameraState state = GetStateByName(stateName);
		if (state != null)
		{
			SetCameraState(state, mode);
		}
	}

	public bool HasState(CameraStateName stateName)
	{
		if (cameraStatesCache.Count == 0)
		{
			RebuildCameraStatesCache();
		}
		return cameraStatesCache.ContainsKey(stateName);
	}

	public List<CameraStateName> GetAllStateNames()
	{
		if (cameraStatesCache.Count == 0)
		{
			RebuildCameraStatesCache();
		}
		return new List<CameraStateName>(cameraStatesCache.Keys);
	}

	public void AddState(CameraState state)
	{
		if (state == null)
		{
			Debug.LogWarning("Cannot add null camera state!");
			return;
		}
		if (HasState(state.CameraStateName))
		{
			Debug.LogWarning($"Camera state '{state.CameraStateName}' already exists!");
			return;
		}
		cameraStates.Add(state);
		cameraStatesCache[state.CameraStateName] = state;
	}

	public void RemoveState(CameraStateName stateName)
	{
		for (int i = cameraStates.Count - 1; i >= 0; i--)
		{
			if (cameraStates[i] != null && cameraStates[i].CameraStateName == stateName)
			{
				cameraStates.RemoveAt(i);
				break;
			}
		}
		if (cameraStatesCache.ContainsKey(stateName))
		{
			cameraStatesCache.Remove(stateName);
		}
	}

	public bool IsCurrentStateOfType<T>() where T : CameraState
	{
		return currentState is T;
	}

	public bool IsStateComplete()
	{
		if (currentState is TrackPreviewCameraState previewState)
		{
			return previewState.IsComplete();
		}
		return false;
	}
}
