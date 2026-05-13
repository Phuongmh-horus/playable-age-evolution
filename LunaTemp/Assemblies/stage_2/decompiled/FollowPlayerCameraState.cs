using UnityEngine;

[CreateAssetMenu(fileName = "FollowPlayerState", menuName = "Camera/Follow Player State")]
public class FollowPlayerCameraState : CameraState
{
	[Header("Follow Settings")]
	public Transform playerTransform;

	public Vector3 offset = new Vector3(0f, 5f, -8f);

	public Vector3 rotationOffset = new Vector3(0f, 0f, 0f);

	public float followSpeedX = 5f;

	public float followSpeed = 5f;

	public float rotationSpeed = 5f;

	private void Reset()
	{
		CameraStateName = CameraFollow.CameraStateName.FollowPlayer;
	}

	public override void OnEnter(CameraFollow cameraFollow, CameraFollow.TransitionMode transitionMode)
	{
		if (playerTransform == null)
		{
			Debug.LogWarning($"[{CameraStateName}] Player transform not set!");
		}
	}

	public override void OnUpdate(CameraFollow cameraFollow)
	{
		if (!(playerTransform == null))
		{
			Camera camera = cameraFollow.GetCamera();
			if (!(camera == null))
			{
				Vector3 currentPosition = camera.transform.position;
				Vector3 desiredPosition = playerTransform.position + offset;
				float tX = Time.deltaTime * followSpeedX;
				float tYZ = Time.deltaTime * followSpeed;
				tX = Mathf.Clamp01(tX);
				tYZ = Mathf.Clamp01(tYZ);
				float easedTX = 1f - Mathf.Pow(1f - tX, 4f);
				float easedTYZ = 1f - Mathf.Pow(1f - tYZ, 4f);
				Vector3 newPosition = new Vector3(Mathf.Lerp(currentPosition.x, desiredPosition.x, easedTX), Mathf.Lerp(currentPosition.y, desiredPosition.y, easedTYZ), Mathf.Lerp(currentPosition.z, desiredPosition.z, easedTYZ));
				camera.transform.position = newPosition;
				Quaternion targetRotation = Quaternion.Euler(rotationOffset);
				float rotationT = Time.deltaTime * rotationSpeed;
				rotationT = Mathf.Clamp01(rotationT);
				float easedRotationT = 1f - Mathf.Pow(1f - rotationT, 4f);
				camera.transform.rotation = Quaternion.Slerp(camera.transform.rotation, targetRotation, easedRotationT);
			}
		}
	}

	public override void OnExit(CameraFollow cameraFollow)
	{
	}

	public override Vector3 GetTargetPosition(CameraFollow cameraFollow)
	{
		if (playerTransform == null)
		{
			Camera camera = cameraFollow.GetCamera();
			return (camera != null) ? camera.transform.position : cameraFollow.transform.position;
		}
		return playerTransform.position + offset;
	}

	public override Quaternion GetTargetRotation(CameraFollow cameraFollow)
	{
		return Quaternion.Euler(rotationOffset);
	}

	public void SetPlayerTransform(Transform player)
	{
		playerTransform = player;
	}
}
