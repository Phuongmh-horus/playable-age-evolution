using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GamePlay.AnimationSystems;
using GamePlay.Characters;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Effects;
using GamePlay.Entities;
using GamePlay.HealthSystems;
using GamePlay.Managers;
using GamePlay.OscillationSystems;
using Pools;
using TMPro;
using UnityEngine;

namespace GamePlay.Items
{
	public class CapacityIncreaseFactory : StatModifierItem<CapacityIncreaseFactoryData>
	{
		[Serializable]
		public class FormationConfig
		{
			public string Name;

			public int TargetCount;

			public Transform[] Slots;
		}

		private static readonly int FillAmountProp = Shader.PropertyToID("_FillAmount");

		private static readonly int BrightnessProp = Shader.PropertyToID("_Brightness");

		[Header("Display Settings")]
		[SerializeField]
		protected TextMeshPro valueText;

		[SerializeField]
		protected SpriteRenderer progressSprite;

		[Header("Spawn Settings")]
		[SerializeField]
		protected FormationConfig[] formations;

		[SerializeField]
		protected float beltScale = 1.7f;

		[SerializeField]
		private bool deferPreviewUnitsUntilGameStart = true;

		[SerializeField]
		[Min(1f)]
		private float previewActivationRangeX = 10f;

		[SerializeField]
		[Min(5f)]
		private float previewActivationRangeZ = 28f;

		[Header("Armor Visual Settings")]
		[SerializeField]
		protected GameObject armorParent;

		[SerializeField]
		protected TextMeshPro armorText;

		private List<CharacterUnit> _spawnedBelts = new List<CharacterUnit>();

		private CharacterListDataSO _caceCharacterListDataSO;

		private int _level;

		private int _lastVfxLevel;

		private float _lastVfxTime;

		private bool _hasArmorBreaked;

		private FormationConfig _currentFormation;

		private readonly HashSet<Transform> _activeSlotSet = new HashSet<Transform>();

		private readonly List<Transform> _slotBuffer = new List<Transform>(16);

		private bool _pendingFormationRefresh;

		private int _pendingLevelRefreshLevel = -1;

		private int _lastFormationRefreshFrame = -1;

		[Header("Arrow Animation Settings")]
		[SerializeField]
		private MeshRenderer[] arrows;

		[SerializeField]
		private float waveSpeed = 0.05f;

		[SerializeField]
		private float flashDuration = 0.2f;

		[SerializeField]
		private float baseBrightness = 1f;

		[SerializeField]
		private float activeBrightness = 3f;

		[Tooltip("Náº¿u cÃ³ ngÆ°á»\u009di Ä‘Ã¡nh tiáº¿p trong khoáº£ng thá»\u009di gian nÃ\u00a0y, hiá»‡u á»©ng sáº½ láº·p láº¡i")]
		[SerializeField]
		private float sustainDuration = 0.5f;

		[Header("Sound Effects")]
		[SerializeField]
		private AudioClipName hitByWheelSound = AudioClipName.None;

		[SerializeField]
		private AudioClipName levelUpSfx = AudioClipName.None;

		[Header("Level Up VFX")]
		[SerializeField]
		private ParticleSystem levelUpVfxPrefab;

		[SerializeField]
		private Transform levelUpVfxRoot;

		[SerializeField]
		private float levelUpVfxCooldown = 0.1f;

		[SerializeField]
		private bool useSlotVfxChildren = false;

		[SerializeField]
		private bool disableSlotVfxAfterPlay = true;

		[Header("Hit Fly Text")]
		[SerializeField]
		private HitTextFlyEffect hitTextFlyEffect;

		[SerializeField]
		private HitComponent hitComponent;

		[SerializeField]
		private HealthComponent healthComponent;

		[Header("Hit Scale Pulse")]
		[SerializeField]
		private float scaleUp = 1.08f;

		[SerializeField]
		private float scaleUpDuration = 0.08f;

		[SerializeField]
		private float scaleDownDuration = 0.15f;

		private float _lastHitTime = -999f;

		private bool _isWaveRunning;

		private MaterialPropertyBlock[] _arrowPropertyBlocks;

		private MaterialPropertyBlock _progressMpb;

		private int _lastDisplayedLevel = int.MinValue;

		private float _lastDisplayedProgress = float.NaN;

		private Tween[] _arrowTweens;

		private float[] _arrowBrightness;

		private Vector3 _originalScale;

		private Coroutine _scalePulseRoutine;

		private int _lastScalePulseFrame = -1;

