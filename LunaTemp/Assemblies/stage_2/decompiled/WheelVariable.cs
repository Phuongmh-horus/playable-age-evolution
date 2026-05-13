using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = "WheelVariable", menuName = "GameVariables/Wheels/WheelVariable")]
public class WheelVariable : ScriptableObject
{
	[Header("Movement Settings")]
	public float ForwardSpeed = 5f;

	public float XLimit = 4f;

	public float StrafeMultiplier = 1f;

	[Range(0.01f, 1f)]
	public float MoveSmoothness = 0.07f;

	[Header("Rotate Settings")]
	public float TurnDuration = 2f;

	[Header("Wheel Settings")]
	public int TotalSlots = 8;

	public float Radius = 2.15f;

	public float LayerHeight = 0.5f;

	[Header("Spawn Settings")]
	public float UnitHorizontalSpace = 0.8f;

	[Tooltip("Góc của mũi tên Trigger so với hướng tiến của xe")]
	public float ArrowAngleOffset = 0f;

	[Header("Knockback Settings")]
	[Tooltip("Khoảng cách wheel bị đẩy lùi khi va chạm Obstacle")]
	public float KnockbackDistance = 2f;

	[Tooltip("Thời gian knockback (giây)")]
	public float KnockbackDuration = 2f;

	[Header("Arrows Settings")]
	public float ArrowKickForce = 45f;

	public float ArrowMaxAngle = 70f;

	public float KickDuration = 0.05f;

	public float ReturnDuration = 0.25f;

	[Header("Card Spawn Animation")]
	public float DropHeight = 8f;

	public float DropDuration = 0.3f;

	public float DelayPerCard = 0.08f;

	public Ease DropEase = Ease.OutBounce;

	[Range(0.1f, 1f)]
	public float SlowMotionSpeedMultiplier = 0.2f;

	[Header("Card Remove Animation")]
	public float TargetGroundY = -0.8f;

	public float RemoveThrowDistance = 3f;

	public float RemoveJumpHeight = 4f;

	public float RemoveDuration = 0.5f;

	[Header("Bounce Effect")]
	public float BounceHeight = 0.5f;

	public float BounceDuration = 0.3f;

	public float BounceSlideDist = 0.5f;

	[Header("Default Values")]
	public float DefaultForwardSpeed = 5f;

	public float DefaultXLimit = 5f;

	public float DefaultStrafeMultiplier = 0.1f;

	public float DefaultMoveSmoothness = 0.07f;

	public float DefaultTurnDuration = 1.5f;

	public int DefaultTotalSlots = 8;

	public float DefaultRadius = 1.55f;

	public float DefaultLayerHeight = 0.5f;

	public float DefaultUnitHorizontalSpace = 0.8f;

	public float DefaultArrowAngleOffset = 0f;

	public float DefaultKnockbackDistance = 2f;

	public float DefaultKnockbackDuration = 2f;

	private void OnDisable()
	{
		ResetValues();
	}

	public void ResetValues()
	{
		ForwardSpeed = DefaultForwardSpeed;
		XLimit = DefaultXLimit;
		StrafeMultiplier = DefaultStrafeMultiplier;
		MoveSmoothness = DefaultMoveSmoothness;
		TurnDuration = DefaultTurnDuration;
		TotalSlots = DefaultTotalSlots;
		Radius = DefaultRadius;
		LayerHeight = DefaultLayerHeight;
		UnitHorizontalSpace = DefaultUnitHorizontalSpace;
		ArrowAngleOffset = DefaultArrowAngleOffset;
		KnockbackDistance = DefaultKnockbackDistance;
		KnockbackDuration = DefaultKnockbackDuration;
	}
}
