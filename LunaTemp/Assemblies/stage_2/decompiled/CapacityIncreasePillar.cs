using System;
using System.Collections.Generic;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using GamePlay.Items;
using Pools;
using UnityEngine;
using UnityEngine.Serialization;

public class CapacityIncreasePillar : StatModifierItem<StatModifierCapacityData>
{
	[Header("Brick Fall Trigger")]
	[SerializeField]
	private Transform bricksRoot;

	[SerializeField]
	private int bricksPerDamage = 1;

	[SerializeField]
	[FormerlySerializedAs("halveBricksPerDamage")]
	private bool reduceBricksPerDamage = false;

	[SerializeField]
	private int maxVisualBricksPerHit = 8;

	[SerializeField]
	private int maxBricksInFlight = 28;

	[SerializeField]
	private int maxVisualBricksPerBurst = 3;

	[SerializeField]
	private float minVisualSpawnInterval = 0.05f;

	[SerializeField]
	private bool batchCapacityGainPerFrame = true;

	[SerializeField]
	private BrickLayer brickLayer;

	[SerializeField]
	private BrickFallSettings _brickFallSettings;

	[Header("Replacement Layers (pooled)")]
	[SerializeField]
	private List<BrickLayer> replacementLayerPrefabs = new List<BrickLayer>();

	[SerializeField]
	private float layerReturnDelay = 1.5f;

	[SerializeField]
	private List<Material> brickMats = new List<Material>();

	[SerializeField]
	private MeshRenderer insideLayerRenderer;

	[Header("Pillar Scale Pulse")]
	[SerializeField]
	private float scaleUp = 1.1f;

	[SerializeField]
	private float scaleUpDuration = 0.1f;

	[SerializeField]
	private float scaleDownDuration = 0.2f;

	[Header("Hit Fly Text")]
	[SerializeField]
	private HitTextFlyEffect hitTextFlyEffect;

	[SerializeField]
	private HitComponent hitComponent;

	[Header("Chain")]
	[SerializeField]
	private bool isChainedPillar = false;

	[SerializeField]
	private LockChain chain;

	private int _scaleStage;

	private float _scaleTimer;

	private Vector3 _baseScale;

	private Vector3 _originalScale;

	private int _nextReplacementIndex;

	[SerializeField]
	private int _currentLayerCount;

	[SerializeField]
	private int _currentBrickIndex;

	private int _bricksInFlight;

	private int _bricksReachedCapacity;

	private int _pendingCapacityGain;

	private float _nextVisualSpawnTime;

	private bool _warnedMissingChain;

	private readonly StatModifierCapacityData _capacityGainData = new StatModifierCapacityData();

	public static event Action<int> OnCapacityBrickDelivered;

	private new void Awake()
	{
		if (_entityType == EntityType.None || _entityType == EntityType.Item)
		{
			_entityType = EntityType.ResourceTower;
		}
		ResolveChain();
		EnsureHitTextEffect(false);
	}

	private void Start()
	{
		_nextReplacementIndex = 0;
		SetupChainFromData();
		_currentLayerCount = 0;
		_currentBrickIndex = ((brickLayer != null && brickLayer.bricks != null && brickLayer.bricks.Count > 0) ? (brickLayer.bricks.Count - 1) : 0);
		_originalScale = base.transform.localScale;
		_baseScale = _originalScale;
		_bricksInFlight = 0;
		_bricksReachedCapacity = 0;
		_pendingCapacityGain = 0;
		_nextVisualSpawnTime = 0f;
	}