		private static readonly Dictionary<int, TimedAutoDisable> s_levelUpTimedAutoDisableCache = new Dictionary<int, TimedAutoDisable>(64);

		[Header("Brick Fall Settings")]
		[SerializeField]
		private BrickFallSettings brickFallSettings;

		[Header("Oscillation")]
		[SerializeField]
		private bool onlyCenterOscillates = true;

		[SerializeField]
		private float centerXThreshold = 1f;

		[Header("Health Settings")]
		[SerializeField]
		private bool forceImmortal = true;

		protected new void Awake()
		{
			if (_entityType == EntityType.None)
			{
				_entityType = EntityType.CapacityFactory;
				Debug.LogWarning("[CapacityIncreaseFactory] " + base.gameObject.name + " had EntityType.None! Auto-set to CapacityFactory.");
			}
			_progressMpb = new MaterialPropertyBlock();
			ApplyHealthSettings();
			if (arrows == null || arrows.Length == 0)
			{
				Debug.LogWarning("[CapacityIncreaseFactory] Missing arrows on " + base.name + ". Assign in Inspector.");
				arrows = new MeshRenderer[0];
			}
			else
			{
				Array.Sort(arrows, (MeshRenderer a, MeshRenderer b) => a.transform.position.y.CompareTo(b.transform.position.y));
			}
			_arrowTweens = new Tween[arrows.Length];
			_arrowBrightness = new float[arrows.Length];
			_arrowPropertyBlocks = new MaterialPropertyBlock[arrows.Length];
			for (int i = 0; i < arrows.Length; i++)
			{
				MeshRenderer arrowRenderer = arrows[i];
				if (arrowRenderer != null)
				{
					MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
					arrowRenderer.GetPropertyBlock(propertyBlock);
					_arrowPropertyBlocks[i] = propertyBlock;
				}
				SetArrowBrightness(i, baseBrightness, true);
			}
		}

		private void OnEnable()
		{
			GameEventBus.UpgradeCapacity = (Action<int>)Delegate.Combine(GameEventBus.UpgradeCapacity, new Action<int>(GameEventBus_UpgradeCapacity));
		}

		private void OnDisable()
		{
			foreach (CharacterUnit unit in _spawnedBelts)
			{
				if (!(unit == null))
				{
					unit.Transform.parent = null;
					unit.Transform.localScale = Vector3.one;
					unit.Despawn();
				}
			}
			_spawnedBelts.Clear();
			GameEventBus.UpgradeCapacity = (Action<int>)Delegate.Remove(GameEventBus.UpgradeCapacity, new Action<int>(GameEventBus_UpgradeCapacity));
			KillAllArrowTweens();
		}

		public override void Initialize()
		{
			_level = Mathf.Max(1, (Data == null) ? 1 : Data.Level);
			_lastVfxLevel = _level;
			_lastVfxTime = -999f;
			_pendingFormationRefresh = true;
			_pendingLevelRefreshLevel = -1;
			_lastFormationRefreshFrame = -1;
			_lastDisplayedLevel = int.MinValue;
			_lastDisplayedProgress = float.NaN;
			if (_spawnedBelts == null)
			{
				_spawnedBelts = new List<CharacterUnit>();
			}
			else
			{
				_spawnedBelts.Clear();
			}
			if (MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.gamePlayVariable != null && MonoSingleton<GameplayManager>.Instance.gamePlayVariable.EvolutionVariable != null)
			{
				Data.Value = MonoSingleton<GameplayManager>.Instance.gamePlayVariable.EvolutionVariable.Capacity;
			}
			else
			{
				Data.Value = 5;
			}
			_entityType = EntityType.CapacityFactory;
			HitComponent hitComp = hitComponent;
			if (hitComp != null)
			{
				if (hitComp.colliderSize.z < 0.1f)
				{
					Vector3 fixedSize = hitComp.colliderSize;
					fixedSize.z = Mathf.Max(fixedSize.x, fixedSize.y);
					Debug.LogWarning($"[Factory] HitComponent.colliderSize.z was ~0! Fixing to {fixedSize}");
					hitComp.colliderSize = fixedSize;
				}
				hitComp.Initialize();
			}
			else
			{
				Debug.LogWarning("[Factory] No HitComponent found! Will use ItemUnit as fallback.");
			}
			base.Initialize();
			if (hitComp != null && (Pack.Hitable == null || Pack.Hitable != hitComp))
			{
				if (Pack.Hitable != null)
				{
					RegisterEvents(false);
					CollisionSystem.Unregister(Pack.Hitable);
				}
				Pack.Hitable = hitComp;
				ActiveFlags |= CapabilityFlags.Hit;
				CollisionSystem.Register(hitComp, hitComp.transform);
				RegisterEvents(true);
			}
			UpdateArmor(true);
			if (!deferPreviewUnitsUntilGameStart || GameplayManager.IsGameStarted)
			{
				UpdateFormationAndUnits();
				_pendingFormationRefresh = false;
			}
			_originalScale = base.transform.localScale;
			EnsureHitTextEffect(false);
			if (hitTextFlyEffect != null)
			{
				hitTextFlyEffect.enabled = true;
			}
			DisableOscillationIfSide();
			ApplyHealthSettings();
			FixVisualDistortion();
		}

