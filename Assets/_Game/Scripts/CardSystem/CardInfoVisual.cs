using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GamePlay.CardSystem
{
    /// <summary>
    /// Visual đại diện cho một card đang bay.
    /// Flow: xuất hiện tại vị trí nguồn (hiện "?") → bay ra trung tâm màn hình
    ///       → reveal card thực tế → bay về vị trí đích.
    /// </summary>
    public class CardInfoVisual : MonoBehaviour
    {
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image iconImage;

        private RectTransform _rectTransform;
        private Coroutine _playRoutine;
        public RectTransform RectTransform => _rectTransform;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        /// <summary>
        /// Bắt đầu toàn bộ animation fly → reveal → fly.
        /// </summary>
        /// <param name="data">Thông tin card.</param>
        /// <param name="startScreenPos">Vị trí bắt đầu (screen space).</param>
        /// <param name="centerScreenPos">Vị trí trung tâm màn hình (screen space).</param>
        /// <param name="destScreenPos">Vị trí đích cuối cùng (screen space).</param>
        /// <param name="flyToCenterDuration">Thời gian bay ra trung tâm.</param>
        /// <param name="revealDuration">Thời gian hiệu ứng reveal.</param>
        /// <param name="flyToDestDuration">Thời gian bay về đích.</param>
        /// <param name="onComplete">Callback khi animation kết thúc.</param>
        public void Play(
            CardInfoData data,
            Vector3 startScreenPos,
            Vector3 centerScreenPos,
            Vector3 destScreenPos,
            float flyToCenterDuration,
            float revealDuration,
            float flyToDestDuration,
            Vector2 targetSize = default,
            RectTransform targetSlot = null,
            float scaleAtCenter = 1f,
            Action onComplete = null)
        {
            if (_playRoutine != null)
            {
                StopCoroutine(_playRoutine);
                _playRoutine = null;
            }

            _playRoutine = StartCoroutine(PlayAnimation(
                data,
                startScreenPos,
                centerScreenPos,
                destScreenPos,
                flyToCenterDuration,
                revealDuration,
                flyToDestDuration,
                targetSize,
                targetSlot,
                scaleAtCenter,
                onComplete));
        }

        private IEnumerator PlayAnimation(
            CardInfoData data,
            Vector3 startScreen,
            Vector3 centerScreen,
            Vector3 destScreen,
            float dur1,
            float dur2,
            float dur3,
            Vector2 targetSize,
            RectTransform targetSlot,
            float scaleAtCenter,
            Action onComplete)
        {
            // Khởi tạo ngay ở trạng thái đã mở thẻ (vì thẻ đã xoay mở xong trên Canvas của Gate)
            UpdateVisual(data);
            _rectTransform.anchoredPosition = startScreen;
            _rectTransform.localScale = Vector3.one * scaleAtCenter;
            _rectTransform.localRotation = Quaternion.identity;

            // Phase: bay về vị trí đích trên UI card bar, đồng thời lerp size về targetSlot
            Vector3 startPos = _rectTransform.anchoredPosition;
            Vector3 targetPos = targetSlot != null ? GetSlotLocalPos(targetSlot, _rectTransform.parent as RectTransform) : destScreen;

            float targetScale = 1f;
            if (targetSize != Vector2.zero)
            {
                targetScale = targetSize.x / Mathf.Max(_rectTransform.sizeDelta.x, 0.01f);
            }

            float elapsed = 0f;
            while (elapsed < dur3)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / dur3));
                _rectTransform.anchoredPosition = Vector3.Lerp(startPos, targetPos, t);
                _rectTransform.localScale = Vector3.one * Mathf.Lerp(scaleAtCenter, targetScale, t);
                yield return null;
            }

            if (targetSlot != null)
            {
                _rectTransform.SetParent(targetSlot, false);
                _rectTransform.anchoredPosition = Vector2.zero;
                _rectTransform.localScale = Vector3.one * targetScale;
                _rectTransform.localRotation = Quaternion.identity;
            }
            else
            {
                _rectTransform.anchoredPosition = destScreen;
                _rectTransform.localScale = Vector3.one * targetScale;
            }

            _playRoutine = null;
            onComplete?.Invoke();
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

        private void SetupUnknown(CardInfoData data)
        {
            if (backgroundImage != null)
            {
                if (data.SpriteCardTypeData != null &&
                    data.SpriteCardTypeData.TryGetSprite(data.LevelCard, out var spriteCard))
                    backgroundImage.sprite = spriteCard.Unknown;
                backgroundImage.enabled = true;
            }

            if (iconImage != null)
                iconImage.enabled = false;
        }

        private void UpdateVisual(CardInfoData data)
        {
            if (backgroundImage != null && data.SpriteCardTypeData != null)
            {
                if (data.SpriteCardTypeData.TryGetSprite(data.LevelCard, out var spriteCard))
                    backgroundImage.sprite = spriteCard.Normal;
            }

            if (iconImage != null)
            {
                Sprite icon = data.CustomIcon;
                if (icon == null && data.StatsUpgradeIcon != null)
                {
                    icon = data.StatsUpgradeIcon.GetIcon(data.Type);
                }

                if (icon != null)
                {
                    iconImage.sprite = icon;
                    iconImage.enabled = true;
                }
            }
        }

        private void OnDisable()
        {
            if (_playRoutine != null)
            {
                StopCoroutine(_playRoutine);
                _playRoutine = null;
            }
        }

        private IEnumerator FlipRevealCard(CardInfoData data, float duration, float scaleAtCenter)
        {
            float halfDur = Mathf.Max(0.05f, duration * 0.5f);
            float elapsed = 0f;

            while (elapsed < halfDur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / halfDur));
                _rectTransform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(0f, 90f, t), 0f);
                yield return null;
            }

            UpdateVisual(data);

            elapsed = 0f;
            while (elapsed < halfDur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / halfDur));
                _rectTransform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(90f, 0f, t), 0f);
                yield return null;
            }

            _rectTransform.localRotation = Quaternion.identity;
            _rectTransform.localScale = Vector3.one * scaleAtCenter;
        }

        private IEnumerator FlyTo(Vector3 start, Vector3 end, float duration, float targetScale = 1f, float startScale = 1f, RectTransform targetSlot = null)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
                _rectTransform.anchoredPosition = Vector3.Lerp(start, end, t);
                _rectTransform.localScale = Vector3.one * Mathf.Lerp(startScale, targetScale, t);
                yield return null;
            }
            _rectTransform.anchoredPosition = end;
            _rectTransform.localScale = Vector3.one * targetScale;
        }
    }
}
