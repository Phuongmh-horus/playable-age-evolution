using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Pools;
using DG.Tweening;
using GamePlay.Effects;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public class CurrencyAmountText : MonoBehaviour
{
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Image goldIcon;
    [SerializeField] private string format = "{0}";
    [SerializeField] private bool useThousandsSeparator = true;
    [SerializeField] private CurrencyType currencyKind = CurrencyType.Gold;

    [Header("Gain Animation")]
    [SerializeField] private bool animateOnGoldGain = true;
    [SerializeField] private RectTransform gainIconPrefab;
    [SerializeField] private int gainBurstCount = 6;
    [SerializeField] private float gainBurstDuration = 0.5f;
    [SerializeField] private Vector2 gainBurstSpread = new Vector2(70f, 35f);
    [SerializeField] private Vector3 worldSourceOffset = new Vector3(0f, 0.6f, 0f);
    [SerializeField] private Canvas animationCanvas;
    [SerializeField] private RectTransform animationRoot;

    [Header("Coin Drop Item")]
    [SerializeField] private Transform coinDropItemPrefab;
    [SerializeField] private int prewarmCount = 10;

    public static CurrencyAmountText Instance { get; private set; }

    private readonly List<Image> iconPool = new List<Image>(8);
    private readonly List<Image> _iconBurstBuffer = new List<Image>(16);
    private int lastAmount = int.MinValue;
    private Camera _cachedMainCamera;
    private bool _coinDropPoolPrewarmed;

    private void Awake()
    {
        if (currencyKind == CurrencyType.Gold)
        {
            Instance = this;
        }
        if (goldText == null)
        {
            goldText = GetComponent<TMP_Text>();
        }

        if (goldText == null)
        {
            goldText = GetComponentInChildren<TMP_Text>(true);
        }
        if (goldIcon == null)
        {
            goldIcon = GetComponent<Image>();
        }

        if (goldIcon == null)
        {
            goldIcon = GetComponentInChildren<Image>(true);
        }

        RegisterCoinDropPool();
    }

    private Tween _initializeTween;

    private void OnEnable()
    {
        _initializeTween?.Kill();
        _initializeTween = DOVirtual.DelayedCall(0.05f, () =>
        {
            if (this == null) return;
            Subscribe();
            RefreshFromManager();
            _initializeTween = null;
        });
    }

    private void OnDisable()
    {
        _initializeTween?.Kill();
        _initializeTween = null;
        _spendCountTween?.Kill();
        Unsubscribe();
    }

    private void Subscribe()
    {
        var manager = GameplayManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.OnCurrencyChanged -= HandleCurrencyChanged;
        manager.OnCurrencyChanged += HandleCurrencyChanged;
    }

    private void Unsubscribe()
    {
        var manager = GameplayManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.OnCurrencyChanged -= HandleCurrencyChanged;
    }

    private void RefreshFromManager()
    {
        var manager = GameplayManager.Instance;
        if (manager == null)
        {
            return;
        }

        HandleAmountChanged(manager.GetCurrency(currencyKind), Vector3.zero);
    }

    private void HandleCurrencyChanged(CurrencyType type, int amount, Vector3 worldPosition)
    {
        if (type != currencyKind) return;
        HandleAmountChanged(amount, worldPosition);
    }

    private void HandleAmountChanged(int amount, Vector3 worldPosition)
    {
        if (goldText == null)
        {
            return;
        }

        bool canAnimateGain = animateOnGoldGain &&
                              goldIcon != null &&
                              lastAmount != int.MinValue &&
                              amount > lastAmount;

        bool canAnimateSpend = lastAmount != int.MinValue && amount < lastAmount;

        if (canAnimateGain)
        {
            PlayGainAnimation(amount, worldPosition, UpdateTextDisplay);
        }
        else if (canAnimateSpend)
        {
            PlaySpendCountAnimation(lastAmount, amount, 0.45f);
        }
        else
        {
            UpdateTextDisplay(amount);
        }
    }

    private Tween _spendCountTween;
    private void PlaySpendCountAnimation(int fromAmount, int toAmount, float duration)
    {
        _spendCountTween?.Kill();
        lastAmount = toAmount;
        _spendCountTween = DOVirtual.Int(fromAmount, toAmount, duration, val =>
        {
            if (goldText != null)
            {
                goldText.text = val.ToString();
            }
        })
        .SetEase(Ease.OutQuad)
        .OnComplete(() =>
        {
            UpdateTextDisplay(toAmount);
        });
    }

    public void PlaySpendCoinsAnimation(Vector3 targetWorldPosition, int count = 10, float duration = 0.75f, Action onComplete = null)
    {
        Vector3 defaultStart = GameplayManager.Instance?.ActiveArmy != null
            ? GameplayManager.Instance.ActiveArmy.transform.position
            : targetWorldPosition - Vector3.forward * 5f;
        PlaySpendCoinsAnimation(targetWorldPosition, defaultStart, count, duration, onComplete);
    }

    public void PlaySpendCoinsAnimation(Vector3 targetWorldPosition, Vector3 startWorldPosition, int count = 15, float duration = 0.75f, Action onComplete = null)
    {
        AnimateSpend3DOrUI(targetWorldPosition, startWorldPosition, count, duration, onComplete);
    }

    private void AnimateSpend3DOrUI(Vector3 targetWorldPosition, Vector3 startWorldPosition, int count, float duration, Action onComplete)
    {
        if (coinDropItemPrefab != null && startWorldPosition != Vector3.zero)
        {
            RegisterCoinDropPool();
            int burstCount = Mathf.Max(1, count);
            SoundManager.Instance?.PlayOneShot(AudioClipName.SFX_FlyCoin);
            GamePlay.Effects.CoinDropItemFlyEffect.SpawnAndFly(coinDropItemPrefab, startWorldPosition, () => targetWorldPosition, burstCount, duration, 2.0f, onComplete);
            return;
        }

        AnimateSpendUI(targetWorldPosition, count, duration, onComplete);
    }

    private void AnimateSpendUI(Vector3 targetWorldPosition, int count, float duration, Action onComplete)
    {
        if (animationCanvas == null || goldIcon == null)
        {
            onComplete?.Invoke();
            return;
        }

        Canvas canvas = animationCanvas;
        RectTransform root = animationRoot != null ? animationRoot : canvas.transform as RectTransform;
        if (root == null)
        {
            onComplete?.Invoke();
            return;
        }

        Camera sourceCamera = GetMainCamera();
        if (sourceCamera == null)
        {
            onComplete?.Invoke();
            return;
        }

        Vector3 targetScreen = sourceCamera.WorldToScreenPoint(targetWorldPosition);
        if (targetScreen.z <= 0f)
        {
            targetScreen = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 10f);
        }

        Camera eventCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? GetMainCamera() : null;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, targetScreen, eventCamera, out Vector2 endLocal))
        {
            onComplete?.Invoke();
            return;
        }

        Vector2 startLocal = root.InverseTransformPoint(goldIcon.rectTransform.position);
        int burstCount = Mathf.Max(1, count);
        _iconBurstBuffer.Clear();
        for (int i = 0; i < burstCount; i++)
        {
            Image icon = GetOrCreateIcon(root);
            if (icon != null)
            {
                _iconBurstBuffer.Add(icon);
            }
        }

        if (_iconBurstBuffer.Count > 0)
        {
            SoundManager.Instance?.PlayOneShot(AudioClipName.SFX_FlyCoin);
            AnimateIconsBurst(_iconBurstBuffer, startLocal, endLocal, duration, onComplete);
        }
        else
        {
            onComplete?.Invoke();
        }
    }

    private void UpdateTextDisplay(int amount)
    {
        if (goldText == null)
        {
            return;
        }

        string value = useThousandsSeparator ? amount.ToString("N0") : amount.ToString();
        goldText.text = string.Format(format, value);
        lastAmount = amount;
    }

    private void PlayGainAnimation(int newAmount, Vector3 worldPosition, Action<int> onComplete = null)
    {
        if (goldText == null || animationCanvas == null)
        {
            onComplete?.Invoke(newAmount);
            return;
        }

        Canvas canvas = animationCanvas;
        RectTransform root = animationRoot != null ? animationRoot : canvas.transform as RectTransform;
        if (root == null)
        {
            onComplete?.Invoke(newAmount);
            return;
        }

        Camera sourceCamera = GetMainCamera();
        if (sourceCamera == null)
        {
            onComplete?.Invoke(newAmount);
            return;
        }

        Vector3 sourceScreen = sourceCamera.WorldToScreenPoint(worldPosition + worldSourceOffset);
        if (sourceScreen.z <= 0f)
        {
            sourceScreen = new Vector3(Screen.width * 0.5f, Screen.height * 0.2f, 5f);
        }

        Camera eventCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? GetMainCamera() : null;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, sourceScreen, eventCamera, out Vector2 startLocal))
        {
            onComplete?.Invoke(newAmount);
            return;
        }

        Vector2 endLocal = root.InverseTransformPoint(goldIcon.rectTransform.position);
        int burstCountUI = Mathf.Max(1, gainBurstCount);
        _iconBurstBuffer.Clear();
        for (int i = 0; i < burstCountUI; i++)
        {
            Image icon = GetOrCreateIcon(root);
            if (icon != null)
            {
                _iconBurstBuffer.Add(icon);
            }
        }

        if (_iconBurstBuffer.Count > 0)
        {
            SoundManager.Instance?.PlayOneShot(AudioClipName.SFX_FlyCoin);
            AnimateIconsBurst(_iconBurstBuffer, startLocal, endLocal, gainBurstDuration, () => onComplete?.Invoke(newAmount));
        }
        else
        {
            onComplete?.Invoke(newAmount);
        }
    }

    public Vector3 GetGoldIconWorldPos(Vector3 referenceWorldPos)
    {
        Camera cam = GetMainCamera();
        if (cam == null || goldIcon == null)
        {
            return referenceWorldPos + Vector3.up * 5f;
        }

        Vector3 screenPos = cam.WorldToScreenPoint(goldIcon.transform.position);
        float depth = Mathf.Max(18f, cam.WorldToScreenPoint(referenceWorldPos).z + 5f);
        return cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
    }

    private void AnimateIconsBurst(List<Image> icons, Vector2 startLocal, Vector2 endLocal, float customDuration = -1f, Action onComplete = null)
    {
        if (icons == null || icons.Count == 0)
        {
            onComplete?.Invoke();
            return;
        }

        int count = icons.Count;
        var controls = new Vector2[count];
        var rects = new RectTransform[count];

        for (int i = 0; i < count; i++)
        {
            Image icon = icons[i];
            if (icon == null)
            {
                continue;
            }

            RectTransform iconRect = icon.rectTransform;
            rects[i] = iconRect;
            iconRect.anchoredPosition = startLocal;
            iconRect.localScale = Vector3.one;

            Vector2 randomOffset = new Vector2(
                UnityEngine.Random.Range(-gainBurstSpread.x, gainBurstSpread.x),
                UnityEngine.Random.Range(0f, gainBurstSpread.y));
            controls[i] = Vector2.Lerp(startLocal, endLocal, 0.5f) + randomOffset;

            icon.gameObject.SetActive(true);
        }

        float actualDuration = customDuration > 0f ? customDuration : Mathf.Max(0.05f, gainBurstDuration);

        DOVirtual.Float(0f, 1f, actualDuration, t =>
        {
            if (this == null) return;
            float easeT = t * t * (3f - 2f * t);

            for (int i = 0; i < count; i++)
            {
                RectTransform iconRect = rects[i];
                if (iconRect == null)
                {
                    continue;
                }

                Vector2 control = controls[i];
                Vector2 p0p1 = Vector2.Lerp(startLocal, control, easeT);
                Vector2 p1p2 = Vector2.Lerp(control, endLocal, easeT);
                iconRect.anchoredPosition = Vector2.Lerp(p0p1, p1p2, easeT);
            }
        })
        .SetEase(Ease.Linear)
        .OnComplete(() =>
        {
            if (this == null) return;
            for (int i = 0; i < count; i++)
            {
                RectTransform iconRect = rects[i];
                if (iconRect == null)
                {
                    continue;
                }

                iconRect.anchoredPosition = endLocal;
                iconRect.gameObject.SetActive(false);
            }
            onComplete?.Invoke();
        });
    }

    private Camera GetMainCamera()
    {
        if (!IsCameraUsable(_cachedMainCamera))
        {
            _cachedMainCamera = Camera.main;
        }

        return _cachedMainCamera;
    }

    private static bool IsCameraUsable(Camera camera)
    {
        return camera != null && camera.enabled && camera.gameObject.activeInHierarchy;
    }

    private Image GetOrCreateIcon(RectTransform parent)
    {
        for (int i = 0; i < iconPool.Count; i++)
        {
            Image pooled = iconPool[i];
            if (pooled == null || pooled.gameObject.activeSelf)
            {
                continue;
            }

            pooled.rectTransform.SetParent(parent, false);
            return pooled;
        }

        RectTransform iconRect = null;
        if (gainIconPrefab != null)
        {
            iconRect = Instantiate(gainIconPrefab, parent, false);
        }
        else
        {
            var go = new GameObject("GoldGainIcon", typeof(RectTransform), typeof(Image));
            iconRect = go.GetComponent<RectTransform>();
            iconRect.sizeDelta = new Vector2(50f, 50f);
            var img = go.GetComponent<Image>();
            if (goldIcon != null) img.sprite = goldIcon.sprite;
        }
        iconRect.name = "GoldGainIcon";

        Image icon = iconRect.GetComponent<Image>();
        if (icon == null)
        {
            icon = iconRect.gameObject.AddComponent<Image>();
        }

        icon.raycastTarget = false;
        icon.gameObject.SetActive(false);
        iconPool.Add(icon);
        return icon;
    }

    public void RegisterCoinDropPool()
    {
        if (coinDropItemPrefab == null || _coinDropPoolPrewarmed || !Application.isPlaying)
        {
            return;
        }

        PoolSystem.Prewarm(coinDropItemPrefab, Mathf.Max(1, prewarmCount));
        _coinDropPoolPrewarmed = true;
    }
}