	public override void Initialize()
	{
		_entityType = EntityType.ResourceTower;
		HitComponent hitComp = hitComponent;
		if (hitComp != null)
		{
			hitComp.Initialize();
		}
		InitComponent();
		if ((ActiveFlags & CapabilityFlags.Hit) != 0 && Pack.Hitable != this)
		{
			Pack.Hitable.Initialize();
		}
		if ((ActiveFlags & CapabilityFlags.Heal) != 0)
		{
			Pack.Healable.Initialize();
		}
		if ((bool)_tutElement)
		{
			_tutElement.Initialize();
		}
		SetupChainFromData();
		if (TryGetComponent<Rigidbody>(out var rb))
		{
			UnityEngine.Object.Destroy(rb);
		}
		if (TryGetComponent<Collider>(out var col))
		{
			UnityEngine.Object.Destroy(col);
		}
		if (hitComp != null)
		{
			ColliderData colData = hitComp.GetColliderData();
			CollisionSystem.Register(hitComp, hitComp.transform);
		}
		else if ((ActiveFlags & CapabilityFlags.Hit) != 0 && Pack.Hitable != null)
		{
			CollisionSystem.Register(Pack.Hitable, base.transform);
		}
		RegisterEvents(true);
		PrepareInitialBrickLayer();
		_originalScale = base.transform.localScale;
		_baseScale = _originalScale;
		_bricksInFlight = 0;
		_bricksReachedCapacity = 0;
		_pendingCapacityGain = 0;
		_nextVisualSpawnTime = 0f;
		EnsureHitTextEffect(false);
		if (hitTextFlyEffect != null)
		{
			hitTextFlyEffect.enabled = true;
			hitTextFlyEffect.WarmupRuntimeCaches();
		}
	}

	private void PrepareInitialBrickLayer()
	{
		_nextReplacementIndex = 0;
		if (brickLayer != null)
		{
			brickLayer.ResetLayer();
			brickLayer.Despawn(layerReturnDelay);
			brickLayer = null;
		}
		if (replacementLayerPrefabs != null && replacementLayerPrefabs.Count > 0 && replacementLayerPrefabs[0] != null)
		{
			brickLayer = replacementLayerPrefabs[0].Spawn(bricksRoot);
			brickLayer.transform.localPosition = Vector3.zero;
			brickLayer.transform.localRotation = Quaternion.identity;
			brickLayer.transform.localScale = Vector3.one;
			brickLayer.isActivated = true;
			brickLayer.isCached = false;
		}
		_currentLayerCount = 0;
		_currentBrickIndex = ((brickLayer != null && brickLayer.bricks != null && brickLayer.bricks.Count > 0) ? (brickLayer.bricks.Count - 1) : 0);
	}

	protected override void HandleNonWheelCollision(IAttacker source)
	{
		if (isChainedPillar && (bool)chain)
		{
			HandleChainHit();
			return;
		}
		Pack.Healable?.TakeDamage(source);
		if (!(brickLayer == null))
		{
			if (!brickLayer.isActivated)
			{
				brickLayer.isActivated = true;
			}
			int damage = source?.Damage ?? 1;
			if (hitTextFlyEffect != null)
			{
				hitTextFlyEffect.OnHit(Mathf.Max(1, damage));
			}
			TriggerBrickFall(source?.Position ?? base.transform.position, damage);
			PlayScalePulse();
		}
	}

	protected override void HandleWheelCollision()
	{
		if (isChainedPillar && (bool)chain)
		{
			HandleChainHit();
			return;
		}
		PlayScalePulse();
		base.HandleWheelCollision();
	}

	private void HandleChainHit()
	{
		if (!(chain == null))
		{
			chain.ApplyDamage();
			if (Data != null)
			{
				Data.Armor = Mathf.Max(0, chain.RemainingHealth);
			}
			if (chain.RemainingHealth < 1)
			{
				chain.PlayBreakAnimation();
				Pack.Effector.PlayEffect(EffectType.Break);
				isChainedPillar = false;
			}
		}
	}

	private void SetupChainFromData()
	{
		int armor = ((Data != null) ? Data.Armor : 0);
		isChainedPillar = armor > 0;
		ResolveChain();
		if (chain != null)
		{
			chain.AutoBind();
			chain.Initialize(armor);
			if (!isChainedPillar)
			{
				chain.gameObject.SetActive(false);
			}
		}
	}

	private void ResolveChain()
	{
		if (!(chain != null) && !_warnedMissingChain && isChainedPillar)
		{
			_warnedMissingChain = true;
		}
	}