		private void FixVisualDistortion()
		{
			if (valueText != null)
			{
				Vector3 lossy = valueText.transform.lossyScale;
				float ratio = lossy.x / lossy.y;
				if (Mathf.Abs(ratio - 1f) > 0.01f)
				{
					Transform t = valueText.transform;
					t.localScale = new Vector3(t.localScale.x / ratio, t.localScale.y, t.localScale.z);
				}
			}
		}

		private void ApplyHealthSettings()
		{
			if (healthComponent != null)
			{
				healthComponent.SetImmortal(forceImmortal);
			}
			else
			{
				Debug.LogWarning("[CapacityIncreaseFactory] Missing HealthComponent on " + base.name + ". Assign in Inspector.");
			}
		}

		private void DisableOscillationIfSide()
		{
			if (onlyCenterOscillates)
			{
				CheckAndDisableOscillation();
				StartCoroutine(CoDisableOscillationDelayed());
			}
		}

		private void CheckAndDisableOscillation()
		{
			if (onlyCenterOscillates && (ActiveFlags & CapabilityFlags.Oscillate) != 0 && Pack.Oscillator != null)
			{
				float worldX = base.Transform.position.x;
				if (!(Mathf.Abs(worldX) <= centerXThreshold))
				{
					OscillationSystem.Unregister(Pack.Oscillator);
				}
			}
		}

		private IEnumerator CoDisableOscillationDelayed()
		{
			if (onlyCenterOscillates)
			{
				yield return null;
				yield return null;
				CheckAndDisableOscillation();
			}
		}

		protected override void HandleWheelCollision()
		{
			EnsureUnitsSpawned();
			PlayScalePulse();
			MonoSingleton<SoundManager>.Instance.PlayOneShot(hitByWheelSound);
			for (int j = 0; j < _spawnedBelts.Count; j++)
			{
				if (_spawnedBelts[j] != null)
				{
					_spawnedBelts[j].Transform.localRotation = Quaternion.identity;
					_spawnedBelts[j].Transform.parent = null;
				}
			}
			if (MonoSingleton<ConveyorManager>.Instance.HasGateAhead(base.Transform.position))
			{
				MonoSingleton<ConveyorManager>.Instance.AddCharactersToBelt(_spawnedBelts, base.Transform.position);
			}
			else
			{
				Debug.LogWarning("[FactoryDebug] No Gate detected for " + base.gameObject.name + " logic!");
				for (int i = 0; i < _spawnedBelts.Count; i++)
				{
					if (_spawnedBelts[i] != null)
					{
						_spawnedBelts[i].Transform.localScale = Vector3.one;
						_spawnedBelts[i].Despawn();
					}
				}
				MonoSingleton<GameplayManager>.Instance.ChangeStatModifierData(Data);
			}
			_spawnedBelts.Clear();
			DespawnInterval();
		}

		private void Update()
		{
			if (deferPreviewUnitsUntilGameStart && GameplayManager.IsGameStarted && Data != null && Data.Value > 0)
			{
				if (_pendingFormationRefresh)
				{
					ProcessPendingFormationRefresh();
				}
				else if (_spawnedBelts == null || _spawnedBelts.Count <= 0)
				{
					ForceFormationRefresh();
				}
			}
		}

		private void EnsureUnitsSpawned()
		{
			if (Data != null && Data.Value > 0 && (_spawnedBelts == null || _spawnedBelts.Count <= 0 || _pendingFormationRefresh))
			{
				if (_pendingFormationRefresh)
				{
					ProcessPendingFormationRefresh();
				}
				else
				{
					ForceFormationRefresh();
				}
			}
		}

		protected override void HandleNonWheelCollision(IAttacker source)
		{
			base.HandleNonWheelCollision(source);
			PlayScalePulse();
		}

