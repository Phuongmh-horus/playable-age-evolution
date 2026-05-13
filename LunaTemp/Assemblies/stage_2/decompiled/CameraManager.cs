using UnityEngine;
using UnityEngine.Events;

public class CameraManager : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private CameraFollow cameraFollow;

	[Header("Auto Transition Settings")]
	[SerializeField]
	private bool autoTransitionAfterPreview = true;

	[SerializeField]
	private CameraFollow.CameraStateName stateAfterTrackPreview = CameraFollow.CameraStateName.Waiting;

	[Header("Events")]
	public UnityEvent<CameraFollow.CameraStateName> OnCameraStateChanged;

	public UnityEvent OnTrackPreviewComplete;

	private Transform _pendingPlayerTransform;

	private static CameraManager instance;

	public static CameraManager Instance => instance;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
		else if (instance != this)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		if (cameraFollow == null)
		{
			cameraFollow = CameraFollow.Instance;
		}
		if (cameraFollow == null)
		{
			Debug.LogWarning("[CameraManager] CameraFollow is NULL. Assign via Inspector for best performance.");
		}
		if (cameraFollow != null && _pendingPlayerTransform != null)
		{
			cameraFollow.SetPlayerTransform(_pendingPlayerTransform);
			_pendingPlayerTransform = null;
		}
	}

	private void Update()
	{
		CheckTrackPreviewCompletion();
	}

	public void StartTrackPreview(CameraFollow.TransitionMode mode = CameraFollow.TransitionMode.Smooth)
	{
		SetCameraStateByName(CameraFollow.CameraStateName.TrackPreview, mode);
	}

	public void ShowWaitingView(CameraFollow.TransitionMode mode = CameraFollow.TransitionMode.Smooth)
	{
		SetCameraStateByName(CameraFollow.CameraStateName.Waiting, mode);
	}

	public void StartFollowingPlayer(CameraFollow.TransitionMode mode = CameraFollow.TransitionMode.Smooth)
	{
		SetCameraStateByName(CameraFollow.CameraStateName.FollowPlayer, mode);
	}

	public void ShowFinishPreview(CameraFollow.TransitionMode mode = CameraFollow.TransitionMode.Smooth)
	{
		SetCameraStateByName(CameraFollow.CameraStateName.Finish, mode);
	}

	public void SetCameraStateByName(CameraFollow.CameraStateName stateName, CameraFollow.TransitionMode mode = CameraFollow.TransitionMode.Smooth)
	{
		if (cameraFollow != null)
		{
			cameraFollow.SetStateByName(stateName, mode);
			OnCameraStateChanged?.Invoke(stateName);
		}
	}

	public void SetCustomCameraState(CameraState state, CameraFollow.TransitionMode mode = CameraFollow.TransitionMode.Smooth)
	{
		if (cameraFollow != null && state != null)
		{
			cameraFollow.SetCameraState(state, mode);
			CameraFollow.CameraStateName? stateName = cameraFollow.GetCurrentStateName();
			if (stateName.HasValue)
			{
				OnCameraStateChanged?.Invoke(stateName.Value);
			}
		}
	}

	public void SetPlayerTransform(Transform playerTransform)
	{
		if (cameraFollow != null)
		{
			cameraFollow.SetPlayerTransform(playerTransform);
		}
		else
		{
			_pendingPlayerTransform = playerTransform;
		}
	}

	public void SetTransitionDuration(float duration)
	{
		if (cameraFollow != null)
		{
			cameraFollow.SetTransitionDuration(duration);
		}
	}

	public CameraFollow.CameraStateName? GetCurrentStateName()
	{
		return (cameraFollow != null) ? cameraFollow.GetCurrentStateName() : null;
	}

	public CameraState GetCurrentCameraState()
	{
		return (cameraFollow != null) ? cameraFollow.GetCurrentState() : null;
	}

	public bool IsCameraTransitioning()
	{
		return cameraFollow != null && cameraFollow.IsTransitioning();
	}

	public CameraFollow GetCameraFollow()
	{
		return cameraFollow;
	}

	public bool HasState(CameraFollow.CameraStateName stateName)
	{
		return cameraFollow != null && cameraFollow.HasState(stateName);
	}

	private void CheckTrackPreviewCompletion()
	{
		if (autoTransitionAfterPreview && !(cameraFollow == null) && cameraFollow.IsStateComplete() && !cameraFollow.IsTransitioning())
		{
			OnTrackPreviewComplete?.Invoke();
			SetCameraStateByName(stateAfterTrackPreview);
			autoTransitionAfterPreview = false;
		}
	}

	public void EnableAutoTransitionAfterPreview(CameraFollow.CameraStateName targetStateName)
	{
		autoTransitionAfterPreview = true;
		stateAfterTrackPreview = targetStateName;
	}

	public void OnGameStart()
	{
		StartFollowingPlayer();
	}

	public void OnGamePause()
	{
	}

	public void OnGameResume()
	{
	}

	public void OnGameEnd()
	{
		ShowFinishPreview();
	}

	public void OnGameRestart()
	{
		ShowWaitingView(CameraFollow.TransitionMode.Instant);
	}
}