	private void TriggerBrickFall(Vector3 attackerWorldPos, int damage)
	{
		if (_brickFallSettings == null || brickLayer == null || brickLayer.bricks == null || brickLayer.bricks.Count == 0)
		{
			return;
		}
		Vector3 outwardDirection = brickLayer.transform.position - attackerWorldPos;
		outwardDirection.y = 0f;
		if (outwardDirection.sqrMagnitude < 0.0001f)
		{
			outwardDirection = Vector3.forward;
		}
		outwardDirection.Normalize();
		int safeDamage = Mathf.Max(1, damage);
		int logicalBrickCount = Mathf.Max(1, bricksPerDamage * safeDamage);
		int visualBrickCount = logicalBrickCount;
		if (reduceBricksPerDamage)
		{
			visualBrickCount = Mathf.Max(1, Mathf.CeilToInt((float)logicalBrickCount * 0.2f));
		}
		if (maxVisualBricksPerHit > 0)
		{
			visualBrickCount = Mathf.Min(visualBrickCount, maxVisualBricksPerHit);
		}
		if (maxBricksInFlight > 0)
		{
			int room = Mathf.Max(0, maxBricksInFlight - _bricksInFlight);
			visualBrickCount = Mathf.Min(visualBrickCount, room);
		}
		if (maxVisualBricksPerBurst > 0)
		{
			visualBrickCount = Mathf.Min(visualBrickCount, maxVisualBricksPerBurst);
		}
		int capacityUnit = 1;
		if (_brickFallSettings != null && _brickFallSettings.CapacityData != null)
		{
			capacityUnit = Mathf.Max(1, _brickFallSettings.CapacityData.Value);
		}
		int logicalCapacity = logicalBrickCount * capacityUnit;
		float spawnInterval = Mathf.Max(0f, minVisualSpawnInterval);
		if (spawnInterval > 0f && Time.time < _nextVisualSpawnTime)
		{
			QueueCapacityGain(logicalCapacity);
			CapacityIncreasePillar.OnCapacityBrickDelivered?.Invoke(logicalCapacity);
			return;
		}
		_nextVisualSpawnTime = Time.time + spawnInterval;
		int remainingCapacity = logicalCapacity;
		int spawnedVisualCount = 0;
		for (int i = 0; i < visualBrickCount; i++)
		{
			if (_currentBrickIndex < 0)
			{
				SpawnReplacementForLayer(_currentLayerCount, brickLayer);
				if (_currentBrickIndex < 0)
				{
					break;
				}
			}
			if (_currentBrickIndex >= brickLayer.bricks.Count)
			{
				_currentBrickIndex = brickLayer.bricks.Count - 1;
			}
			CapacityBrick brick = brickLayer.bricks[_currentBrickIndex];
			_currentBrickIndex--;
			if (!(brick == null))
			{
				spawnedVisualCount++;
				Vector3 brickOutward = brick.transform.position - base.transform.position;
				brickOutward.y = 0f;
				if (brickOutward.sqrMagnitude < 0.0001f)
				{
					brickOutward = Vector3.forward;
				}
				brickOutward.Normalize();
				if (!brick.gameObject.activeSelf)
				{
					brick.gameObject.SetActive(true);
				}
				_bricksInFlight++;
				int bricksLeftIncludingCurrent = Mathf.Max(1, visualBrickCount - i);
				int capacityForThisBrick = Mathf.Max(1, Mathf.CeilToInt((float)remainingCapacity / (float)bricksLeftIncludingCurrent));
				remainingCapacity = Mathf.Max(0, remainingCapacity - capacityForThisBrick);
				brick.SetCapacityValue(capacityForThisBrick);
				brick.StartFall(brickOutward);
				brick.OnReachedCapacityBar -= OnBrickReachedCapacity;
				brick.OnReachedCapacityBar += OnBrickReachedCapacity;
			}
		}
		if (remainingCapacity > 0)
		{
			QueueCapacityGain(remainingCapacity);
			CapacityIncreasePillar.OnCapacityBrickDelivered?.Invoke(remainingCapacity);
		}
		if (spawnedVisualCount == 0)
		{
			FlushQueuedCapacityGain();
		}
	}

	private void PlayScalePulse()
	{
		_scaleStage = 1;
		_scaleTimer = 0f;
		_baseScale = base.transform.localScale;
	}

