using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using GamePlay.Data;

namespace GamePlay.Items
{
    public class IncreaseElement : MonoBehaviour
    {
        [SerializeField] private UIGradient gradient;
        [SerializeField] private Slider slider;
        [SerializeField] private Image icon;
        [SerializeField] private Image iconBackground;

        [SerializeField] private SpriteCardTypeData spriteCardTypeData;
        [SerializeField] private StatsUpgradeIcon statsUpgradeIcon;
        [SerializeField] private BackgroundGradientData bgGradientData;
        [SerializeField] private GameObject LockImage;
        [SerializeField] private GameObject UnlockImage;

        [SerializeField] private TextMeshProUGUI goldText;

        private StatModifierData _statData;
        private IncreaseElementData elementData;
        private readonly CapacityIncreaseGateData _cachedGateStatData = new CapacityIncreaseGateData();
        private readonly List<IncreaseElementData> _cachedElementDataList = new List<IncreaseElementData>(1);
        private Coroutine _revealRoutine;

        public int GoldCost => elementData != null ? elementData.Cost : 0;

        private int m_levelCard;
        private bool _isActiveVisual;

        public StatModifierData StatData => _statData;
        public int LevelCard => m_levelCard;
        public IncreaseElementData ElementData => elementData;
        public bool IsEligible(int gold)
        {
            if (elementData == null)
            {
                return false;
            }

            int nextCost = GetNextUpgradeCost();
            return nextCost != int.MaxValue && gold >= nextCost;
        }

        public int GetNextUpgradeCost()
        {
            return GetUpgradeCostForLevel(m_levelCard);
        }

        public int GetUpgradeCostForLevel(int level)
        {
            if (elementData == null) return int.MaxValue;
            if (IsLevelMaxed(level)) return int.MaxValue;

            int currentLevel = Mathf.Max(0, level);
            int baseCost = Mathf.Max(0, elementData.Cost);
            int stepCost = Mathf.Max(0, elementData.UpgradeRequire);

            return baseCost + (stepCost * currentLevel);
        }

        public bool IsMaxLevel()
        {
            if (elementData == null) return false;
            return IsLevelMaxed(m_levelCard) || GetUpgradeCostForLevel(m_levelCard) == int.MaxValue;
        }

        private bool IsLevelMaxed(int level)
        {
            if (spriteCardTypeData == null || spriteCardTypeData.spriteCards == null || spriteCardTypeData.spriteCards.Count <= 0)
            {
                return false;
            }

            int maxLevel = spriteCardTypeData.spriteCards.Count - 1;
            return level >= maxLevel;
        }

        private void Awake()
        {
            TryAutoResolveLockVisuals();
            SetNormalVisual();
        }

        private void SetGradient(GradientColor gradientColor)
        {
            gradient?.Set(gradientColor.from, gradientColor.to);
        }

        private bool _isRevealing;

        private bool ShouldUseActiveGradientAndUnlock()
        {
            return _isActiveVisual || _isRevealing || m_levelCard > 0 || IsMaxLevel();
        }

        private void ApplyVisualState()
        {
            if (bgGradientData != null)
            {
                bool useActiveGradient = ShouldUseActiveGradientAndUnlock();
                var targetGradient = useActiveGradient ? bgGradientData.Active : bgGradientData.Normal;
                SetGradient(targetGradient);
            }

            RefreshLockVisual();
        }

        public void SetActiveVisual()
        {
            _isActiveVisual = true;
            ApplyVisualState();
        }

        [ContextMenu("Set InActive Visual")]
        public void SetNormalVisual()
        {
            _isActiveVisual = false;
            ApplyVisualState();
        }

        public void InitProgress(int maxGold)
        {
            if (slider == null) return;

            if (maxGold == int.MaxValue || IsMaxLevel())
            {
                slider.minValue = 0f;
                slider.maxValue = 1f;
                slider.value = 1f;
                return;
            }

            slider.minValue = 0f;
            slider.maxValue = Mathf.Max(1f, maxGold);
            slider.value = 0f;
        }

        public void RefreshByLevelCard()
        {
            if (_statData == null) return;

            var value = elementData != null
                ? elementData.Value + (elementData.ValueUpgrade * (m_levelCard - 1))
                : 0;

            StatData.Value = value;
        }

        public void SetElementData(IncreaseElementData data)
        {
            elementData = data;
            if (elementData == null) return;

            _cachedElementDataList.Clear();
            _cachedElementDataList.Add(elementData);
            _cachedGateStatData.Type = elementData.Type;
            _cachedGateStatData.Value = elementData.Value;
            _cachedGateStatData.UpgradeSteps = 0;
            _cachedGateStatData.ElementDataList = _cachedElementDataList;
            _statData = _cachedGateStatData;

            m_levelCard = data.StartLevel;
            RefreshCostLabel();
            if (spriteCardTypeData != null && spriteCardTypeData.TryGetSprite(m_levelCard, out var spriteBackground))
                iconBackground.sprite = spriteBackground.Unknown;
            if (icon != null)
                icon.enabled = false;

            ApplyVisualState();
        }