		private void EnsureHitTextEffect(bool allowAddRuntime)
		{
			if (!(hitTextFlyEffect != null))
			{
				hitTextFlyEffect = GetComponentInChildren<HitTextFlyEffect>(true);
				if (hitTextFlyEffect == null && allowAddRuntime)
				{
					hitTextFlyEffect = base.gameObject.AddComponent<HitTextFlyEffect>();
				}
			}
		}

		private void PlayScalePulse()
		{
			if (base.isActiveAndEnabled && _lastScalePulseFrame != Time.frameCount)
			{
				_lastScalePulseFrame = Time.frameCount;
				if (_scalePulseRoutine != null)
				{
					StopCoroutine(_scalePulseRoutine);
				}
				_scalePulseRoutine = StartCoroutine(CoScalePulse());
			}
		}

		private IEnumerator CoScalePulse()
		{
			if (_originalScale == Vector3.zero)
			{
				_originalScale = base.transform.localScale;
			}
			Vector3 from = _originalScale;
			Vector3 to = _originalScale * scaleUp;
			float t2 = 0f;
			while (t2 < scaleUpDuration)
			{
				t2 += Time.deltaTime;
				float i = Mathf.Clamp01(t2 / Mathf.Max(0.0001f, scaleUpDuration));
				base.transform.localScale = Vector3.Lerp(from, to, i);
				yield return null;
			}
			t2 = 0f;
			while (t2 < scaleDownDuration)
			{
				t2 += Time.deltaTime;
				float j = Mathf.Clamp01(t2 / Mathf.Max(0.0001f, scaleDownDuration));
				base.transform.localScale = Vector3.Lerp(to, _originalScale, j);
				yield return null;
			}
			base.transform.localScale = _originalScale;
			_scalePulseRoutine = null;
		}

		protected override void AdjustStatModifierValue(int value = 0)
		{
			if (value > 0)
			{
				HandleInteract();
			}
			int previousValue = Data.Value;
			Data.AdjustValue(value);
			bool valueChanged = Data.Value != previousValue;
			bool levelChanged = Data.Level > _level;
			if (valueChanged || levelChanged)
			{
				RequestFormationRefresh(levelChanged ? Data.Level : (-1));
			}
			if (levelChanged)
			{
				if (_level > 0)
				{
					PlayLevelUpSfx();
				}
				TryPlayLevelUpVfx();
				_level = Data.Level;
			}
			UpdateArmor(false);
			UpdateText();
			UpdateImage();
		}

		private void UpdateArmor(bool isInitialize)
		{
			if (Data.Armor > 0)
			{
				if (isInitialize)
				{
					_hasArmorBreaked = false;
				}
				if (armorParent != null && !armorParent.activeInHierarchy)
				{
					ShowArmor();
				}
				if (armorText != null)
				{
					armorText.text = Data.Armor.ToString();
				}
			}
			else
			{
				if (!(armorParent != null) || !armorParent.activeInHierarchy)
				{
					return;
				}
				if (isInitialize)
				{
					_hasArmorBreaked = true;
					HideArmor();
				}
				else if (!_hasArmorBreaked)
				{
					_hasArmorBreaked = true;
					if (armorText != null)
					{
						armorText.text = string.Empty;
					}
					if (Pack.Animator != null)
					{
						Pack.Animator.PlayAnimation(AnimationType.Break, 0.2f, DissolveArmor);
					}
					else
					{
						DissolveArmor();
					}
				}
			}
		}

		private void PlayLevelUpSfx()
		{
			AudioClipName sfx = ((levelUpSfx != 0) ? levelUpSfx : AudioClipName.SFX_Ingame_Capacity_LevelUp);
			if (sfx == AudioClipName.None)
			{
				return;
			}
			if (MonoSingleton<SoundManager>.Instance != null)
			{
				MonoSingleton<SoundManager>.Instance.PlayOneShot(sfx);
				return;
			}
			AudioClip clipToPlay = null;
			float volume = 1f;
			if (clipToPlay == null)
			{
				clipToPlay = Resources.Load<AudioClip>($"Sound/{sfx}");
			}
			if (clipToPlay != null)
			{
				Camera cam = ((CameraFollow.Instance != null) ? CameraFollow.Instance.GetCamera() : null);
				Vector3 pos = ((cam != null) ? cam.transform.position : base.transform.position);
				AudioSource.PlayClipAtPoint(clipToPlay, pos, volume);
			}
			else if (MonoSingleton<SoundManager>.Instance != null)
			{
				MonoSingleton<SoundManager>.Instance.PlayOneShot(sfx);
			}
		}

