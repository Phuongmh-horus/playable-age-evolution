using System;
using UnityEngine;

public class CapacityBrick : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer brickMeshRenderer;

	[Header("Scale Pulse")]
	[SerializeField]
	private float scaleUp = 1.1f;

	[SerializeField]
	private float scaleDown = 0.9f;

	[SerializeField]
	private float scaleStageDuration = 0.08f;

	public float brickWidth;

	public float brickLength;

	public float brickHeight;

	public BrickFallMotion brickFallMotion;

	public bool isActivated;

	private int _capacityValue = 1;

	private bool _isScaling;

	private int _scaleStage;

	private float _scaleTimer;

	private Vector3 _baseScale;

	public event Action<int> OnReachedCapacityBar;

	public void GetBrickSize()
	{
		if (brickMeshRenderer != null && brickMeshRenderer.bounds.size != Vector3.zero)
		{
			brickWidth = brickMeshRenderer.bounds.size.x;
			brickLength = brickMeshRenderer.bounds.size.z;
			brickHeight = brickMeshRenderer.bounds.size.y;
		}
		else
		{
			Debug.LogWarning("Brick Mesh Renderer is not assigned or has zero size.");
		}
	}

	public void ActivateBrickEffect()
	{
	}

	public void StartFall(Vector3 outwardDirection)
	{
		brickFallMotion.OnReachedCapacityBar -= HandleReachedCapacityBar;
		brickFallMotion.OnReachedCapacityBar += HandleReachedCapacityBar;
		brickFallMotion.StartFall(outwardDirection);
		TriggerScalePulse();
		isActivated = true;
	}

	public void SetCapacityValue(int capacityValue)
	{
		_capacityValue = Mathf.Max(1, capacityValue);
	}

	private void HandleReachedCapacityBar()
	{
		if (brickFallMotion != null)
		{
			brickFallMotion.OnReachedCapacityBar -= HandleReachedCapacityBar;
		}
		this.OnReachedCapacityBar?.Invoke(_capacityValue);
		this.OnReachedCapacityBar = null;
		_capacityValue = 1;
	}

	private void TriggerScalePulse()
	{
		_baseScale = base.transform.localScale;
		_scaleStage = 0;
		_scaleTimer = 0f;
		_isScaling = true;
	}
}
