using System;
using System.Collections.Generic;
using GamePlay.Data;
using GamePlay.Items;
using UnityEngine;
using Pools;

namespace GamePlay.CardSystem
{
    /// <summary>
    /// Hệ thống lưu trữ và hiển thị các card đã thu thập.
    /// Chỉ xử lý visual — không ảnh hưởng logic game.
    ///
    /// Setup:
    ///   1. Gắn component này lên một GameObject trong scene.
    ///   2. Kéo một Canvas (Screen Space - Overlay) vào targetCanvas.
    ///   3. Tạo prefab từ CardInfoVisual và kéo vào cardVisualPrefab.
    ///   4. Đặt cardDestinationRect là RectTransform trên canvas đại diện cho vị trí
    ///      bộ sưu tập card (góc màn hình, v.v.).
    ///   5. Gán SpriteCardTypeData và StatsUpgradeIcon cùng loại với IncreaseElement.
    /// </summary>
    public class BuffCardSystem : MonoBehaviour
    {
        public static BuffCardSystem Instance { get; private set; }

        [Header("References")]
        [SerializeField] private CardInfoVisual cardVisualPrefab;
        [SerializeField] private Canvas targetCanvas;
        [SerializeField] private List<RectTransform> cardSlots;

        [Header("Card Config")]
        [SerializeField] private SpriteCardTypeData spriteCardTypeData;
        [SerializeField] private StatsUpgradeIcon statsUpgradeIcon;

        [Header("Animation Timing")]
        [SerializeField] private float flyToCenterDuration = 0.2f;
        [SerializeField] private float revealDuration = 0.2f;
        [SerializeField] private float flyToDestDuration = 0.35f;

        private RectTransform _targetCanvasRect;
        private RectTransform _prefabRect;
        private Camera _cachedWorldCamera;
        private Camera _cachedUiCamera;
        private int _collectedCardCount;