		private void UpdateFormationAndUnits()
		{
			int targetCount = GetResolvedTargetCount();
			for (int j = 0; j < _spawnedBelts.Count; j++)
			{
				CharacterUnit unit = _spawnedBelts[j];
				if (!(unit == null))
				{
					unit.Transform.SetParent(base.Transform);
				}
			}
			FormationConfig currentFormation = null;
			FormationConfig fallbackFormation = null;
			int fallbackTargetCount = int.MinValue;
			if (formations != null)
			{
				for (int m = 0; m < formations.Length; m++)
				{
					FormationConfig cfg = formations[m];
					if (cfg != null)
					{
						if (cfg.TargetCount == targetCount)
						{
							currentFormation = cfg;
						}
						if (cfg.TargetCount > fallbackTargetCount)
						{
							fallbackTargetCount = cfg.TargetCount;
							fallbackFormation = cfg;
						}
					}
				}
			}
			if (currentFormation == null && fallbackFormation != null)
			{
				currentFormation = fallbackFormation;
				if (targetCount > currentFormation.TargetCount)
				{
					targetCount = currentFormation.TargetCount;
				}
			}
			if (currentFormation == null)
			{
				Debug.LogError($"[Factory] No formation found for Count {targetCount}!");
				return;
			}
			_currentFormation = currentFormation;
			_activeSlotSet.Clear();
			if (currentFormation.Slots != null)
			{
				for (int l = 0; l < currentFormation.Slots.Length; l++)
				{
					Transform slot2 = currentFormation.Slots[l];
					if (slot2 != null)
					{
						_activeSlotSet.Add(slot2);
					}
				}
			}
			if (formations != null)
			{
				for (int k = 0; k < formations.Length; k++)
				{
					FormationConfig config = formations[k];
					if (config == null || config.Slots == null)
					{
						continue;
					}
					for (int n = 0; n < config.Slots.Length; n++)
					{
						Transform slot = config.Slots[n];
						if (!(slot == null))
						{
							bool shouldBeActive = _activeSlotSet.Contains(slot);
							if (slot.gameObject.activeSelf != shouldBeActive)
							{
								slot.gameObject.SetActive(shouldBeActive);
							}
						}
					}
				}
			}
			while (_spawnedBelts.Count < targetCount)
			{
				CharacterUnit newBelt = CreateBeltUnit(base.Transform, Data.Level);
				if (newBelt != null)
				{
					_spawnedBelts.Add(newBelt);
					continue;
				}
				break;
			}
			while (_spawnedBelts.Count > targetCount)
			{
				int lastIndex = _spawnedBelts.Count - 1;
				CharacterUnit unit2 = _spawnedBelts[lastIndex];
				if (unit2 != null)
				{
					unit2.Transform.parent = null;
					unit2.Transform.localScale = Vector3.one;
					unit2.Despawn();
				}
				_spawnedBelts.RemoveAt(lastIndex);
			}
			for (int i = 0; i < _spawnedBelts.Count; i++)
			{
				if (currentFormation.Slots == null || i >= currentFormation.Slots.Length)
				{
					Debug.LogWarning($"[Factory] Unit {i} has no slot index in formation {currentFormation.Name}!");
					continue;
				}
				Transform targetSlot = currentFormation.Slots[i];
				if (targetSlot == null)
				{
					Debug.LogError($"[Factory] Slot {i} in formation {currentFormation.Name} is NULL!");
					continue;
				}
				CharacterUnit unit3 = _spawnedBelts[i];
				if (!(unit3 == null))
				{
					unit3.Transform.SetParent(targetSlot);
					unit3.Transform.localPosition = Vector3.zero;
					unit3.Transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
					unit3.Transform.localScale = Vector3.one * beltScale;
					unit3.transform.localPosition = Vector3.zero;
				}
			}
		}

		private CharacterUnit CreateBeltUnit(Transform parent, int level)
		{
			CharacterListDataSO.CharacterEntry characterData = GetCharacterData(level);
			if (characterData == null)
			{
				return null;
			}
			CharacterUnit beltInstance = characterData.CharacterPrefab.Spawn(parent);
			if (beltInstance != null)
			{
				beltInstance.Transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
				beltInstance.Transform.localScale = Vector3.one * beltScale;
				beltInstance.InitializePreview(level);
			}
			return beltInstance;
		}

