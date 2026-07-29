using System;
using System.Collections;
using System.Collections.Generic;
using GamePlay.CardSystem;
using GamePlay.Characters;
using GamePlay.ComponentSystems;
using GamePlay.Map;
using DG.Tweening;
using UnityEngine;

namespace GamePlay.Items
{
    public class CapacityIncreaseGate : StatModifierItem<CapacityIncreaseGateData>
    {
        [Header("Spawn Settings")]
        [SerializeField] private Transform[] slots;

        [Header("Playable Options")]
        [Tooltip("Nếu gate đã full slot thì có nuốt (despawn) belt không?")]
        [SerializeField] private bool despawnBeltWhenFull = true;
        [Tooltip("Force gate đầu tiên ưu tiên mở Explosion Shot. Các gate sau chỉ lấy Explosion Shot khi các buff card khác đã hết upgrade.")]
        [SerializeField] private bool forceFirstGateExplosionShot = true;

        [Header("Gold Gate Settings")]
        [SerializeField] private List<IncreaseElement> increaseElements;
        [Header("Stretch & Bullet Time Settings")]
        [SerializeField] private Transform mainRoad;
        [SerializeField] private Transform enterTrigger;
        [SerializeField] private Transform exitTrigger;
        [SerializeField] private Transform coinFlyTrigger;
        [SerializeField] private Transform prepareExitTrigger;
        [SerializeField] private Transform exitCameraTrigger;
        [SerializeField] private Transform clearTrigger;
        [SerializeField] private float lengthPerStep = 20f;
        [SerializeField] private float stepAnimationDuration = 0.25f;
        [SerializeField] private float slowdownRatio = 0.55f;
        [SerializeField] private float bulletTimeDuration = 1f;

        [Header("Tele Settings")]
        [SerializeField] private Transform coinFlyTarget;
        [SerializeField] private GameObject teleEnterGate;
        [SerializeField] private GameObject teleExitGate;
        [SerializeField] private GameObject cellCanvas;

        [Header("Visual Spend Settings")]
        [Tooltip("How long the logical spend resolution is expected to take before the visual replay begins.")]
        [SerializeField] private float spendResolveDuration = 0.12f;
        [Tooltip("Minimum interval between visual spend updates while player is inside the gate")]
        [SerializeField] private float spendUpdateInterval = 0.01f;

        [Header("Audio Settings")]
        [SerializeField] private AudioSource sfxAmbience;
        [SerializeField] private AudioSource sfxExtend;



        private readonly Dictionary<int, List<CharacterUnit>> _beltUnits = new Dictionary<int, List<CharacterUnit>>();
        private readonly Dictionary<IncreaseElement, int> _upgradeByElementBuffer = new Dictionary<IncreaseElement, int>(8);
        private readonly Dictionary<IncreaseElement, int> _startLevelByElementBuffer = new Dictionary<IncreaseElement, int>(8);
        private readonly HashSet<IncreaseElement> _exhaustedElementsBuffer = new HashSet<IncreaseElement>();
        private readonly List<UpgradeResolution> _upgradeResolutionBuffer = new List<UpgradeResolution>(8);
        private readonly List<VisualSpendPhase> _visualSpendPlan = new List<VisualSpendPhase>(32);

        private static bool _hasConsumedForcedExplosionGate;

        private EffectComponent _gateEffectComponent;
        private Transform _elementsContainer;
        private Transform _playerTransform;
        private Coroutine _visualSpendRoutine;
        private IncreaseElement _activeElement;

        private int _beltUnitCount;
        private int _processedVisualGold;
        private int _plannedRoadExtensionCount;
        private int _visualPhaseIndex;

        private bool _hasCollided;
        private bool _passedEnterTrigger;
        private bool _passedExitTrigger;
        private bool _coinFlyTriggered;
        private bool _exitCameraTriggered;
        private bool _prepareExitTriggered;
        private bool _passedClearTrigger;
        private bool _hasFinishedUpgrades;

        private float _currentRoadLengthOffset;
        private float _initialPlayerElementOffsetZ;
        private float _spendStartZ;
        private float _accumulatedGoldToSpend;

        private struct UpgradeResolution
        {
            public IncreaseElement Element;
            public int UpgradeLevels;

