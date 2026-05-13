using UnityEngine;

namespace GamePlay.Roads
{
	public class TextureScroller : MonoBehaviour
	{
		[Header("References")]
		[Tooltip("Mesh Renderer chứa material cần scroll")]
		public MeshRenderer targetRenderer;

		[Header("Scroll Settings")]
		[Tooltip("Tốc độ scroll (units/giây)")]
		public float scrollSpeed = 1f;

		[Tooltip("Hướng scroll")]
		public ScrollDirection direction = ScrollDirection.Up;

		[Tooltip("Tên property của texture trong shader (thường là _MainTex)")]
		public string texturePropertyName = "_MainTex";

		[Header("Options")]
		[Tooltip("Tự động lấy material từ Renderer khi Start")]
		public bool autoGetMaterial = true;

		[Tooltip("Có tạo instance riêng của material không (nên bật để tránh ảnh hưởng material gốc)")]
		public bool createMaterialInstance = true;

		private Material _material;

		private Vector2 _currentOffset = Vector2.zero;

		private bool _isScrolling = true;

		private void Start()
		{
			SetupMaterial();
		}

		private void Update()
		{
			if (GameplayManager.IsGameStarted && _isScrolling)
			{
				ScrollTexture();
			}
		}

		private void OnDestroy()
		{
			CleanupMaterial();
		}

		public void SetupMaterial()
		{
			if (targetRenderer == null)
			{
				Debug.LogWarning("[TextureScroller] Missing MeshRenderer on " + base.gameObject.name + ". Assign in Inspector.");
			}
			else if (createMaterialInstance)
			{
				_material = targetRenderer.material;
			}
			else
			{
				_material = targetRenderer.sharedMaterial;
			}
		}

		public void SetScrollSpeed(float speed)
		{
			scrollSpeed = speed;
		}

		public void SetDirection(ScrollDirection newDirection)
		{
			direction = newDirection;
		}

		public void SetScrolling(bool enabled)
		{
			_isScrolling = enabled;
		}

		public void ResetOffset()
		{
			_currentOffset = Vector2.zero;
			if (_material != null)
			{
				_material.SetTextureOffset(texturePropertyName, _currentOffset);
			}
		}

		public void SyncWithWorldSpeed(float worldSpeed, float multiplier = 0.5f, bool reverse = true)
		{
			scrollSpeed = worldSpeed * multiplier * (reverse ? (-1f) : 1f);
		}

		private void ScrollTexture()
		{
			if (!(_material == null))
			{
				float dt = Time.deltaTime;
				Vector2 scrollVector = GetScrollVector();
				_currentOffset += scrollVector * scrollSpeed * dt;
				_currentOffset.x %= 1f;
				_currentOffset.y %= 1f;
				_material.SetTextureOffset(texturePropertyName, _currentOffset);
			}
		}

		private Vector2 GetScrollVector()
		{
			switch (direction)
			{
			case ScrollDirection.Up:
				return Vector2.up;
			case ScrollDirection.Down:
				return Vector2.down;
			case ScrollDirection.Left:
				return Vector2.left;
			case ScrollDirection.Right:
				return Vector2.right;
			case ScrollDirection.UpRight:
				return (Vector2.up + Vector2.right).normalized;
			case ScrollDirection.UpLeft:
				return (Vector2.up + Vector2.left).normalized;
			case ScrollDirection.DownRight:
				return (Vector2.down + Vector2.right).normalized;
			case ScrollDirection.DownLeft:
				return (Vector2.down + Vector2.left).normalized;
			default:
				return Vector2.zero;
			}
		}

		private void CleanupMaterial()
		{
			if (createMaterialInstance && _material != null)
			{
				Object.Destroy(_material);
			}
		}
	}
}