		private void RefreshUnitLevels(int newLevel)
		{
			_slotBuffer.Clear();
			for (int j = 0; j < _spawnedBelts.Count; j++)
			{
				CharacterUnit unit = _spawnedBelts[j];
				if (!(unit == null))
				{
					_slotBuffer.Add(unit.Transform.parent);
					unit.Transform.parent = null;
					unit.Transform.localScale = Vector3.one;
					unit.Despawn();
				}
			}
			_spawnedBelts.Clear();
			for (int i = 0; i < _slotBuffer.Count; i++)
			{
				Transform slot = _slotBuffer[i];
				CharacterUnit newBelt = CreateBeltUnit(slot, newLevel);
				if (newBelt != null)
				{
					_spawnedBelts.Add(newBelt);
				}
			}
			_slotBuffer.Clear();
		}

		private void RequestFormationRefresh(int levelToRefresh)
		{
			_pendingFormationRefresh = true;
			if (levelToRefresh > _pendingLevelRefreshLevel)
			{
				_pendingLevelRefreshLevel = levelToRefresh;
			}
			if (_lastFormationRefreshFrame != Time.frameCount && (!deferPreviewUnitsUntilGameStart || !GameplayManager.IsGameStarted || (_spawnedBelts != null && _spawnedBelts.Count > 0) || IsWithinPreviewRange()))
			{
				ProcessPendingFormationRefresh();
			}
		}

		private void ForceFormationRefresh()
		{
			UpdateFormationAndUnits();
			_pendingFormationRefresh = false;
			_pendingLevelRefreshLevel = -1;
			_lastFormationRefreshFrame = Time.frameCount;
		}

		private void ProcessPendingFormationRefresh()
		{
			if (_pendingFormationRefresh)
			{
				int pendingLevel = _pendingLevelRefreshLevel;
				int resolvedTargetCount = GetResolvedTargetCount();
				_pendingFormationRefresh = false;
				_pendingLevelRefreshLevel = -1;
				_lastFormationRefreshFrame = Time.frameCount;
				bool canRefreshLevelsInPlace = pendingLevel > 0 && _spawnedBelts != null && _spawnedBelts.Count > 0 && _currentFormation != null && _currentFormation.Slots != null && _spawnedBelts.Count == resolvedTargetCount && _currentFormation.Slots.Length >= resolvedTargetCount;
				if (pendingLevel > 0 && _spawnedBelts != null && _spawnedBelts.Count > 0)
				{
					RefreshUnitLevels(pendingLevel);
				}
				if (!canRefreshLevelsInPlace)
				{
					UpdateFormationAndUnits();
				}
			}
		}

		private void PlayLevelUpVfx()
		{
			if (_currentFormation == null || _currentFormation.Slots == null)
			{
				return;
			}
			for (int i = 0; i < _currentFormation.Slots.Length; i++)
			{
				Transform slot = _currentFormation.Slots[i];
				if (slot == null || !slot.gameObject.activeInHierarchy)
				{
					continue;
				}
				if (useSlotVfxChildren)
				{
					ParticleSystem vfx = slot.GetComponentInChildren<ParticleSystem>(true);
					if (vfx == null)
					{
						continue;
					}
					vfx.gameObject.SetActive(true);
					vfx.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
					vfx.Play(true);
					if (disableSlotVfxAfterPlay)
					{
						float lifetime2 = GetParticleLifetime(vfx);
						if (lifetime2 > 0f)
						{
							StartCoroutine(CoDisableVfx(vfx, lifetime2));
						}
					}
				}
				else
				{
					if (levelUpVfxPrefab == null)
					{
						continue;
					}
					Transform parent = ((levelUpVfxRoot != null) ? levelUpVfxRoot : null);
					bool canPool = PoolManager.Instance != null;
					ParticleSystem vfx2 = (canPool ? PoolManager.Instance.Get(levelUpVfxPrefab) : UnityEngine.Object.Instantiate(levelUpVfxPrefab, slot.position, slot.rotation, parent));
					if (vfx2 == null)
					{
						continue;
					}
					Transform vfxTransform = vfx2.transform;
					vfxTransform.SetParent(parent, false);
					vfxTransform.position = slot.position;
					vfxTransform.rotation = slot.rotation;
					vfxTransform.localScale = Vector3.one;
					GameObject vfxObject = vfx2.gameObject;
					vfxObject.SetActive(true);
					ParticleSystem.MainModule main = vfx2.main;
					if (main.loop)
					{
						main.loop = false;
					}
					vfx2.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
					vfx2.Play(true);
					float lifetime = GetParticleLifetime(vfx2);
					if (lifetime > 0f)
					{
						if (canPool)
						{
							GetOrAddLevelUpTimedAutoDisable(vfx2)?.Play(lifetime);
						}
						else
						{
							UnityEngine.Object.Destroy(vfxObject, lifetime);
						}
					}
				}
			}
		}