            public UpgradeResolution(IncreaseElement element, int upgradeLevels)
            {
                Element = element;
                UpgradeLevels = upgradeLevels;
            }
        }

        private struct VisualSpendPhase
        {
            public IncreaseElement Element;
            public int UpgradeCost;
            public int ProgressAtStart;
            public int ProgressAtEnd;
            public int CumulativeStart;
            public int CumulativeEnd;
            public bool CompletesUpgrade;
            public int ResultLevel;
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            Data.Type = StatType.Character;
            if (_entityType == Entities.EntityType.None)
            {
                _entityType = Entities.EntityType.CapacityGate;
            }
        }
#endif

        public override void Initialize()
        {
            if (slowdownRatio < 0.45f) slowdownRatio = 0.55f;
            if (spendResolveDuration > 0.15f) spendResolveDuration = 0.12f;
            if (spendUpdateInterval > 0.015f) spendUpdateInterval = 0.01f;

            _gateEffectComponent = GetComponent<EffectComponent>();
            _hasCollided = false;
            _passedEnterTrigger = false;
            _passedExitTrigger = false;
            _coinFlyTriggered = false;
            _prepareExitTriggered = false;
            _passedClearTrigger = false;
            _exitCameraTriggered = false;
            _hasFinishedUpgrades = false;
            _currentRoadLengthOffset = 0f;
            _processedVisualGold = 0;
            _plannedRoadExtensionCount = 0;
            _visualPhaseIndex = 0;
            _spendStartZ = 0f;
            _accumulatedGoldToSpend = 0f;
            _visualSpendPlan.Clear();
            _visualSpendRoutine = null;
            _activeElement = null;
            if (cellCanvas != null)
            {
                cellCanvas.SetActive(false);
            }
            _elementsContainer = (increaseElements != null && increaseElements.Count > 0 && increaseElements[0] != null)
                ? increaseElements[0].transform.parent
                : null;

            // EnsureGateSetup();

            if (colliderSize.x <= 0f || colliderSize.y <= 0f || colliderSize.z <= 0f)
            {
                colliderSize = new Vector3(5f, 5f, 5f);
            }

            ApplyDepthToTexts();
            ClearBelts();

            if (Data != null && Data.ElementDataList != null && increaseElements != null)
            {
                int count = Mathf.Min(Data.ElementDataList.Count, increaseElements.Count);
                for (int i = 0; i < count; i++)
                {
                    if (increaseElements[i] != null)
                    {
                        increaseElements[i].SetElementData(Data.ElementDataList[i]);
                    }
                }
            }

            base.Initialize();
        }

        private void Update()
        {
            if (_playerTransform == null)
            {
                if (GameplayManager.Instance != null)
                {
                    _playerTransform = GameplayManager.Instance.PlayerTransform;
                }
                if (_playerTransform == null)
                {
                    return;
                }
            }

            float playerZ = _playerTransform.position.z;

            if (_passedEnterTrigger && !_passedExitTrigger && _elementsContainer != null)
            {
                Vector3 pos = _elementsContainer.position;
                pos.z = playerZ - _initialPlayerElementOffsetZ;
                _elementsContainer.position = pos;
            }

            if (!_coinFlyTriggered && coinFlyTrigger != null && playerZ >= coinFlyTrigger.position.z)
            {
                _coinFlyTriggered = true;
                CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.SpaceGate, CameraFollow.TransitionMode.Smooth);
                StartCoinFlyAndFadeEnter();
            }

            if (!_passedEnterTrigger && enterTrigger != null && playerZ >= enterTrigger.position.z)
            {
                _passedEnterTrigger = true;
                PlayGateSfx(sfxAmbience);

                if (_gateEffectComponent != null)
                {
                    _gateEffectComponent.StopEffect(EffectType.Land);
                    _gateEffectComponent.StopAllAudio();
                }
                else if (Pack.Effector != null)
                {
                    Pack.Effector.StopEffect(EffectType.Land);
                    if (Pack.Effector is EffectComponent effComp)
                    {
                        effComp.StopAllAudio();
                    }
                }

                if (!_coinFlyTriggered)
                {
                    _coinFlyTriggered = true;
                    StartCoinFlyAndFadeEnter();
                }

                if (_elementsContainer != null)
                {
                    _initialPlayerElementOffsetZ = playerZ - _elementsContainer.position.z;
                }

                GameplayManager.Instance.ActiveArmy?.SetIntroRun();
                Time.timeScale = slowdownRatio;
                _spendStartZ = enterTrigger != null ? enterTrigger.position.z : playerZ;
                if (cellCanvas != null)
                {
                    cellCanvas.SetActive(true);
                }

                if (_plannedRoadExtensionCount > 0)
                {
                    ExtendMainRoadSteps(_plannedRoadExtensionCount);
                }

                StartVisualSpendRoutine();
            }

