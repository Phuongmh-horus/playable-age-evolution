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
        [SerializeField] private float flyToCenterDuration = 0.4f;
        [SerializeField] private float revealDuration = 0.3f;
        [SerializeField] private float flyToDestDuration = 0.5f;

        /// <summary>Danh sách các card đã thu thập (chỉ lưu config để truy vấn).</summary>
        private readonly List<CardInfoData> _collectedCards = new List<CardInfoData>();
        private readonly List<GameObject> _inFlightVisuals = new List<GameObject>(8);
        private RectTransform _targetCanvasRect;
        private RectTransform _cardVisualPrefabRect;

        public void Clear()
        {
            CancelInFlightAnimations();
            _collectedCards.Clear();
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
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            CacheReferences();
        }
#endif

        private void OnDisable()
        {
            CancelInFlightAnimations();
        }

        public void PrewarmCards()
        {
            if (cardVisualPrefab == null) return;

            int slotCapacity = cardSlots != null && cardSlots.Count > 0 ? cardSlots.Count : 8;
            int amountToPrewarm = Mathf.Clamp(slotCapacity, 3, 8);
            PoolSystem.SetMinimumInactiveRetention(cardVisualPrefab, amountToPrewarm);

            int missingCount = amountToPrewarm - PoolSystem.GetInactiveCount(cardVisualPrefab);
            if (missingCount > 0)
            {
                PoolSystem.Prewarm(cardVisualPrefab, missingCount);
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
            int total = 1)
        {
            var data = new CardInfoData
            {
                Type = elementData.Type,
                LevelCard = levelCard,
                SpriteCardTypeData = spriteCardTypeData,
                StatsUpgradeIcon = statsUpgradeIcon,
            };

            _collectedCards.Add(data);

            if (cardVisualPrefab == null || targetCanvas == null) return;

            int slotIndex = _collectedCards.Count - 1;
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

            var visual = cardVisualPrefab.Spawn();
            if (visual == null) return;

            visual.transform.SetParent(_targetCanvasRect, false);
            TrackInFlight(visual.gameObject);


            float originalScale = 1f;
            var rect = visual.transform as RectTransform;
            var prefabRect = _cardVisualPrefabRect;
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
                onComplete: () => UntrackInFlight(visual.gameObject));
        }

        public void PlayCustomCollectAnimation(GameObject customPrefab, IncreaseElementData elementData, int levelCard, Transform sourceWorldTransform, int index = 0, int total = 1)
        {
            if (customPrefab == null || targetCanvas == null) return;

            var data = new CardInfoData
            {
                Type = elementData.Type,
                LevelCard = levelCard,
                SpriteCardTypeData = spriteCardTypeData,
                StatsUpgradeIcon = statsUpgradeIcon,
            };
            _collectedCards.Add(data);

            int slotIndex = _collectedCards.Count - 1;
            RectTransform targetSlot = (cardSlots != null && cardSlots.Count > 0)
                ? cardSlots[Mathf.Min(slotIndex, cardSlots.Count - 1)]
                : null;

            float spacing = 300f;
            float totalWidth = (total - 1) * spacing;
            float offsetX = -totalWidth * 0.5f + index * spacing;
            float offsetY = 220f;

            Vector3 startLocalPos = GetLocalPos(sourceWorldTransform != null ? sourceWorldTransform.position : Vector3.zero);
            Vector2 screenCenter = GetScreenCenterLocal();
            Vector3 centerLocalPos = new Vector3(screenCenter.x + offsetX, screenCenter.y + offsetY, 0f);
            Vector3 destLocalPos = centerLocalPos;

            var visual = customPrefab.gameObject.Spawn();
            if (visual == null) return;

            visual.transform.SetParent(_targetCanvasRect, false);

            var rect = visual.transform as RectTransform;
            if (rect == null)
            {
                // BuffDef.VisualPrefab MUST have RectTransform pre-attached in Editor
                Debug.LogWarning($"[BuffCardSystem] Custom prefab '{customPrefab.name}' missing RectTransform. Add it in Editor to avoid runtime GC.");
                visual.Despawn();
                return;
            }

            TrackInFlight(visual);

            float originalScale = 1f;
            var prefabRect = customPrefab.transform as RectTransform;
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

            Vector2 targetSize = targetSlot != null ? targetSlot.rect.size : Vector2.zero;
            float scaleAtCenter = originalScale;

            StartCoroutine(CoPlayCustomAnimation(rect, startLocalPos, centerLocalPos, destLocalPos, targetSize, targetSlot, scaleAtCenter));
        }

        private System.Collections.IEnumerator CoPlayCustomAnimation(RectTransform rect, Vector3 start, Vector3 center, Vector3 dest, Vector2 targetSize, RectTransform targetSlot, float scaleAtCenter)
        {
            rect.anchoredPosition = start;
            rect.localScale = Vector3.one * scaleAtCenter;

            // Phase A: Fly to center
            float elapsed = 0f;
            while (elapsed < flyToCenterDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / flyToCenterDuration));
                rect.anchoredPosition = Vector3.Lerp(start, center, t);
                yield return null;
            }

            rect.anchoredPosition = center;
            rect.localScale = Vector3.one * scaleAtCenter;

            // Phase B: Reveal (No scaling per user request)
            rect.localScale = Vector3.one * scaleAtCenter;

            // Small delay before flying to destination
            elapsed = 0f;
            while (elapsed < 0.5f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            rect.localScale = Vector3.one * scaleAtCenter;

            // Phase C: Fly to dest
            if (targetSlot != null)
            {
                rect.SetParent(targetSlot, true);
                Vector3 startLocalPos = rect.localPosition;

                float targetScale = 1f;
                if (targetSize != Vector2.zero)
                {
                    targetScale = targetSize.x / Mathf.Max(rect.sizeDelta.x, 0.01f);
                }

                elapsed = 0f;
                while (elapsed < flyToDestDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / flyToDestDuration));
                    rect.localPosition = Vector3.Lerp(startLocalPos, Vector3.zero, t);
                    rect.localScale = Vector3.one * Mathf.Lerp(scaleAtCenter, targetScale, t);
                    yield return null;
                }

                rect.localPosition = Vector3.zero;
                rect.localScale = Vector3.one * targetScale;
            }
            else
            {
                float targetScale = 1f;
                if (targetSize != Vector2.zero)
                {
                    targetScale = targetSize.x / Mathf.Max(rect.sizeDelta.x, 0.01f);
                }

                elapsed = 0f;
                while (elapsed < flyToDestDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / flyToDestDuration));
                    rect.anchoredPosition = Vector3.Lerp(center, dest, t);
                    rect.localScale = Vector3.one * Mathf.Lerp(scaleAtCenter, targetScale, t);
                    yield return null;
                }

                rect.anchoredPosition = dest;
                rect.localScale = Vector3.one * targetScale;
            }

            UntrackInFlight(rect.gameObject);
        }



        private Vector2 GetScreenCenterLocal()
        {
            if (targetCanvas == null) return Vector2.zero;

            Camera mainCam = Camera.main;
            Camera uiCam = targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCanvas.worldCamera;
            if (uiCam == null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                uiCam = mainCam;
            }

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
            if (targetCanvas == null) return worldPos;

            // 1. Get screen point using the 3D main camera
            Camera mainCam = Camera.main;
            Vector2 screenPoint = mainCam != null ? (Vector2)mainCam.WorldToScreenPoint(worldPos) : RectTransformUtility.WorldToScreenPoint(null, worldPos);

            // 2. Map screen point to UI using the UI camera
            Camera uiCam = targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCanvas.worldCamera;
            if (uiCam == null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                uiCam = mainCam;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _targetCanvasRect,
                screenPoint,
                uiCam,
                out Vector2 localPoint
            );

            return localPoint;
        }

        private void CacheReferences()
        {
            _targetCanvasRect = targetCanvas != null ? targetCanvas.transform as RectTransform : null;
            _cardVisualPrefabRect = cardVisualPrefab != null ? cardVisualPrefab.transform as RectTransform : null;
        }

        private void TrackInFlight(GameObject visual)
        {
            if (visual != null && !_inFlightVisuals.Contains(visual))
            {
                _inFlightVisuals.Add(visual);
            }
        }

        private void UntrackInFlight(GameObject visual)
        {
            if (visual != null)
            {
                _inFlightVisuals.Remove(visual);
            }
        }

        private void CancelInFlightAnimations()
        {
            StopAllCoroutines();

            for (int i = _inFlightVisuals.Count - 1; i >= 0; i--)
            {
                GameObject visual = _inFlightVisuals[i];
                if (visual != null)
                {
                    visual.Despawn();
                }
            }

            _inFlightVisuals.Clear();
        }
    }
}