	private void Update()
	{
		if (_scaleStage == 0 && _pendingCapacityGain <= 0)
		{
			return;
		}
		if (_scaleStage != 0)
		{
			_scaleTimer += Time.deltaTime;
			if (_scaleStage == 1)
			{
				float t2 = Mathf.Clamp01(_scaleTimer / Mathf.Max(0.0001f, scaleUpDuration));
				base.transform.localScale = Vector3.Lerp(_baseScale, _originalScale * scaleUp, t2);
				if (t2 >= 1f)
				{
					_scaleStage = 2;
					_scaleTimer = 0f;
				}
			}
			else if (_scaleStage == 2)
			{
				float t = Mathf.Clamp01(_scaleTimer / Mathf.Max(0.0001f, scaleDownDuration));
				base.transform.localScale = Vector3.Lerp(_originalScale * scaleUp, _originalScale, t);
				if (t >= 1f)
				{
					base.transform.localScale = _originalScale;
					_scaleStage = 0;
					_scaleTimer = 0f;
				}
			}
		}
		FlushQueuedCapacityGain();
	}

	private void OnDisable()
	{
		FlushQueuedCapacityGain();
	}

	private void OnBrickReachedCapacity(int gained)
	{
		_bricksInFlight = Mathf.Max(0, _bricksInFlight - 1);
		_bricksReachedCapacity++;
		QueueCapacityGain(gained);
		CapacityIncreasePillar.OnCapacityBrickDelivered?.Invoke(gained);
	}

	private void QueueCapacityGain(int gained)
	{
		int safeGain = Mathf.Max(1, gained);
		if (!batchCapacityGainPerFrame)
		{
			ApplyCapacityGain(safeGain);
		}
		else
		{
			_pendingCapacityGain += safeGain;
		}
	}

	private void FlushQueuedCapacityGain()
	{
		if (_pendingCapacityGain > 0)
		{
			int gain = _pendingCapacityGain;
			_pendingCapacityGain = 0;
			ApplyCapacityGain(gain);
		}
	}

	private void ApplyCapacityGain(int gained)
	{
		if (!(MonoSingleton<GameplayManager>.Instance == null))
		{
			if (_brickFallSettings != null && _brickFallSettings.CapacityData != null)
			{
				_capacityGainData.Type = _brickFallSettings.CapacityData.Type;
				_capacityGainData.Value = Mathf.Max(1, gained);
				_capacityGainData.Armor = 0;
				MonoSingleton<GameplayManager>.Instance.ChangeStatModifierData(_capacityGainData);
			}
			else
			{
				_capacityGainData.Type = StatType.EvolutionPoint;
				_capacityGainData.Value = Mathf.Max(1, gained);
				_capacityGainData.Armor = 0;
				MonoSingleton<GameplayManager>.Instance.ChangeStatModifierData(_capacityGainData);
			}
		}
	}

	private void SpawnReplacementForLayer(int layerIndex, BrickLayer finishedLayer)
	{
		if (finishedLayer != null)
		{
			finishedLayer.isActivated = true;
			finishedLayer.isCached = true;
			finishedLayer.Despawn(layerReturnDelay);
		}
		if (replacementLayerPrefabs != null && replacementLayerPrefabs.Count != 0)
		{
			_nextReplacementIndex++;
			if (_nextReplacementIndex >= replacementLayerPrefabs.Count)
			{
				_nextReplacementIndex = replacementLayerPrefabs.Count - 1;
			}
			BrickLayer newLayer = replacementLayerPrefabs[_nextReplacementIndex].Spawn(bricksRoot);
			newLayer.transform.localPosition = Vector3.zero;
			newLayer.transform.localRotation = Quaternion.identity;
			newLayer.transform.localScale = bricksRoot.localScale;
			newLayer.isActivated = true;
			brickLayer = newLayer;
			if (insideLayerRenderer != null && brickMats != null && brickMats.Count > 0)
			{
				int matIndex = Mathf.Clamp(_nextReplacementIndex, 0, brickMats.Count - 1);
				insideLayerRenderer.sharedMaterial = brickMats[matIndex];
			}
			_currentLayerCount++;
			_currentBrickIndex = ((newLayer.bricks != null) ? (newLayer.bricks.Count - 1) : 0);
		}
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

	protected override void DespawnInterval()
	{
		base.DespawnInterval();
	}
}