        public void UpdateProgress(int remainingGold)
        {
            if (slider != null)
            {
                if (IsMaxLevel())
                {
                    slider.value = slider.maxValue;
                }
                else
                {
                    slider.value = Mathf.Clamp(remainingGold, slider.minValue, slider.maxValue);
                }
            }
        }

        public void UpdateLevelCard(int level)
        {
            if (m_levelCard >= level) return;
            m_levelCard = level;

            if (icon != null)
            {
                icon.enabled = false;
            }

            if (iconBackground != null)
            {
                if (spriteCardTypeData != null && spriteCardTypeData.TryGetSprite(level, out var spriteBackground))
                    iconBackground.sprite = spriteBackground.Unknown; // spriteBackground.Normal;
                else iconBackground.enabled = false;
            }

            RefreshCostLabel();
            if (IsMaxLevel() && slider != null)
            {
                slider.minValue = 0f;
                slider.maxValue = 1f;
                slider.value = 1f;
            }
            ApplyVisualState();
        }

        public void ShowGoldDrainFeedback()
        {
            SetActiveVisual();
        }

        private void RefreshLockVisual()
        {
            bool isUnlocked = ShouldUseActiveGradientAndUnlock();

            if (LockImage != null)
            {
                LockImage.SetActive(!isUnlocked);
            }

            if (UnlockImage != null)
            {
                UnlockImage.SetActive(isUnlocked);
            }
        }

        private void TryAutoResolveLockVisuals()
        {
            if (LockImage == null)
            {
                LockImage = FindChildByNameContains("Lock_Image");
            }

            if (UnlockImage == null)
            {
                UnlockImage = FindChildByNameContains("Unlock_Image");
            }
        }

        private GameObject FindChildByNameContains(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            var transforms = GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < transforms.Length; i++)
            {
                var child = transforms[i];
                if (child == null || child == transform)
                {
                    continue;
                }

                if (child.name.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return child.gameObject;
                }
            }

            return null;
        }

        private void RefreshCostLabel()
        {
            if (goldText == null)
            {
                return;
            }

            int nextCost = GetNextUpgradeCost();
            goldText.text = nextCost == int.MaxValue ? "MAX" : nextCost.ToString();
        }

        private Action _onRevealComplete;

        public void PlayRevealAnimation(float duration, Action onComplete = null)
        {
            if (_revealRoutine != null)
            {
                StopCoroutine(_revealRoutine);
                _revealRoutine = null;
            }

            _onRevealComplete = onComplete;
            _isRevealing = true;
            ApplyVisualState();
            _revealRoutine = StartCoroutine(CoPlayRevealAnimation(duration));
        }

        private System.Collections.IEnumerator CoPlayRevealAnimation(float duration)
        {
            float halfDur = Mathf.Max(0.05f, duration * 0.5f);
            float elapsed = 0f;

            while (elapsed < halfDur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / halfDur));
                transform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(0f, 90f, t), 0f);
                yield return null;
            }

            if (iconBackground != null && spriteCardTypeData != null)
            {
                if (spriteCardTypeData.TryGetSprite(m_levelCard, out var spriteCard))
                    iconBackground.sprite = spriteCard.Normal;
            }

            if (icon != null)
            {
                Sprite iconSprite = null;
                if (elementData != null && elementData.BuffDef != null && elementData.BuffDef.Icon != null)
                {
                    iconSprite = elementData.BuffDef.Icon;
                }
                else if (statsUpgradeIcon != null && elementData != null)
                {
                    iconSprite = statsUpgradeIcon.GetIcon(elementData.Type);
                }

                if (iconSprite != null)
                {
                    icon.sprite = iconSprite;
                    icon.enabled = true;
                }
            }

            elapsed = 0f;
            while (elapsed < halfDur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / halfDur));
                transform.localRotation = Quaternion.Euler(0f, Mathf.Lerp(90f, 0f, t), 0f);
                yield return null;
            }

            transform.localRotation = Quaternion.identity;
            _isRevealing = false;
            _revealRoutine = null;
            ApplyVisualState();
            var callback = _onRevealComplete;
            _onRevealComplete = null;
            callback?.Invoke();
        }

        private void OnDisable()
        {
            if (_revealRoutine != null)
            {
                StopCoroutine(_revealRoutine);
                _revealRoutine = null;
            }

            _isRevealing = false;
            transform.localRotation = Quaternion.identity;
            var callback = _onRevealComplete;
            _onRevealComplete = null;
            callback?.Invoke();
        }
    }
}