        public void Clear()
        {
            _collectedCardCount = 0;
            if (cardSlots != null)
            {
                for (int s = 0; s < cardSlots.Count; s++)
                {
                    var slot = cardSlots[s];
                    if (slot == null) continue;
                    for (int i = slot.childCount - 1; i >= 0; i--)
                    {
                        var child = slot.GetChild(i);
                        PoolSystem.Despawn(child);
                    }
                }
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            CacheReferences();

            if (flyToCenterDuration > 0.18f) flyToCenterDuration = 0.15f;
            if (revealDuration > 0.18f) revealDuration = 0.15f;
            if (flyToDestDuration > 0.28f) flyToDestDuration = 0.25f;
        }

        private void CacheReferences()
        {
            if (targetCanvas != null && _targetCanvasRect == null)
            {
                _targetCanvasRect = targetCanvas.transform as RectTransform;
            }

            if (cardVisualPrefab != null && _prefabRect == null)
            {
                _prefabRect = cardVisualPrefab.transform as RectTransform;
            }

            if (targetCanvas != null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                _cachedUiCamera = targetCanvas.worldCamera;
            }
        }

        public void PrewarmCards()
        {
            if (cardVisualPrefab == null) return;

            int slotCapacity = cardSlots != null && cardSlots.Count > 0 ? cardSlots.Count : 8;
            int amountToPrewarm = Mathf.Clamp(slotCapacity * 2, 5, 15);

            for (int i = 0; i < amountToPrewarm; i++)
            {
                PoolSystem.Prewarm(cardVisualPrefab, 1);
            }
        }

        /// <summary>
        /// Gọi sau Phase2 trong CollisionSequence.
        /// Lưu card và phát animation fly → reveal → fly về đích.
        /// </summary>
        /// <param name="elementData">Dữ liệu element từ IncreaseElement.</param>
        /// <param name="levelCard">Level card đạt được.</param>
        /// <param name="sourceWorldTransform">Transform world-space của IncreaseElement làm điểm xuất phát.</param>
        public void PlayCollectAnimation(
            IncreaseElementData elementData,
            int levelCard,
            Transform sourceWorldTransform,
            int index = 0,
            int total = 1,
            Action onComplete = null)
        {
            var data = new CardInfoData
            {
                Type = elementData.Type,
                LevelCard = levelCard,
                SpriteCardTypeData = spriteCardTypeData,
                StatsUpgradeIcon = statsUpgradeIcon,
                CustomIcon = elementData?.BuffDef != null ? elementData.BuffDef.Icon : null,
            };

            CacheReferences();

            if (cardVisualPrefab == null || targetCanvas == null)
            {
                onComplete?.Invoke();
                return;
            }

            int slotIndex = _collectedCardCount;
            _collectedCardCount++;
            RectTransform targetSlot = (cardSlots != null && slotIndex < cardSlots.Count)
                ? cardSlots[slotIndex]
                : null;

            float spacing = 300f;
            float totalWidth = (total - 1) * spacing;
            float offsetX = -totalWidth * 0.5f + index * spacing;
            float offsetY = 220f;

            Vector3 startLocalPos = GetLocalPos(sourceWorldTransform != null ? sourceWorldTransform.position : Vector3.zero);
            Vector2 screenCenter = GetScreenCenterLocal();
            Vector3 centerLocalPos = new Vector3(screenCenter.x + offsetX, screenCenter.y + offsetY, 0f);
            Vector3 destLocalPos = centerLocalPos;

            var visualGo = cardVisualPrefab.gameObject.Spawn();
            var visual = visualGo.GetComponent<CardInfoVisual>();
            visual.transform.SetParent(targetCanvas.transform, false);


            float originalScale = 1f;
            var rect = visual.RectTransform;
            var prefabRect = _prefabRect;
            if (prefabRect != null && rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = prefabRect.sizeDelta;
                rect.anchoredPosition = Vector2.zero;
                rect.localRotation = Quaternion.identity;
                rect.localScale = prefabRect.localScale;
                originalScale = prefabRect.localScale.x;
            }

            float scaleAtCenter = originalScale;

            visual.Play(
                data,
                startLocalPos,
                centerLocalPos,
                destLocalPos,
                flyToCenterDuration,
                revealDuration,
                flyToDestDuration,
                targetSize: targetSlot != null ? targetSlot.rect.size : Vector2.zero,
                targetSlot: targetSlot,
                scaleAtCenter: scaleAtCenter,
                onComplete: onComplete);
        }

        public void PlayCustomCollectAnimation(GameObject customPrefab, IncreaseElementData elementData, int levelCard, Transform sourceWorldTransform, int index = 0, int total = 1, Action onComplete = null)
        {
            PlayCollectAnimation(elementData, levelCard, sourceWorldTransform, index, total, onComplete);
        }

        private Vector3 GetSlotLocalPos(RectTransform targetSlot, RectTransform parentRect)
        {
            if (targetSlot == null || parentRect == null) return Vector3.zero;
            Camera cam = null;
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                cam = canvas.worldCamera;
                if (cam == null) cam = Camera.main;
            }
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, targetSlot.position);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                screenPoint,
                cam,
                out Vector2 localPoint))
            {
                return localPoint;
            }
            return Vector3.zero;
        }



        private System.Collections.IEnumerator CoFlyTo(RectTransform rect, Vector2 from, Vector2 to, float duration, float startScale, float targetScale, RectTransform targetSlot = null)
        {
            if (duration <= 0f)
            {
                if (targetSlot != null) rect.position = targetSlot.position;
                else rect.anchoredPosition = to;
                rect.localScale = Vector3.one * targetScale;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                if (targetSlot != null) rect.position = Vector3.Lerp(from, targetSlot.position, t);
                else rect.anchoredPosition = Vector3.Lerp(from, to, t);
                rect.localScale = Vector3.one * Mathf.Lerp(startScale, targetScale, t);
                yield return null;
            }
            if (targetSlot != null) rect.position = targetSlot.position;
            else rect.anchoredPosition = to;
            rect.localScale = Vector3.one * targetScale;
        }

        private Vector2 GetScreenCenterLocal()
        {
            if (targetCanvas == null || _targetCanvasRect == null) return Vector2.zero;

            Camera uiCam = GetUICamera();

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _targetCanvasRect,
                new Vector2(Screen.width * 0.5f, Screen.height * 0.5f),
                uiCam,
                out Vector2 localCenter
            );

            return localCenter;
        }

        private Vector3 GetLocalPos(Vector3 worldPos)
        {
            if (targetCanvas == null || _targetCanvasRect == null) return worldPos;

            // 1. Get screen point using the 3D main camera
            Camera mainCam = GetWorldCamera();
            Vector2 screenPoint = mainCam != null ? (Vector2)mainCam.WorldToScreenPoint(worldPos) : RectTransformUtility.WorldToScreenPoint(null, worldPos);

            // 2. Map screen point to UI using the UI camera
            Camera uiCam = GetUICamera();

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _targetCanvasRect,
                screenPoint,
                uiCam,
                out Vector2 localPoint
            );

            return localPoint;
        }

        private Camera GetWorldCamera()
        {
            if (!IsCameraUsable(_cachedWorldCamera))
            {
                _cachedWorldCamera = Camera.main;
            }

            return _cachedWorldCamera;
        }

        private Camera GetUICamera()
        {
            if (targetCanvas == null || targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                return null;
            }

            if (!IsCameraUsable(_cachedUiCamera))
            {
                _cachedUiCamera = targetCanvas.worldCamera != null ? targetCanvas.worldCamera : GetWorldCamera();
            }

            return _cachedUiCamera;
        }

        private static bool IsCameraUsable(Camera camera)
        {
            return camera != null && camera.enabled && camera.gameObject.activeInHierarchy;
        }
    }
}