		private void TryPlayLevelUpVfx()
		{
			if (Data.Level > _lastVfxLevel && !(Time.time - _lastVfxTime < levelUpVfxCooldown))
			{
				_lastVfxLevel = Data.Level;
				_lastVfxTime = Time.time;
				PlayLevelUpVfx();
			}
		}

		private IEnumerator CoDisableVfx(ParticleSystem vfx, float delay)
		{
			yield return new WaitForSeconds(delay);
			if (vfx != null)
			{
				vfx.gameObject.SetActive(false);
			}
		}

		private static float GetParticleLifetime(ParticleSystem ps)
		{
			if (ps == null)
			{
				return 0f;
			}
			ParticleSystem.MainModule main = ps.main;
			float duration = main.duration;
			float startLifetime = 0f;
			switch (main.startLifetime.mode)
			{
			case ParticleSystemCurveMode.Constant:
				startLifetime = main.startLifetime.constant;
				break;
			case ParticleSystemCurveMode.TwoConstants:
				startLifetime = main.startLifetime.constantMax;
				break;
			case ParticleSystemCurveMode.Curve:
				startLifetime = main.startLifetime.curveMultiplier;
				break;
			case ParticleSystemCurveMode.TwoCurves:
				startLifetime = main.startLifetime.curveMultiplier;
				break;
			}
			return duration + startLifetime;
		}

		private void UpdateText()
		{
			if (!(valueText == null) && _lastDisplayedLevel != Data.Level)
			{
				_lastDisplayedLevel = Data.Level;
				valueText.text = "Lv " + _lastDisplayedLevel;
			}
		}

		private void UpdateImage()
		{
			if (progressSprite == null)
			{
				return;
			}
			float value = Data.GetUpgradeProgress();
			float max = 0.792f;
			float min = 0.532f;
			value = value * (max - min) + min;
			if (float.IsNaN(_lastDisplayedProgress) || !(Mathf.Abs(_lastDisplayedProgress - value) <= 0.0001f))
			{
				_lastDisplayedProgress = value;
				if (_progressMpb == null)
				{
					_progressMpb = new MaterialPropertyBlock();
				}
				progressSprite.GetPropertyBlock(_progressMpb);
				_progressMpb.SetFloat(FillAmountProp, value);
				progressSprite.SetPropertyBlock(_progressMpb);
			}
		}

		private void GameEventBus_UpgradeCapacity(int capacity)
		{
			if (capacity > Data.Value)
			{
				Data.Value = capacity;
				RequestFormationRefresh(-1);
			}
		}

		private static TimedAutoDisable GetOrAddLevelUpTimedAutoDisable(ParticleSystem vfx)
		{
			if (vfx == null)
			{
				return null;
			}
			int key = vfx.gameObject.GetInstanceID();
			if (s_levelUpTimedAutoDisableCache.TryGetValue(key, out var cached) && cached != null)
			{
				return cached;
			}
			if (!vfx.TryGetComponent<TimedAutoDisable>(out cached))
			{
				cached = vfx.gameObject.AddComponent<TimedAutoDisable>();
			}
			s_levelUpTimedAutoDisableCache[key] = cached;
			return cached;
		}

		private bool IsWithinPreviewRange()
		{
			if (MonoSingleton<GameplayManager>.Instance == null || MonoSingleton<GameplayManager>.Instance.Turnable == null)
			{
				return false;
			}
			Transform wheel = MonoSingleton<GameplayManager>.Instance.Turnable.Transform;
			if (wheel == null)
			{
				return false;
			}
			Vector3 delta = wheel.position - base.Transform.position;
			return Mathf.Abs(delta.x) <= previewActivationRangeX && Mathf.Abs(delta.z) <= previewActivationRangeZ;
		}

		private void InitializeCharacterData()
		{
			EraDataSO eraData = null;
			if (MonoSingleton<ConfigHolder>.Instance != null)
			{
				eraData = MonoSingleton<ConfigHolder>.Instance.GetCurrentEraConfig();
			}
			if (!eraData && MonoSingleton<GameplayManager>.Instance != null)
			{
				eraData = MonoSingleton<GameplayManager>.Instance.PlayableEra;
			}
			if (eraData != null)
			{
				_caceCharacterListDataSO = eraData.CharacterList;
			}
		}

		private CharacterListDataSO.CharacterEntry GetCharacterData(int level)
		{
			if (_caceCharacterListDataSO == null)
			{
				InitializeCharacterData();
			}
			if (_caceCharacterListDataSO == null)
			{
				return null;
			}
			return _caceCharacterListDataSO.GetCharacterByLevel(level);
		}

