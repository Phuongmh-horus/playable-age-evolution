using System.Collections.Generic;
using GamePlay.Entities;
using GamePlay.Items;
using UnityEngine;

namespace GamePlay.Roads
{
	public class RoadSegment : PoolEntity
	{
		[Header("References")]
		[SerializeField]
		private MeshRenderer meshRenderer;

		[SerializeField]
		private Transform content;

		[SerializeField]
		private Transform finish;

		[SerializeField]
		private Transform totalSegment;

		[SerializeField]
		private Transform middlePoint;

		[Header("Validates")]
		[SerializeField]
		private bool autoUpdateOnValidate = true;

		[Header("Connections")]
		[SerializeField]
		private Transform entryPoint;

		[SerializeField]
		private Transform exitPoint;

		[Header("Segment Dimensions")]
		[SerializeField]
		private float contentLength = 300f;

		[SerializeField]
		private float finishLength = 50f;

		[Header("ConveyorProperties")]
		[Tooltip("Mesh renderer của conveyor")]
		[SerializeField]
		public MeshRenderer conveyorMeshRenderer;

		[Tooltip("Tốc độ cuộn")]
		[SerializeField]
		public float scrollSpeed = 4f;

		private readonly string _texturePropertyName = "_MainTex";

		private Material _material;

		private Vector2 _currentOffset = Vector2.zero;

		private readonly List<ItemUnit> spawnedItems = new List<ItemUnit>();

		public Transform EntryPoint => entryPoint;

		public Transform ExitPoint => exitPoint;

		public Transform MiddlePoint => middlePoint;

		public float Length => (entryPoint != null && exitPoint != null) ? Vector3.Distance(entryPoint.position, exitPoint.position) : (contentLength + finishLength);

		public float TotalLength => contentLength + finishLength;

		public float ContentLength => contentLength;

		public float FinishLength => finishLength;

		private new void Awake()
		{
			SetupConveyor();
		}

		private void Update()
		{
			if (GameplayManager.IsGameStarted)
			{
				ScrollConveyor();
			}
		}

		private void OnDestroy()
		{
			ClearConveyor();
		}

		public void SetLength(float newContentLength, float newFinishLength)
		{
			contentLength = newContentLength;
			finishLength = newFinishLength;
			UpdateSegmentDimensions();
		}

		private bool UpdateSegmentDimensions()
		{
			if (content == null || finish == null)
			{
				Debug.LogWarning("[RoadSegment] Content hoặc Finish chưa được gán cho " + base.gameObject.name);
				return false;
			}
			bool changed = false;
			Vector3 contentScale = content.localScale;
			if (!Mathf.Approximately(contentScale.z, contentLength))
			{
				contentScale.z = contentLength;
				content.localScale = contentScale;
				changed = true;
			}
			Vector3 finishPos = finish.localPosition;
			if (!Mathf.Approximately(finishPos.z, contentLength))
			{
				finishPos.z = contentLength;
				finish.localPosition = finishPos;
				changed = true;
			}
			Vector3 finishScale = finish.localScale;
			if (!Mathf.Approximately(finishScale.z, finishLength))
			{
				finishScale.z = finishLength;
				finish.localScale = finishScale;
				changed = true;
			}
			if (totalSegment != null)
			{
				Vector3 totalScale = totalSegment.localScale;
				float totalLen = contentLength + finishLength;
				if (!Mathf.Approximately(totalScale.z, totalLen))
				{
					totalScale.z = totalLen;
					totalSegment.localScale = totalScale;
					changed = true;
				}
			}
			if (middlePoint != null)
			{
				Vector3 middlePos = middlePoint.localPosition;
				if (!Mathf.Approximately(middlePos.z, contentLength))
				{
					middlePos.z = contentLength;
					middlePoint.localPosition = middlePos;
					changed = true;
				}
			}
			return changed | UpdateConnectionPoints();
		}

		private bool UpdateConnectionPoints()
		{
			if (entryPoint == null || exitPoint == null)
			{
				return false;
			}
			bool changed = false;
			if (entryPoint.localPosition != Vector3.zero)
			{
				entryPoint.localPosition = Vector3.zero;
				changed = true;
			}
			float totalLen = contentLength + finishLength;
			Vector3 targetExit = new Vector3(0f, 0f, totalLen);
			if (exitPoint.localPosition != targetExit)
			{
				exitPoint.localPosition = targetExit;
				changed = true;
			}
			return changed;
		}

		private void SetupConveyor()
		{
			if (!(conveyorMeshRenderer == null))
			{
				_material = conveyorMeshRenderer.material;
			}
		}

		public void SyncWithWorldSpeed(float worldSpeed)
		{
			scrollSpeed = (0f - worldSpeed) * 0.5f;
		}

		private void ScrollConveyor()
		{
			if (!(_material == null))
			{
				float dt = Time.deltaTime;
				_currentOffset.y += scrollSpeed * dt;
				_currentOffset.y %= 1f;
				_material.SetTextureOffset(_texturePropertyName, _currentOffset);
			}
		}

		private void ClearConveyor()
		{
			if (_material != null)
			{
				Object.Destroy(_material);
				_material = null;
			}
		}
	}
}