            if (!_prepareExitTriggered && prepareExitTrigger != null && playerZ > prepareExitTrigger.position.z)
            {
                _prepareExitTriggered = true;
                FadeTeleGate(teleExitGate);
            }

            if (!_passedExitTrigger && exitTrigger != null && playerZ >= exitTrigger.position.z)
            {
                _passedExitTrigger = true;
                TriggerExitRoutine();
            }

            if (!_exitCameraTriggered && exitCameraTrigger != null && playerZ > exitCameraTrigger.position.z)
            {
                _exitCameraTriggered = true;
                CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.FollowPlayer, CameraFollow.TransitionMode.Smooth);
            }

            if (!_passedClearTrigger && clearTrigger != null && playerZ > clearTrigger.position.z)
            {
                DestroySelfAndPreviousSegment();
                enabled = false;
            }
        }

        private void FadeTeleGate(GameObject teleGate)
        {
            if (teleGate == null)
            {
                return;
            }

            var particleSystems = teleGate.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var ps in particleSystems)
            {
                if (ps != null)
                {
                    ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }
            }

            var renderers = teleGate.GetComponentsInChildren<Renderer>();
            foreach (var r in renderers)
            {
                if (r == null || r is ParticleSystemRenderer || r.material == null)
                {
                    continue;
                }

                if (r.material.HasProperty("_Color"))
                {
                    r.material.DOFade(0f, 0.5f);
                }
                else if (r.material.HasProperty("_TintColor"))
                {
                    Color c = r.material.GetColor("_TintColor");
                    r.material.DOColor(new Color(c.r, c.g, c.b, 0f), "_TintColor", 0.5f);
                }
                else if (r.material.HasProperty("_BaseColor"))
                {
                    Color c = r.material.GetColor("_BaseColor");
                    r.material.DOColor(new Color(c.r, c.g, c.b, 0f), "_BaseColor", 0.5f);
                }
            }
        }

        private void TriggerExitRoutine()
        {
            GameplayManager.Instance.ActiveArmy?.SetActive();
            Time.timeScale = 1f;
            CompleteVisualSpendPlan();
            FinishUpgrades();
        }

        private void DestroySelfAndPreviousSegment()
        {
            Destroy(gameObject);
        }

        private void ExtendMainRoadSteps(int stepCount)
        {
            if (mainRoad == null || stepCount <= 0)
            {
                return;
            }

            float totalLength = lengthPerStep * stepCount;
            float duration = stepAnimationDuration * Mathf.Max(1, stepCount);

            Sequence seq = DOTween.Sequence();
            seq.Join(mainRoad.DOScaleZ(mainRoad.localScale.z + totalLength, duration).SetEase(Ease.OutQuad));
            PlayGateSfx(sfxExtend);
            if (exitTrigger != null)
            {
                seq.Join(exitTrigger.DOLocalMoveZ(exitTrigger.localPosition.z + totalLength, duration).SetEase(Ease.OutQuad));
            }

            var mapGen = FindObjectOfType<MapGenerator>();
            if (mapGen != null)
            {
                var segments = mapGen.GetActiveSegments();
                int mySegIndex = -1;
                for (int i = 0; i < segments.Count; i++)
                {
                    if (transform.IsChildOf(segments[i].Transform))
                    {
                        mySegIndex = i;
                        break;
                    }
                }

                if (mySegIndex >= 0 && mySegIndex + 1 < segments.Count)
                {
                    float pullbackOffset = 0f;
                    if (increaseElements != null && increaseElements.Count >= 3)
                    {
                        pullbackOffset += 4.5f;
                    }
                    // else if (stepCount >= 5)
                    // {
                    //     pullbackOffset += 1f;
                    // }

                    for (int i = mySegIndex + 1; i < segments.Count; i++)
                    {
                        var seg = segments[i];
                        if (seg != null && seg.Transform != null)
                        {
                            seq.Join(seg.Transform.DOMoveZ(seg.Transform.position.z + totalLength - pullbackOffset, duration).SetEase(Ease.OutQuad));
                        }
                    }
                }
            }

            _currentRoadLengthOffset += totalLength;
        }

        // private void EnsureGateSetup()
        // {
        //     if (increaseElements == null)
        //     {
        //         increaseElements = new List<IncreaseElement>();
        //     }

        //     if (Data == null)
        //     {
        //         Data = new CapacityIncreaseGateData();
        //     }
        //     Data.Type = StatType.Character;

        //     if (Data.ElementDataList == null || Data.ElementDataList.Count == 0)
        //     {
        //         Data.ElementDataList = new List<IncreaseElementData>
        //         {
        //             new IncreaseElementData { Type = StatType.Character, Value = 1, ValueUpgrade = 1, StartLevel = 0, Cost = 30, UpgradeRequire = 50 },
        //             new IncreaseElementData { Type = StatType.Damage, Value = 10, ValueUpgrade = 5, StartLevel = 0, Cost = 30, UpgradeRequire = 35 }
        //         };
        //     }
        // }

        private void ApplyDepthToTexts()
        {
            var texts = GetComponentsInChildren<TMPro.TMP_Text>(true);
            if (texts == null || texts.Length == 0)
            {
                return;
            }

            MaterialPropertyBlock mbp = new MaterialPropertyBlock();
            foreach (var t in texts)
            {
                if (t == null)
                {
                    continue;
                }

                t.isOverlay = false;
                t.ForceMeshUpdate();

                var renderer = t.GetComponent<Renderer>();
                if (renderer == null)
                {
                    continue;
                }

                renderer.GetPropertyBlock(mbp);
                mbp.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.LessEqual);
                renderer.SetPropertyBlock(mbp);
                renderer.sortingOrder = 0;

                var shared = renderer.sharedMaterial;
                if (shared != null && shared.renderQueue != 3000)
                {
                    shared.renderQueue = 3000;
                }
            }
        }

        private void ClearBelts()
        {
            _beltUnitCount = 0;
            foreach (var subList in _beltUnits.Values)
            {
                if (subList == null)
                {
                    continue;
                }

                for (int j = 0; j < subList.Count; j++)
                {
                    var unit = subList[j];
                    if (unit == null)
                    {
                        continue;
                    }

                    unit.Transform.parent = null;
                    unit.Transform.localScale = Vector3.one;
                    unit.Despawn();
                }

                subList.Clear();
            }
            _beltUnits.Clear();
        }

        protected override void HandleWheelCollision()
        {
        }

        private void StartCoinFlyAndFadeEnter()
        {
            FadeTeleGate(teleEnterGate);

            int gold = GameplayManager.Instance.GetCurrency(CurrencyType.Gold);
            if (gold <= 0)
            {
                return;
            }

            if (CurrencyAmountText.Instance != null)
            {
                Transform target = coinFlyTarget != null ? coinFlyTarget : (teleEnterGate != null ? teleEnterGate.transform : transform);
                Vector3 armyPos = GameplayManager.Instance?.ActiveArmy != null
                    ? GameplayManager.Instance.ActiveArmy.transform.position
                    : transform.position - Vector3.forward * 5f;
                CurrencyAmountText.Instance.PlaySpendCoinsAnimation(target.position, armyPos, 10, 0.25f);
            }

            if (_gateEffectComponent != null)
            {
                _gateEffectComponent.PlayEffect(EffectType.Land, transform.position, Quaternion.identity, transform);
            }
            else
            {
                Pack.Effector?.PlayEffect(EffectType.Land, transform.position, Quaternion.identity, transform);
            }

            if (increaseElements != null)
            {
                for (int i = 0; i < increaseElements.Count; i++)
                {
                    if (increaseElements[i] != null)
                    {
                        increaseElements[i].SetNormalVisual();
                    }
                }
            }

            bool shouldForceExplosionShot = forceFirstGateExplosionShot && !_hasConsumedForcedExplosionGate;
            if (shouldForceExplosionShot)
            {
                _hasConsumedForcedExplosionGate = true;
            }

            _activeElement = shouldForceExplosionShot ? GetEligibleExplosionShotElement(gold) : null;
            if (_activeElement == null)
            {
                _activeElement = GetRandomEligibleElement(gold);
            }

            _upgradeByElementBuffer.Clear();
            _startLevelByElementBuffer.Clear();
            _exhaustedElementsBuffer.Clear();
            _upgradeResolutionBuffer.Clear();
            _visualSpendPlan.Clear();
            _processedVisualGold = 0;
            _visualPhaseIndex = 0;
            _plannedRoadExtensionCount = 0;
            _accumulatedGoldToSpend = 0f;
            _hasFinishedUpgrades = false;

            if (_activeElement == null)
            {
                return;
            }

            GameplayManager.Instance.TrySpendCurrency(CurrencyType.Gold, gold);
            BuildSpendPlan(gold, _activeElement);
        }

        private void BuildSpendPlan(int totalGold, IncreaseElement startingElement)
        {
            _visualSpendPlan.Clear();
            _upgradeByElementBuffer.Clear();
            _startLevelByElementBuffer.Clear();
            _exhaustedElementsBuffer.Clear();
            _processedVisualGold = 0;
            _visualPhaseIndex = 0;
            _plannedRoadExtensionCount = 0;

            if (totalGold <= 0 || startingElement == null)
            {
                _accumulatedGoldToSpend = 0f;
                _activeElement = null;
                return;
            }

            int remainingGold = totalGold;
            int cumulativeSpent = 0;
            int currentProgress = 0;
            IncreaseElement currentElement = startingElement;

            if (!TryPreparePlannedElement(currentElement, _exhaustedElementsBuffer, out int nextUpgradeCost))
            {
                _accumulatedGoldToSpend = 0f;
                _activeElement = null;
                return;
            }

            while (remainingGold > 0 && currentElement != null && nextUpgradeCost != int.MaxValue)
            {
                if (!_startLevelByElementBuffer.TryGetValue(currentElement, out int startLevel))
                {
                    startLevel = currentElement.LevelCard;
                    _startLevelByElementBuffer[currentElement] = startLevel;
                }

                int spendToUpgrade = Mathf.Max(0, nextUpgradeCost - currentProgress);
                if (spendToUpgrade <= 0)
                {
                    break;
                }

                int spentThisPhase = Mathf.Min(remainingGold, spendToUpgrade);
                bool completesUpgrade = currentProgress + spentThisPhase >= nextUpgradeCost;
                var phase = new VisualSpendPhase
                {
                    Element = currentElement,
                    UpgradeCost = nextUpgradeCost,
                    ProgressAtStart = currentProgress,
                    ProgressAtEnd = currentProgress + spentThisPhase,
                    CumulativeStart = cumulativeSpent,
                    CumulativeEnd = cumulativeSpent + spentThisPhase,
                    CompletesUpgrade = completesUpgrade,
                    ResultLevel = currentElement.LevelCard
                };

                remainingGold -= spentThisPhase;
                cumulativeSpent += spentThisPhase;

                if (completesUpgrade)
                {
                    _upgradeByElementBuffer.TryGetValue(currentElement, out int upgradedLevels);
                    upgradedLevels++;
                    _upgradeByElementBuffer[currentElement] = upgradedLevels;

                    int resultLevel = startLevel + upgradedLevels;
                    phase.ResultLevel = resultLevel;
                    _visualSpendPlan.Add(phase);

                    currentProgress = 0;
                    nextUpgradeCost = currentElement.GetUpgradeCostForLevel(resultLevel);
                    if (nextUpgradeCost == int.MaxValue)
                    {
                        _plannedRoadExtensionCount++;
                        _exhaustedElementsBuffer.Add(currentElement);
                        currentElement = GetNextEligibleElement(0, _exhaustedElementsBuffer, currentElement);
                        if (!TryPreparePlannedElement(currentElement, _exhaustedElementsBuffer, out nextUpgradeCost))
                        {
                            currentElement = null;
                        }
                    }
                }
                else
                {
                    _visualSpendPlan.Add(phase);
                    currentProgress += spentThisPhase;
                }
            }

            _accumulatedGoldToSpend = cumulativeSpent;
            _activeElement = _visualSpendPlan.Count > 0 ? _visualSpendPlan[0].Element : null;
        }

        private bool TryPreparePlannedElement(IncreaseElement element, HashSet<IncreaseElement> exhaustedElementsBuffer, out int nextUpgradeCost)
        {
            nextUpgradeCost = int.MaxValue;
            if (element == null)
            {
                return false;
            }

            nextUpgradeCost = element.GetNextUpgradeCost();
            if (nextUpgradeCost != int.MaxValue)
            {
                return true;
            }

            exhaustedElementsBuffer.Add(element);
            return false;
        }

        private void StartVisualSpendRoutine()
        {
            if (_visualSpendRoutine != null)
            {
                StopCoroutine(_visualSpendRoutine);
                _visualSpendRoutine = null;
            }

            ResetVisualSpendState();
            if (_visualSpendPlan.Count == 0 || _accumulatedGoldToSpend <= 0f)
            {
                return;
            }

            _visualSpendRoutine = StartCoroutine(CoReplayVisualSpendPlan());
        }

        private void ResetVisualSpendState()
        {
            _processedVisualGold = 0;
            _visualPhaseIndex = 0;
            _activeElement = null;

            if (increaseElements == null)
            {
                return;
            }

            for (int i = 0; i < increaseElements.Count; i++)
            {
                var element = increaseElements[i];
                if (element == null)
                {
                    continue;
                }

                element.SetNormalVisual();
                int nextCost = element.GetNextUpgradeCost();
                element.InitProgress(nextCost);
                element.UpdateProgress(0);
            }
        }

        private IEnumerator CoReplayVisualSpendPlan()
        {
            int totalGold = Mathf.Max(0, Mathf.FloorToInt(_accumulatedGoldToSpend));
            while (!_passedExitTrigger && _processedVisualGold < totalGold)
            {
                int targetSpent = GetTargetSpendByPlayerProgress(totalGold);
                ApplyVisualPlanTo(targetSpent);
                yield return new WaitForSecondsRealtime(spendUpdateInterval);
            }

            ApplyVisualPlanTo(totalGold);
            _visualSpendRoutine = null;
        }

        private void CompleteVisualSpendPlan()
        {
            if (_visualSpendRoutine != null)
            {
                StopCoroutine(_visualSpendRoutine);
                _visualSpendRoutine = null;
            }

            if (_accumulatedGoldToSpend > 0f)
            {
                ApplyVisualPlanTo(Mathf.FloorToInt(_accumulatedGoldToSpend));
            }
        }

        private void ApplyVisualPlanTo(int targetSpent)
        {
            if (_visualSpendPlan.Count == 0)
            {
                return;
            }

            int totalGold = Mathf.FloorToInt(_accumulatedGoldToSpend);
            int clampedTarget = Mathf.Clamp(targetSpent, _processedVisualGold, totalGold);

            while (_visualPhaseIndex < _visualSpendPlan.Count && clampedTarget > _processedVisualGold)
            {
                var phase = _visualSpendPlan[_visualPhaseIndex];
                var element = phase.Element;
                if (element == null)
                {
                    _visualPhaseIndex++;
                    continue;
                }

                if (_activeElement != element)
                {
                    _activeElement?.SetNormalVisual();
                    _activeElement = element;
                }

                _activeElement.ShowGoldDrainFeedback();
                _activeElement.InitProgress(phase.UpgradeCost);

                int phaseTarget = Mathf.Min(clampedTarget, phase.CumulativeEnd);
                int progressInPhase = phase.ProgressAtStart + (phaseTarget - phase.CumulativeStart);
                _activeElement.UpdateProgress(progressInPhase);

                if (phaseTarget < phase.CumulativeEnd)
                {
                    _processedVisualGold = phaseTarget;
                    return;
                }

                _processedVisualGold = phase.CumulativeEnd;
                if (phase.CompletesUpgrade)
                {
                    _activeElement.UpdateLevelCard(phase.ResultLevel);
                    if (_gateEffectComponent != null)
                    {
                        _gateEffectComponent.PlayEffect(EffectType.Upgrade, _activeElement.transform.position, Quaternion.identity, _activeElement.transform);
                    }
                }

                int nextCost = _activeElement.GetNextUpgradeCost();
                _activeElement.InitProgress(nextCost);
                if (nextCost != int.MaxValue)
                {
                    _activeElement.UpdateProgress(0);
                }

                bool willSwitchElement = _visualPhaseIndex + 1 < _visualSpendPlan.Count &&
                                         _visualSpendPlan[_visualPhaseIndex + 1].Element != _activeElement;
                if (nextCost != int.MaxValue && willSwitchElement)
                {
                    _activeElement.SetNormalVisual();
                }

                _visualPhaseIndex++;
            }

            if (_visualPhaseIndex >= _visualSpendPlan.Count)
            {
                _activeElement?.SetNormalVisual();
            }
        }

        private void FinishUpgrades()
        {
            if (_hasFinishedUpgrades)
            {
                return;
            }
            _hasFinishedUpgrades = true;

            _activeElement?.SetNormalVisual();

            if (_upgradeByElementBuffer.Count > 0)
            {
                _upgradeResolutionBuffer.Clear();
                foreach (var pair in _upgradeByElementBuffer)
                {
                    if (pair.Key != null && pair.Value > 0)
                    {
                        _upgradeResolutionBuffer.Add(new UpgradeResolution(pair.Key, pair.Value));
                    }
                }

                int upgradedCount = 0;
                int lastIndex = _upgradeResolutionBuffer.Count - 1;
                for (int i = 0; i < _upgradeResolutionBuffer.Count; i++)
                {
                    var result = _upgradeResolutionBuffer[i];
                    if (result.Element == null || result.UpgradeLevels <= 0)
                    {
                        continue;
                    }

                    if (result.Element.ElementData != null &&
                        result.Element.ElementData.Type == StatType.ExplosionShot &&
                        GameplayManager.Instance.CanOfferExplosionShotThisRun())
                    {
                        GameplayManager.Instance.MarkExplosionShotOffered();
                    }

                    result.Element.RefreshByLevelCard();

                    var gateStatData = result.Element.StatData as CapacityIncreaseGateData;
                    if (gateStatData != null)
                    {
                        gateStatData.UpgradeSteps = result.UpgradeLevels;
                    }

                    GameplayManager.Instance.ChangeStatModifierData(result.Element.StatData);
                    GameplayManager.Instance.RunUpgradeEffect(result.Element.transform);

                    bool isLast = (i == lastIndex);
                    Action onCardArrived = isLast ? (Action)(() =>
                    {
                        if (cellCanvas != null)
                        {
                            cellCanvas.SetActive(false);
                        }
                        StopGateLandEffect();
                    }) : null;

                    upgradedCount++;

                    int capturedIndex = i;
                    int totalCount = _upgradeResolutionBuffer.Count;

                    if (result.Element != null)
                    {
                        result.Element.PlayRevealAnimation(0.35f, () =>
                        {
                            if (result.Element.ElementData != null && result.Element.ElementData.BuffDef != null)
                            {
                                GameplayManager.Instance.ApplySwordSkillBuff(result.Element.ElementData.BuffDef);
                            }

                            BuffCardSystem.Instance?.PlayCollectAnimation(
                                result.Element.ElementData,
                                result.Element.LevelCard,
                                result.Element.transform,
                                capturedIndex,
                                totalCount,
                                onCardArrived);
                        });
                    }
                }

                if (upgradedCount == 0 || BuffCardSystem.Instance == null)
                {
                    if (cellCanvas != null)
                    {
                        cellCanvas.SetActive(false);
                    }
                    StopGateLandEffect();
                }
            }
            else
            {
                if (cellCanvas != null)
                {
                    cellCanvas.SetActive(false);
                }
                StopGateLandEffect();
            }

            ClearBelts();
        }

        private void StopGateLandEffect()
        {
            if (_gateEffectComponent != null)
            {
                _gateEffectComponent.StopEffect(EffectType.Land);
            }
            else
            {
                Pack.Effector?.StopEffect(EffectType.Land);
            }
        }

        private int GetTargetSpendByPlayerProgress(int totalGold)
        {
            if (_playerTransform == null)
            {
                return 0;
            }

            float startZ = _spendStartZ;
            float endZ = exitTrigger != null ? exitTrigger.position.z : startZ;
            if (endZ <= startZ)
            {
                return totalGold;
            }

            float progress = Mathf.InverseLerp(startZ, endZ, _playerTransform.position.z);
            return Mathf.Clamp(Mathf.FloorToInt(totalGold * progress), 0, totalGold);
        }

        private IncreaseElement GetRandomEligibleElement(int gold)
        {
            if (increaseElements == null || increaseElements.Count == 0)
            {
                return null;
            }

            for (int i = 0; i < increaseElements.Count; i++)
            {
                var element = increaseElements[i];
                if (element == null || element.GetNextUpgradeCost() == int.MaxValue || !element.IsEligible(gold))
                {
                    continue;
                }

                if (IsBlockedExplosionElement(element) || ShouldDeferExplosionShotElement(element))
                {
                    continue;
                }

                return element;
            }

            return null;
        }

        private IncreaseElement GetNextEligibleElement(int gold, HashSet<IncreaseElement> exhaustedElements, IncreaseElement currentElement)
        {
            if (increaseElements == null || increaseElements.Count == 0)
            {
                return null;
            }

            for (int i = 0; i < increaseElements.Count; i++)
            {
                var element = increaseElements[i];
                if (element == null)
                {
                    continue;
                }

                if (exhaustedElements != null && exhaustedElements.Contains(element))
                {
                    continue;
                }

                if (element.GetNextUpgradeCost() == int.MaxValue || IsBlockedExplosionElement(element) || ShouldDeferExplosionShotElement(element))
                {
                    continue;
                }

                return element;
            }

            return null;
        }

        private IncreaseElement GetEligibleExplosionShotElement(int gold)
        {
            if (increaseElements == null || increaseElements.Count == 0)
            {
                return null;
            }

            for (int i = 0; i < increaseElements.Count; i++)
            {
                var element = increaseElements[i];
                if (IsExplosionShotElement(element) && element.IsEligible(gold))
                {
                    return element;
                }
            }

            return null;
        }

        private bool IsBlockedExplosionElement(IncreaseElement element)
        {
            if (!IsExplosionShotElement(element))
            {
                return false;
            }

            if (forceFirstGateExplosionShot)
            {
                return false;
            }

            return GameplayManager.Instance != null && !GameplayManager.Instance.CanOfferExplosionShotThisRun();
        }

        private bool ShouldDeferExplosionShotElement(IncreaseElement element)
        {
            return forceFirstGateExplosionShot && _hasConsumedForcedExplosionGate && IsExplosionShotElement(element);
        }

        private static bool IsExplosionShotElement(IncreaseElement element)
        {
            return element != null && element.ElementData != null && element.ElementData.Type == StatType.ExplosionShot;
        }

        protected override void HandleNonWheelCollision(IAttacker source)
        {
        }

        protected override void DespawnInterval()
        {
        }

        private void PlayGateSfx(AudioSource source)
        {
            if (source == null) return;
            if (SoundManager.Instance != null && source.clip != null)
            {
                SoundManager.Instance.PlayOneShot(source.clip);
            }
            else
            {
                source.Play();
            }
        }

        private void OnDestroy()
        {
            if (_visualSpendRoutine != null)
            {
                StopCoroutine(_visualSpendRoutine);
                _visualSpendRoutine = null;
            }
        }

        public Transform AddCharacter(CharacterUnit belt)
        {
            if (belt == null || slots == null || slots.Length == 0)
            {
                return null;
            }

            if (_beltUnitCount >= slots.Length)
            {
                if (despawnBeltWhenFull)
                {
                    belt.Transform.parent = null;
                    belt.Transform.localScale = Vector3.one;
                    belt.Despawn();
                }

                return null;
            }

            if (!_beltUnits.TryGetValue(belt.Level, out var list))
            {
                list = new List<CharacterUnit>();
                _beltUnits.Add(belt.Level, list);
            }

            list.Add(belt);
            _beltUnitCount++;
            return slots[_beltUnitCount - 1];
        }
    }
}