		private int GetMaxConfiguredCapacity()
		{
			if (formations == null || formations.Length == 0)
			{
				return 0;
			}
			int max = 0;
			for (int i = 0; i < formations.Length; i++)
			{
				FormationConfig cfg = formations[i];
				if (cfg != null && cfg.TargetCount > max)
				{
					max = cfg.TargetCount;
				}
			}
			return max;
		}

		private int GetResolvedTargetCount()
		{
			int targetCount = ((Data != null) ? Data.Value : 0);
			if (targetCount < 0)
			{
				targetCount = 0;
			}
			int maxCapacity = GetMaxConfiguredCapacity();
			if (maxCapacity > 0 && targetCount > maxCapacity)
			{
				targetCount = maxCapacity;
			}
			return targetCount;
		}

		private void HandleInteract()
		{
			_lastHitTime = Time.time;
			if (!_isWaveRunning)
			{
				StartCoroutine(RunWaveSequence());
			}
		}

		private IEnumerator RunWaveSequence()
		{
			_isWaveRunning = true;
			do
			{
				for (int i = 0; i < arrows.Length; i++)
				{
					FlashArrow(i);
					yield return new WaitForSeconds(waveSpeed);
				}
				yield return new WaitForSeconds(flashDuration);
			}
			while (Time.time < _lastHitTime + sustainDuration);
			_isWaveRunning = false;
		}

		private void FlashArrow(int index)
		{
			if (index < 0 || index >= arrows.Length)
			{
				return;
			}
			MeshRenderer arrowRenderer = arrows[index];
			if (!(arrowRenderer == null))
			{
				if (_arrowTweens[index] == null || !_arrowTweens[index].IsActive())
				{
					_arrowTweens[index] = CreateArrowTween(index);
				}
				SetArrowBrightness(index, baseBrightness, true);
				_arrowTweens[index].Restart();
			}
		}

		private Tween CreateArrowTween(int index)
		{
			return DOTween.To(() => _arrowBrightness[index], delegate(float v)
			{
				SetArrowBrightness(index, v);
			}, activeBrightness, flashDuration).SetEase(Ease.OutQuad).SetLoops(2, LoopType.Yoyo)
				.SetAutoKill(false)
				.Pause();
		}

		private void SetArrowBrightness(int index, float value, bool force = false)
		{
			if (_arrowBrightness == null || index < 0 || index >= _arrowBrightness.Length || (!force && Mathf.Abs(_arrowBrightness[index] - value) <= 0.0001f))
			{
				return;
			}
			_arrowBrightness[index] = value;
			if (arrows == null || index >= arrows.Length)
			{
				return;
			}
			MeshRenderer renderer = arrows[index];
			if (!(renderer == null) && _arrowPropertyBlocks != null && index < _arrowPropertyBlocks.Length)
			{
				MaterialPropertyBlock propertyBlock = _arrowPropertyBlocks[index];
				if (propertyBlock == null)
				{
					propertyBlock = new MaterialPropertyBlock();
					renderer.GetPropertyBlock(propertyBlock);
					_arrowPropertyBlocks[index] = propertyBlock;
				}
				propertyBlock.SetFloat(BrightnessProp, value);
				renderer.SetPropertyBlock(propertyBlock);
			}
		}

		private void KillAllArrowTweens()
		{
			if (_arrowTweens == null)
			{
				return;
			}
			for (int i = 0; i < _arrowTweens.Length; i++)
			{
				if (_arrowTweens[i] != null && _arrowTweens[i].IsActive())
				{
					_arrowTweens[i].Kill();
				}
				_arrowTweens[i] = null;
			}
		}

		private void OnDestroy()
		{
			KillAllArrowTweens();
		}

		[ContextMenu("Test Start")]
		public void TestStart()
		{
			HandleInteract();
		}

		private void ShowArmor()
		{
			if (armorParent != null)
			{
				armorParent.SetActive(true);
			}
		}

		private void HideArmor()
		{
			if (armorParent != null)
			{
				armorParent.SetActive(false);
			}
		}

		private void DissolveArmor()
		{
			if (Pack.Effector != null)
			{
				IEffector effector = Pack.Effector;
				Action onComplete = HideArmor;
				effector.PlayEffect(EffectType.Break, default(Vector3), default(Quaternion), null, 0.5f, onComplete);
			}
			else
			{
				HideArmor();
			}
		}
	}
}
