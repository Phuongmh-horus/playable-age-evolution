using UnityEngine;

[CreateAssetMenu(fileName = "TrackPreviewState", menuName = "Camera/Track Preview State")]
public class TrackPreviewCameraState : CameraState
{
	[Header("Track Preview Path")]
	public Transform startPoint;

	public Transform endPoint;

	public float previewSpeed = 0.2f;

	public AnimationCurve previewCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Header("Camera Settings")]
	public Vector3 offsetFromPath = new Vector3(0f, 5f, -3f);

	[Header("Rotation Offset")]
	public bool useRotationOffset = false;

	public Vector3 rotationOffset = Vector3.zero;

	[Header("FOV Settings")]
	public bool useFOVTransition = false;

	public float fovStart = 60f;

	public float fovEnd = 60f;

	public AnimationCurve fovCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[HideInInspector]
	public float progress = 0f;

	[HideInInspector]
	public bool isRunning = false;

	[HideInInspector]
	private float originalFOV = 60f;

	[Space]
	public float OffsetBegin = 100f;

	public float OffsetEnd = 100f;

	[Header("Waypoints")]
	[Tooltip("Các điểm trung gian trên đường path. Camera sẽ đi qua các điểm này với position, rotation và FOV riêng")]
	public TrackPreviewWaypoint[] waypoints = new TrackPreviewWaypoint[0];

	public float PreviewDuration => 1f / Mathf.Max(previewSpeed, 0.001f);

	private void OnValidate()
	{
		CameraStateName = CameraFollow.CameraStateName.TrackPreview;
	}

	public override void OnEnter(CameraFollow cameraFollow, CameraFollow.TransitionMode transitionMode)
	{
		if (startPoint == null || endPoint == null)
		{
			Debug.LogWarning($"[{CameraStateName}] Track preview points not set!");
			return;
		}
		isRunning = true;
		progress = 0f;
		Camera camera = cameraFollow.GetCamera();
		if (camera == null)
		{
			return;
		}
		originalFOV = camera.fieldOfView;
		if (waypoints != null && waypoints.Length != 0)
		{
			Vector3 startWorldPos = startPoint.localPosition + startPoint.forward * OffsetBegin;
			Vector3 endWorldPos2 = endPoint.localPosition - endPoint.forward * OffsetEnd;
			camera.transform.position = waypoints[0].GetCameraPosition(startWorldPos, endWorldPos2, startPoint);
			if (waypoints[0].useCustomRotation)
			{
				camera.transform.rotation = waypoints[0].GetCameraRotation();
			}
			if (waypoints[0].useCustomFOV)
			{
				camera.fieldOfView = waypoints[0].GetFieldOfView();
			}
			else if (useFOVTransition)
			{
				camera.fieldOfView = fovStart;
			}
		}
		else
		{
			Vector3 endWorldPos = endPoint.position - endPoint.forward * OffsetEnd;
			Vector3 offsetWorld = endPoint.TransformDirection(offsetFromPath);
			camera.transform.position = endWorldPos + offsetWorld;
			if (useFOVTransition)
			{
				camera.fieldOfView = fovStart;
			}
		}
	}

	public override void OnUpdate(CameraFollow cameraFollow)
	{
		if (!isRunning || startPoint == null || endPoint == null)
		{
			return;
		}
		Camera camera = cameraFollow.GetCamera();
		if (!(camera == null))
		{
			progress += Time.deltaTime * previewSpeed;
			float curvedProgress = previewCurve.Evaluate(Mathf.Clamp01(progress));
			Vector3 startWorldPos = startPoint.localPosition + startPoint.forward * OffsetBegin;
			Vector3 endWorldPos = endPoint.localPosition - endPoint.forward * OffsetEnd;
			Vector3 cameraPosition = CalculateCameraPosition(curvedProgress, startWorldPos, endWorldPos);
			Quaternion cameraRotation = CalculateCameraRotation(curvedProgress);
			float cameraFOV = CalculateFOV(curvedProgress);
			camera.transform.position = cameraPosition;
			camera.transform.rotation = cameraRotation;
			camera.fieldOfView = cameraFOV;
			if (progress >= 1f)
			{
				isRunning = false;
			}
		}
	}

	public override void OnExit(CameraFollow cameraFollow)
	{
		isRunning = false;
		progress = 0f;
		Camera camera = cameraFollow.GetCamera();
		if (camera != null && useFOVTransition)
		{
			camera.fieldOfView = originalFOV;
		}
	}

	public override Vector3 GetTargetPosition(CameraFollow cameraFollow)
	{
		if (startPoint == null || endPoint == null)
		{
			Camera camera = cameraFollow.GetCamera();
			return (camera != null) ? camera.transform.position : cameraFollow.transform.position;
		}
		float curvedProgress = previewCurve.Evaluate(Mathf.Clamp01(progress));
		Vector3 startWorldPos = startPoint.localPosition + startPoint.forward * OffsetBegin;
		Vector3 endWorldPos = endPoint.localPosition - endPoint.forward * OffsetEnd;
		return CalculateCameraPosition(curvedProgress, startWorldPos, endWorldPos);
	}

	public bool IsComplete()
	{
		return progress >= 1f;
	}

	public void ResetProgress()
	{
		progress = 0f;
		isRunning = false;
	}

	public Vector3 CalculateCameraPosition(float normalizedProgress, Vector3 startWorldPos, Vector3 endWorldPos)
	{
		if (waypoints == null || waypoints.Length == 0)
		{
			Vector3 pathPos = Vector3.Lerp(endWorldPos, startWorldPos, normalizedProgress);
			Vector3 offsetWorld = startPoint.TransformDirection(offsetFromPath);
			return pathPos + offsetWorld;
		}
		return InterpolatePosition(normalizedProgress, startWorldPos, endWorldPos);
	}

	public Quaternion CalculateCameraRotation(float normalizedProgress)
	{
		if (useRotationOffset)
		{
			return Quaternion.Euler(rotationOffset);
		}
		if (waypoints == null || waypoints.Length == 0)
		{
			return Quaternion.identity;
		}
		return InterpolateRotation(normalizedProgress);
	}

	public float CalculateFOV(float normalizedProgress)
	{
		if (useFOVTransition)
		{
			float fovProgress = fovCurve.Evaluate(normalizedProgress);
			return Mathf.Lerp(fovStart, fovEnd, fovProgress);
		}
		if (waypoints == null || waypoints.Length == 0)
		{
			return 60f;
		}
		return InterpolateFOV(normalizedProgress);
	}

	private Vector3 InterpolatePosition(float t, Vector3 startWorldPos, Vector3 endWorldPos)
	{
		if (waypoints.Length == 1)
		{
			return waypoints[0].GetCameraPosition(startWorldPos, endWorldPos, startPoint);
		}
		int totalSegments = waypoints.Length - 1;
		float segmentLength = 1f / (float)totalSegments;
		int currentSegment = Mathf.FloorToInt(t / segmentLength);
		currentSegment = Mathf.Clamp(currentSegment, 0, totalSegments - 1);
		float segmentT = (t - (float)currentSegment * segmentLength) / segmentLength;
		segmentT = Mathf.Clamp01(segmentT);
		TrackPreviewWaypoint fromWaypoint = waypoints[currentSegment];
		TrackPreviewWaypoint toWaypoint = waypoints[currentSegment + 1];
		Vector3 fromPos = fromWaypoint.GetCameraPosition(startWorldPos, endWorldPos, startPoint);
		Vector3 toPos = toWaypoint.GetCameraPosition(startWorldPos, endWorldPos, startPoint);
		AnimationCurve curve = toWaypoint.transitionCurve;
		float curvedT = curve.Evaluate(segmentT);
		return Vector3.Lerp(fromPos, toPos, curvedT);
	}

	private Quaternion InterpolateRotation(float t)
	{
		int fromIndex = -1;
		int toIndex = -1;
		int totalSegments = waypoints.Length - 1;
		float segmentLength = 1f / (float)totalSegments;
		int currentSegment = Mathf.Clamp(Mathf.FloorToInt(t / segmentLength), 0, totalSegments - 1);
		for (int j = currentSegment; j >= 0; j--)
		{
			if (waypoints[j].useCustomRotation)
			{
				fromIndex = j;
				break;
			}
		}
		for (int i = currentSegment + 1; i < waypoints.Length; i++)
		{
			if (waypoints[i].useCustomRotation)
			{
				toIndex = i;
				break;
			}
		}
		if (fromIndex == -1 && toIndex == -1)
		{
			return Quaternion.identity;
		}
		if (fromIndex == -1)
		{
			return waypoints[toIndex].GetCameraRotation();
		}
		if (toIndex == -1)
		{
			return waypoints[fromIndex].GetCameraRotation();
		}
		float fromProgress = (float)fromIndex * segmentLength;
		float toProgress = (float)toIndex * segmentLength;
		float segmentT = (t - fromProgress) / (toProgress - fromProgress);
		segmentT = Mathf.Clamp01(segmentT);
		return Quaternion.Slerp(waypoints[fromIndex].GetCameraRotation(), waypoints[toIndex].GetCameraRotation(), segmentT);
	}

	private float InterpolateFOV(float t)
	{
		int fromIndex = -1;
		int toIndex = -1;
		int totalSegments = waypoints.Length - 1;
		float segmentLength = 1f / (float)totalSegments;
		int currentSegment = Mathf.Clamp(Mathf.FloorToInt(t / segmentLength), 0, totalSegments - 1);
		for (int i = currentSegment; i >= 0; i--)
		{
			if (waypoints[i].useCustomFOV)
			{
				fromIndex = i;
				break;
			}
		}
		for (int j = currentSegment + 1; j < waypoints.Length; j++)
		{
			if (waypoints[j].useCustomFOV)
			{
				toIndex = j;
				break;
			}
		}
		float fromFOV = ((fromIndex != -1) ? waypoints[fromIndex].GetFieldOfView() : 60f);
		float toFOV = ((toIndex != -1) ? waypoints[toIndex].GetFieldOfView() : 60f);
		if (fromIndex == -1 && toIndex == -1)
		{
			return 60f;
		}
		if (fromIndex == -1)
		{
			return toFOV;
		}
		if (toIndex == -1)
		{
			return fromFOV;
		}
		float fromProgress = (float)fromIndex * segmentLength;
		float toProgress = (float)toIndex * segmentLength;
		float segmentT = (t - fromProgress) / (toProgress - fromProgress);
		segmentT = Mathf.Clamp01(segmentT);
		return Mathf.Lerp(fromFOV, toFOV, segmentT);
	}
}
