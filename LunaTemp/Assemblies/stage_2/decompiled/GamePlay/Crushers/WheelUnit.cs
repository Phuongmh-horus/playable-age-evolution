using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GamePlay.Characters;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using GamePlay.Inputs;
using Pools;
using UnityEngine;

namespace GamePlay.Crushers
{
	public class WheelUnit : PoolEntity, IHitable, IComponent, IAttacker
	{
		private struct SlotOutlineVisualState
		{
			public int ColorPropertyId;

			public bool HasEmission;

			public Color BaseColor;
		}

		private static readonly int SlotBaseColorId = Shader.PropertyToID("_BaseColor");

		private static readonly int SlotColorId = Shader.PropertyToID("_Color");

		private static readonly int SlotEmissionColorId = Shader.PropertyToID("_EmissionColor");

		[Header("Hierarchy References")]
		public Transform fullBody;

		public Transform visualModel;

		public Transform unitSpawnPoint;

		[Header("Hit Settings")]
		[SerializeField]
		private HitComponent hitComponent;

		[Header("Attack Settings")]
		[SerializeField]
		private AttackComponent attackComponent;

		[Header("Arrow - Anchor")]
		[SerializeField]
		protected Transform arrowModel;

		[SerializeField]
		protected List<GameObject> anchorObjects = new List<GameObject>();

		[Header("Variable")]
		[SerializeField]
		private WheelVariable variable;

		[Header("Config Fallback")]
		[SerializeField]
		private CharacterListDataSO overrideCharacterList;

		[Header("Pre-baked Data")]
		public List<Transform> preBakedSlots = new List<Transform>();

		public List<MeshRenderer> outlineSlots = new List<MeshRenderer>();

		[Header("Wheel Animation")]
		[SerializeField]
		private List<Animator> wheelAnimators = new List<Animator>();

		[SerializeField]
		private string wheelActiveTrigger = "Active";

		[Header("Playable Movement")]
		[SerializeField]
		private float fallbackForwardSpeed = 6f;

		[SerializeField]
		private float fallbackSpeedChangeRate = 2f;

		[Header("Input Settings")]
		[Tooltip("Độ nhạy vuốt ngang theo cơ chế delta (không phải chạm đâu tới đó).")]
		[SerializeField]
		private float inputSensitivity = 0.015f;

		[Tooltip("Tăng tốc độ wheel bám theo target X để giảm cảm giác trễ tay.")]
		[SerializeField]
		[Min(1f)]
		private float strafeFollowMultiplier = 2f;

		[Header("Collision Culling")]
		[SerializeField]
		private float collisionCheckRangeX = 7f;

		[SerializeField]
		private float collisionCheckRangeZ = 22f;

		[Header("Runtime Spawn Cap")]
		[SerializeField]
		[Min(1f)]
		private int maxActiveSpawnedUnits = 220;

		[SerializeField]
		private bool despawnOldestWhenOverCap = true;

		private const int HardMaxActiveSpawnedUnits = 96;

		[Header("Trigger SFX")]
		[SerializeField]
		private AudioClipName triggerSfx = AudioClipName.None;

		[SerializeField]
		private AudioClipName addCardSfx = AudioClipName.SFX_DropCard;

		[Header("SFX Fallback (Playable)")]
		[SerializeField]
		private AudioSource sfxSource;

		private static AudioClip _cachedDropCardClip;

		private bool _rotationSynced;

		private bool _warnedUnsupportedCardType;

		[Header("Arrow Kick Settings")]
		[SerializeField]
		private float arrowKickForce = 12f;

		[SerializeField]
		private float arrowMaxAngle = 20f;

		[SerializeField]
		private float kickDuration = 0.08f;

		[SerializeField]
		private float returnDuration = 0.12f;

		[Header("Playable Customization")]
		[SerializeField]
		private bool useCustomSettings = false;

		[SerializeField]
		private int customTotalSlots = 8;

		[SerializeField]
		private float customForwardSpeed = 6f;

		[SerializeField]
		private float customTurnDuration = 1.5f;

		[SerializeField]
		private float customRadius = 1.55f;

		[SerializeField]
		private float customLayerHeight = 0.5f;

		[SerializeField]
		private float customUnitHorizontalSpace = 0.8f;

		[SerializeField]
		private float customXLimit = 4f;

		[SerializeField]
		private WheelState currentState = WheelState.Idle;

		private List<WheelCardRuntimeData>[] _slotsMap;

		private List<CardUnit>[] _visualSlotsMap;

		private List<CardUnit> _cardsMap = new List<CardUnit>();

		private List<WheelCardRuntimeData> _runtimeCards = new List<WheelCardRuntimeData>();

		private readonly Queue<CharacterUnit> _activeSpawnedUnits = new Queue<CharacterUnit>();

		private int _cachedTotalCards = 0;

		private List<CardSpawnRequestData> _queuedRequests = new List<CardSpawnRequestData>();

		private readonly HashSet<int> _currentEnemyContactIds = new HashSet<int>();

		private readonly HashSet<int> _previousEnemyContactIds = new HashSet<int>();

		private int _lastEnemyHitFrame = -1;

		private bool _wheelEventsRegistered;

		private bool _outlineSlotsUseFallbackTint;

		private readonly Dictionary<MeshRenderer, SlotOutlineVisualState> _slotOutlineVisualStates = new Dictionary<MeshRenderer, SlotOutlineVisualState>();

		private MaterialPropertyBlock _slotOutlineMpb;

		private float _targetX = 0f;

		private Vector3 _lastMousePos;

		private bool _isDragging = false;

		private float _currentForwardSpeed;

		private float _knockbackTimer;

		private Vector3 _knockbackStartPos;

		private Vector3 _knockbackTargetPos;

		private InputManager _cachedInputManager;

		private float _totalRotation = 0f;

		private int _currentSlotIndex = 0;

		private float _anglePerSlot;

		private float _angleAccumulator;

		[Header("Spawn Timing")]
		[SerializeField]
		private float spawnLeadAngle = 6f;

		private Quaternion _arrowInitialRotation;

		private float _currentDeflection;

		private Coroutine _arrowKickRoutine;

		private float _cachedCardDelaySeconds = -1f;

		private WaitForSeconds _cachedCardDelayWait;

		private CharacterListDataSO _characterList;

		public int Damage => 0;

		public Vector2 Size
		{
			get
			{
				if (hitComponent != null)
				{
					ColliderData col = hitComponent.GetColliderData();
					switch (col.Type)
					{
					case ShapeType.Box:
						return new Vector2(Mathf.Abs(col.Size.x) * 2f, Mathf.Abs(col.Size.z) * 2f);
					default:
					{
						float r = Mathf.Max(Mathf.Abs(col.Size.x), Mathf.Abs(col.Size.z));
						return new Vector2(r * 2f, r * 2f);
					}
					}
				}
				return new Vector2(3f, 3f);
			}
		}

		public uint TargetMask => 1378136u;

		public bool IsActive => currentState == WheelState.Active || currentState == WheelState.SpawningCard || currentState == WheelState.Idle;

		public int TotalSlots => useCustomSettings ? customTotalSlots : ((variable != null) ? variable.TotalSlots : 8);

		public float ForwardSpeedVal => useCustomSettings ? customForwardSpeed : ((variable != null) ? variable.ForwardSpeed : 6f);

		public float TurnDuration => useCustomSettings ? customTurnDuration : ((variable != null) ? variable.TurnDuration : 1.5f);

		public float Radius => useCustomSettings ? customRadius : ((variable != null) ? variable.Radius : 1.55f);

		public float LayerHeight => useCustomSettings ? customLayerHeight : ((variable != null) ? variable.LayerHeight : 0.5f);

		public float UnitHorizontalSpace => useCustomSettings ? customUnitHorizontalSpace : ((variable != null) ? variable.UnitHorizontalSpace : 0.8f);

		public float XLimit => useCustomSettings ? customXLimit : ((variable != null) ? variable.XLimit : 4f);

		public new Transform Transform => base.transform;

		public Vector3 Position => (fullBody != null) ? fullBody.position : base.transform.position;

		public event Action<WheelState> OnStateChanged = delegate
		{
		};

		public event Action<IAttacker> OnHitComplete;

		public event Action<IHitable> OnAttackComplete;

		public void OnAttackSucceed(IHitable target)
		{
			this.OnAttackComplete?.Invoke(target);
		}

		public void Setup(int damage)
		{
		}

		public void Initialize()
		{
			_entityType = EntityType.Wheel;
			ResetLogicData();
			EnsureInitialized();
			InitializeComponents();
		}

		private void ResetLogicData()
		{
			_currentSlotIndex = 0;
			_angleAccumulator = 0f;
			_totalRotation = 0f;
			_rotationSynced = false;
			_warnedUnsupportedCardType = false;
			_lastEnemyHitFrame = -1;
			_currentEnemyContactIds.Clear();
			_previousEnemyContactIds.Clear();
			ClearActiveSpawnedUnits();
			ClearCardsOnly();
			_queuedRequests.Clear();
		}

		private void ClearCardsOnly()
		{
			_cachedTotalCards = 0;
			if (_slotsMap != null)
			{
				List<WheelCardRuntimeData>[] slotsMap = _slotsMap;
				foreach (List<WheelCardRuntimeData> list2 in slotsMap)
				{
					list2.Clear();
				}
			}
			if (_visualSlotsMap != null)
			{
				List<CardUnit>[] visualSlotsMap = _visualSlotsMap;
				foreach (List<CardUnit> list in visualSlotsMap)
				{
					list.Clear();
				}
			}
			foreach (CardUnit c in _cardsMap)
			{
				if (c != null)
				{
					UnityEngine.Object.Destroy(c.gameObject);
				}
			}
			_cardsMap.Clear();
			_runtimeCards.Clear();
			SetupVisualAnchors();
			DisableAllSlotOutlines();
		}

		private void InitializeComponents()
		{
			if (hitComponent != null)
			{
				hitComponent.Initialize();
			}
			if (attackComponent != null)
			{
				attackComponent.Initialize();
			}
		}

		public void Dispose()
		{
		}

		public ColliderData GetColliderData()
		{
			ColliderData result = default(ColliderData);
			result.Type = ShapeType.Cylinder;
			result.Size = new Vector3(1.2f, 2f, 1.2f);
			result.Offset = 0f;
			result.CategoryBits = 2u;
			return result;
		}

		public void OnHit(IAttacker source)
		{
			ApplyEnemyHit(true);
			this.OnHitComplete?.Invoke(source);
		}

		protected override void Awake()
		{
			base.Awake();
			_entityType = EntityType.Wheel;
			maxActiveSpawnedUnits = Mathf.Clamp(maxActiveSpawnedUnits, 1, 96);
			if (fullBody == null)
			{
				fullBody = base.transform;
			}
			if (arrowModel != null)
			{
				_arrowInitialRotation = arrowModel.localRotation;
			}
		}

		private void Start()
		{
			_entityType = EntityType.Wheel;
			EnsureInitialized();
			_cachedInputManager = InputManager.Instance;
			_currentForwardSpeed = GetForwardSpeed();
			EnsureWheelAnimatorsResolved();
			if (currentState == WheelState.Active)
			{
				TriggerWheelActiveAnimation();
			}
			EnsureOutlineSlotsResolved();
			SetupVisualAnchors();
			DisableAllSlotOutlines();
			if ((bool)fullBody)
			{
				_targetX = fullBody.localPosition.x;
			}
			RegisterWheelEvents(true);
			Rigidbody rb = GetComponent<Rigidbody>();
			if (rb == null)
			{
				rb = base.gameObject.AddComponent<Rigidbody>();
				rb.isKinematic = true;
				rb.useGravity = false;
			}
			Collider col = GetComponent<Collider>();
			if (col == null)
			{
				SphereCollider sphere = base.gameObject.AddComponent<SphereCollider>();
				sphere.isTrigger = true;
				sphere.radius = 1.5f;
				sphere.center = Vector3.zero;
			}
			else if (!col.isTrigger)
			{
				col.isTrigger = true;
			}
			EnemyProjectileSystem.RegisterPlayer(this);
		}

		private void OnDisable()
		{
			RegisterWheelEvents(false);
			_currentEnemyContactIds.Clear();
			_previousEnemyContactIds.Clear();
			_lastEnemyHitFrame = -1;
			if (Application.isPlaying && MonoSingleton<EnemyProjectileSystem>.Instance != null)
			{
				EnemyProjectileSystem.UnregisterPlayer();
			}
			ClearActiveSpawnedUnits();
		}

		private void RegisterWheelEvents(bool register)
		{
			if (register)
			{
				if (!_wheelEventsRegistered)
				{
					GameEventBus.OnAddWheelCard = (Action)Delegate.Combine(GameEventBus.OnAddWheelCard, new Action(HandleAddWheelCardEvent));
					GameEventBus.OnBoostWheelCard = (Action)Delegate.Combine(GameEventBus.OnBoostWheelCard, new Action(HandleBoostWheelCardLevelUpOnly));
					_wheelEventsRegistered = true;
				}
			}
			else if (_wheelEventsRegistered)
			{
				GameEventBus.OnAddWheelCard = (Action)Delegate.Remove(GameEventBus.OnAddWheelCard, new Action(HandleAddWheelCardEvent));
				GameEventBus.OnBoostWheelCard = (Action)Delegate.Remove(GameEventBus.OnBoostWheelCard, new Action(HandleBoostWheelCardLevelUpOnly));
				_wheelEventsRegistered = false;
			}
		}

		private void HandleAddWheelCardEvent()
		{
			if (TryGetPlayerWheelData(out var wheelData))
			{
				AddCards(new List<CardSpawnRequestData>
				{
					new CardSpawnRequestData(wheelData.CardLevel, 1, CardType.Character)
				}, CardSpawnEffectType.Drop);
			}
		}

		private void HandleBoostWheelCardLevelUpOnly()
		{
			if (TryGetPlayerWheelData(out var wheelData))
			{
				RebuildCharacterCards(wheelData.CardLevel);
			}
		}

		private void RebuildCharacterCards(int newCharacterLevel)
		{
			if (_runtimeCards == null || _runtimeCards.Count == 0)
			{
				return;
			}
			int safeLevel = Mathf.Max(1, newCharacterLevel);
			List<WheelCardRuntimeData> snapshot = new List<WheelCardRuntimeData>(_runtimeCards.Count);
			for (int j = 0; j < _runtimeCards.Count; j++)
			{
				WheelCardRuntimeData card = _runtimeCards[j];
				if (card.IsCharacter)
				{
					card.Level = safeLevel;
				}
				snapshot.Add(card);
			}
			ClearCardsOnly();
			for (int i = 0; i < snapshot.Count; i++)
			{
				SpawnSingleCard(snapshot[i], CardSpawnEffectType.None);
			}
		}

		private bool TryGetPlayerWheelData(out WheelData wheelData)
		{
			wheelData = null;
			if (DataManager.PlayerData == null)
			{
				return false;
			}
			wheelData = DataManager.PlayerData.WheelData;
			return wheelData != null;
		}

		private void EnsureInitialized()
		{
			if (variable == null)
			{
				if (MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.gamePlayVariable != null)
				{
					variable = MonoSingleton<GameplayManager>.Instance.gamePlayVariable.WheelVariable;
				}
				if (variable == null && MonoSingleton<ConfigHolder>.Instance != null && MonoSingleton<ConfigHolder>.Instance.GamePlayVariable != null)
				{
					variable = MonoSingleton<ConfigHolder>.Instance.GamePlayVariable.WheelVariable;
				}
			}
			if (_characterList == null)
			{
				if (MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.PlayableEra != null)
				{
					_characterList = MonoSingleton<GameplayManager>.Instance.PlayableEra.CharacterList;
				}
				if (_characterList == null && MonoSingleton<ConfigHolder>.Instance != null)
				{
					EraDataSO era = MonoSingleton<ConfigHolder>.Instance.GetCurrentEraConfig();
					if (era != null)
					{
						_characterList = era.CharacterList;
					}
				}
				if (_characterList == null)
				{
					_characterList = overrideCharacterList;
				}
			}
			if ((_slotsMap != null && _slotsMap.Length != TotalSlots) || (_visualSlotsMap != null && _visualSlotsMap.Length != TotalSlots))
			{
				ResetLogicData();
			}
			if (_slotsMap == null || _slotsMap.Length != TotalSlots || _visualSlotsMap == null || _visualSlotsMap.Length != TotalSlots)
			{
				int slots = TotalSlots;
				_slotsMap = new List<WheelCardRuntimeData>[slots];
				_visualSlotsMap = new List<CardUnit>[slots];
				for (int i = 0; i < slots; i++)
				{
					_slotsMap[i] = new List<WheelCardRuntimeData>();
					_visualSlotsMap[i] = new List<CardUnit>();
				}
				_anglePerSlot = 360f / (float)slots;
				DisableAllSlotOutlines();
			}
		}

		private void Update()
		{
			if (currentState == WheelState.Idle || !GameplayManager.IsGameStarted)
			{
				return;
			}
			float dt = Time.deltaTime;
			if (currentState == WheelState.KnockBack)
			{
				_knockbackTimer += dt;
				float duration = ((variable != null) ? Mathf.Max(variable.KnockbackDuration, 0.01f) : 0.3f);
				float t = Mathf.Clamp01(_knockbackTimer / duration);
				base.transform.position = Vector3.Lerp(_knockbackStartPos, _knockbackTargetPos, t);
				if (_knockbackTimer >= duration)
				{
					_knockbackTimer = 0f;
					SetState(WheelState.Active);
				}
			}
			else
			{
				float targetSpeed = GetForwardSpeed();
				if (currentState == WheelState.SpawningCard && variable != null)
				{
					targetSpeed *= variable.SlowMotionSpeedMultiplier;
				}
				float speedChangeRate = Mathf.Max(0.01f, fallbackSpeedChangeRate);
				_currentForwardSpeed = Mathf.Lerp(_currentForwardSpeed, targetSpeed, dt * speedChangeRate);
				base.transform.position += base.transform.forward * (_currentForwardSpeed * dt);
				if (_cachedInputManager == null)
				{
					_cachedInputManager = InputManager.Instance;
				}
				float inputDelta = ((_cachedInputManager != null) ? _cachedInputManager.GetMoveDelta() : 0f);
				float inputGain = Mathf.Clamp(inputSensitivity * 100f, 0.5f, 3f);
				float scaledInputDelta = inputDelta * inputGain;
				float strafeMult = ((variable != null) ? variable.StrafeMultiplier : 0.15f);
				float tempTargetX = _targetX + scaledInputDelta * strafeMult;
				tempTargetX = Mathf.Clamp(tempTargetX, 0f - XLimit, XLimit);
				Vector3 localPos = fullBody.localPosition;
				float baseSmoothness = ((variable != null) ? variable.MoveSmoothness : 0.15f);
				float effectiveSmoothness = Mathf.Clamp01(baseSmoothness * Mathf.Max(1f, strafeFollowMultiplier));
				float newX = Mathf.Lerp(localPos.x, tempTargetX, effectiveSmoothness);
				fullBody.localPosition = new Vector3(newX, localPos.y, localPos.z);
				_targetX = tempTargetX;
			}
			HandleRotation(dt, _currentForwardSpeed);
			CollisionSystem collisionSystem = CollisionSystem.Instance;
			if (collisionSystem != null && collisionSystem.Count > 0)
			{
				_currentEnemyContactIds.Clear();
				Vector3 myPos = ((fullBody != null) ? fullBody.position : base.transform.position);
				Vector2 mySize = Size;
				uint myMask = TargetMask;
				int count = collisionSystem.Count;
				float myHalfX = mySize.x * 0.5f;
				float myHalfZ = mySize.y * 0.5f;
				float preCullX = Mathf.Max(myHalfX + 1f, collisionCheckRangeX);
				float preCullZ = Mathf.Max(myHalfZ + 1f, collisionCheckRangeZ);
				for (int i = 0; i < count; i++)
				{
					IHitable target = collisionSystem.GetTargetBySortedIndex(i);
					if (target == null || !target.IsActive || target == this)
					{
						continue;
					}
					Transform targetTr = collisionSystem.GetTransform(i);
					if (targetTr == null)
					{
						continue;
					}
					Vector3 tPos = targetTr.position;
					float distX = Mathf.Abs(tPos.x - myPos.x);
					float distZ = Mathf.Abs(tPos.z - myPos.z);
					if (distX > preCullX || distZ > preCullZ)
					{
						continue;
					}
					ColliderData colData = collisionSystem.GetColliderData(i);
					uint categoryBits = ((colData.CategoryBits != 0) ? colData.CategoryBits : ((uint)(1 << (int)target.EntityType)));
					if ((myMask & categoryBits) == 0)
					{
						continue;
					}
					float tHalfX = Mathf.Abs(colData.Size.x);
					float tHalfZ = Mathf.Abs(colData.Size.z);
					if (colData.Type != ShapeType.Box)
					{
						tHalfZ = Mathf.Max(tHalfX, tHalfZ);
						tHalfX = tHalfZ;
					}
					bool hitX = distX <= myHalfX + tHalfX;
					bool hitZ = distZ <= myHalfZ + tHalfZ;
					if (hitX && hitZ)
					{
						if (target.EntityType == EntityType.Enemy)
						{
							int enemyInstanceId = targetTr.GetInstanceID();
							_currentEnemyContactIds.Add(enemyInstanceId);
							if (!_previousEnemyContactIds.Contains(enemyInstanceId))
							{
								HandleCollisionWithEnemy();
								target.OnHit(this);
							}
						}
						else if (target.EntityType == EntityType.CapacityFactory || target.EntityType == EntityType.CapacityGate || target.EntityType == EntityType.ResourceTower || target.EntityType == EntityType.PowerGate || target.EntityType == EntityType.Item || target.EntityType == EntityType.FinishTrigger || target.EntityType == EntityType.FinishTower || target.EntityType == EntityType.GateNewEra)
						{
							target.OnHit(this);
						}
					}
					else if (distX < 5f && !(distZ < 5f))
					{
					}
				}
				_previousEnemyContactIds.Clear();
				_previousEnemyContactIds.UnionWith(_currentEnemyContactIds);
			}
			else
			{
				_previousEnemyContactIds.Clear();
				_currentEnemyContactIds.Clear();
			}
		}

		private void HandleInput()
		{
			if (currentState != WheelState.Active && currentState != WheelState.SpawningCard)
			{
				return;
			}
			bool isTouching = Input.touchCount > 0;
			if (isTouching)
			{
				Touch touch = Input.GetTouch(0);
				if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
				{
					_isDragging = false;
				}
				else
				{
					_isDragging = true;
				}
			}
			else if (Input.GetMouseButton(0))
			{
				_isDragging = true;
			}
			else if (Input.GetMouseButtonUp(0))
			{
				_isDragging = false;
			}
			if (_isDragging)
			{
				float screenX = (isTouching ? Input.GetTouch(0).position.x : Input.mousePosition.x);
				float screenWidth = ((Screen.width > 0) ? ((float)Screen.width) : 1920f);
				float normalizedX = screenX / screenWidth;
				float mappedX = (_targetX = (normalizedX - 0.5f) * 2f * XLimit);
			}
		}

		private void HandleRotation(float dt, float currentSpeed)
		{
			if (!(visualModel == null))
			{
				float rotateSpeed = 0f;
				rotateSpeed = ((!(TurnDuration > 0f)) ? (currentSpeed * 30f) : (360f / TurnDuration));
				float deltaAngle = rotateSpeed * dt;
				_totalRotation += deltaAngle;
				visualModel.localRotation = Quaternion.Euler(0f, _totalRotation, 0f);
				_angleAccumulator += deltaAngle;
				float triggerAngle = Mathf.Clamp(_anglePerSlot - Mathf.Abs(spawnLeadAngle), 0.1f, _anglePerSlot);
				while (_angleAccumulator >= triggerAngle)
				{
					_angleAccumulator -= _anglePerSlot;
					SpawnFromSlot(_currentSlotIndex);
					_currentSlotIndex++;
					int currentSlots = ((_slotsMap != null) ? _slotsMap.Length : TotalSlots);
					_currentSlotIndex %= currentSlots;
				}
			}
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void HandleCollisionWithEnemy()
		{
			ApplyEnemyHit(true);
		}

		private void ApplyEnemyHit(bool applyKnockback)
		{
			if (_lastEnemyHitFrame != Time.frameCount)
			{
				_lastEnemyHitFrame = Time.frameCount;
				if (applyKnockback && currentState != WheelState.KnockBack)
				{
					SetState(WheelState.KnockBack);
					_knockbackTimer = 0f;
					_knockbackStartPos = base.transform.position;
					float knockbackDistance = ((variable != null) ? variable.KnockbackDistance : 1f);
					_knockbackTargetPos = base.transform.position - base.transform.forward * knockbackDistance;
				}
				RemoveCard(1);
			}
		}

		public void AddCards(List<CardSpawnRequestData> requests, CardSpawnEffectType effectType)
		{
			if (requests == null || requests.Count == 0)
			{
				Debug.LogWarning("[WheelUnit] AddCards ABORTED: requests is null or empty!");
				return;
			}
			List<CardSpawnRequestData> snapshot = new List<CardSpawnRequestData>(requests);
			_queuedRequests.Clear();
			_queuedRequests.AddRange(snapshot);
			StartCoroutine(CoSpawnCards(snapshot, effectType));
		}

		private IEnumerator CoSpawnCards(List<CardSpawnRequestData> requests, CardSpawnEffectType effectType)
		{
			bool spawnInstant = effectType == CardSpawnEffectType.DropWithoutAction;
			CardSpawnEffectType spawnEffect = ((!spawnInstant) ? effectType : CardSpawnEffectType.None);
			if (effectType == CardSpawnEffectType.Drop)
			{
				SetState(WheelState.SpawningCard);
			}
			WaitForSeconds delayWait = null;
			if (!spawnInstant && effectType != 0)
			{
				float delayPerCard = ((variable != null) ? variable.DelayPerCard : 0.05f);
				delayWait = GetCardDelayWait(delayPerCard);
			}
			foreach (CardSpawnRequestData req in requests)
			{
				if (!TryNormalizeCardRequest(req, out var normalizedReq))
				{
					continue;
				}
				for (int i = 0; i < normalizedReq.Amount; i++)
				{
					SpawnSingleCard(normalizedReq, spawnEffect);
					if (!spawnInstant && effectType != 0)
					{
						if (delayWait != null)
						{
							yield return delayWait;
						}
						else
						{
							yield return null;
						}
					}
				}
			}
			if (effectType == CardSpawnEffectType.Drop)
			{
				SetState(WheelState.Active);
			}
			_queuedRequests.Clear();
		}

		private WaitForSeconds GetCardDelayWait(float delaySeconds)
		{
			if (delaySeconds <= 0f)
			{
				return null;
			}
			if (_cachedCardDelayWait == null || !Mathf.Approximately(_cachedCardDelaySeconds, delaySeconds))
			{
				_cachedCardDelaySeconds = delaySeconds;
				_cachedCardDelayWait = new WaitForSeconds(delaySeconds);
			}
			return _cachedCardDelayWait;
		}

		private void SpawnSingleCard(NormalizedCardSpawnRequest req, CardSpawnEffectType effectType)
		{
			SpawnSingleCard(new WheelCardRuntimeData(req.Id, req.Level, req.CardType), effectType);
		}

		private void SpawnSingleCard(WheelCardRuntimeData runtimeCard, CardSpawnEffectType effectType)
		{
			EnsureInitialized();
			if (_characterList == null || variable == null)
			{
				Debug.LogError($"[WheelUnit] SpawnSingleCard Failed! _characterList={_characterList != null} variable={variable != null}");
				return;
			}
			int totalSlots = TotalSlots;
			int slotIdx = _cachedTotalCards % totalSlots;
			Transform slotParent = ((preBakedSlots.Count > slotIdx) ? preBakedSlots[slotIdx] : fullBody);
			List<WheelCardRuntimeData> slotList = _slotsMap[slotIdx];
			List<CardUnit> visualSlotList = ((_visualSlotsMap != null && slotIdx < _visualSlotsMap.Length) ? _visualSlotsMap[slotIdx] : null);
			int currentLayer = slotList.Count;
			float layerHeight = LayerHeight;
			if (!runtimeCard.IsCharacter)
			{
				if (!_warnedUnsupportedCardType)
				{
					Debug.LogWarning("[WheelUnit] Hero card flow is not wired in playable yet (missing HeroList/HeroUnit integration). Card request skipped.");
					_warnedUnsupportedCardType = true;
				}
				return;
			}
			int level = Mathf.Max(1, runtimeCard.Level);
			CharacterListDataSO.CharacterEntry charData = _characterList.GetCharacterByLevel(level);
			if (charData == null)
			{
				Debug.LogError($"[WheelUnit] SpawnSingleCard Failed! No CharacterEntry for level {level}");
				return;
			}
			CardUnit cardPrefab = _characterList.CardPrefab;
			if (cardPrefab == null)
			{
				Debug.LogError("[WheelUnit] SpawnSingleCard Failed! CardPrefab is null in CharacterList " + _characterList.name);
				return;
			}
			CardUnit cardIns = UnityEngine.Object.Instantiate(cardPrefab, slotParent);
			cardIns.Initialize(runtimeCard.CardType, runtimeCard.Id, level, charData.CardData.Material, charData.CardData.Sprite);
			Vector3 targetLocalPos = new Vector3(0f, (float)currentLayer * layerHeight, 0f);
			if (effectType == CardSpawnEffectType.None)
			{
				cardIns.Transform.localPosition = targetLocalPos;
			}
			else
			{
				StartCoroutine(CoAnimateCard(cardIns.Transform, targetLocalPos, effectType));
			}
			_cardsMap.Add(cardIns);
			visualSlotList?.Add(cardIns);
			WheelCardRuntimeData storedCard = new WheelCardRuntimeData((runtimeCard.Id > 0) ? runtimeCard.Id : level, level, runtimeCard.CardType);
			slotList.Add(storedCard);
			_runtimeCards.Add(storedCard);
			_cachedTotalCards++;
			UpdateAnchorVisibility(slotIdx);
		}

		private bool TryNormalizeCardRequest(CardSpawnRequestData req, out NormalizedCardSpawnRequest normalizedReq)
		{
			normalizedReq = default(NormalizedCardSpawnRequest);
			if (req.Amount <= 0)
			{
				return false;
			}
			CardType effectiveType = ((req.Level > 0 && req.CardType == CardType.Hero && (req.Id == 0 || req.Id == req.Level)) ? CardType.Character : req.CardType);
			int level = ((req.Level > 0) ? req.Level : req.Id);
			if (level <= 0)
			{
				return false;
			}
			int id = ((req.Id > 0) ? req.Id : level);
			if (effectiveType == CardType.Character || effectiveType == CardType.Character)
			{
				id = level;
				effectiveType = CardType.Character;
			}
			normalizedReq = new NormalizedCardSpawnRequest
			{
				Id = id,
				Level = level,
				Amount = req.Amount,
				CardType = effectiveType
			};
			return true;
		}

		private IEnumerator CoAnimateCard(Transform cardTrans, Vector3 targetLocal, CardSpawnEffectType type)
		{
			float duration = 0.4f;
			if (variable != null)
			{
				duration = variable.DropDuration;
			}
			Vector3 startLocal = targetLocal + Vector3.up * 5f;
			if (type == CardSpawnEffectType.FlyIn)
			{
				startLocal = Vector3.zero;
			}
			float t = 0f;
			bool playedLandingSfx = false;
			while (t < 1f)
			{
				t += Time.deltaTime / duration;
				float i = Mathf.Clamp01(t);
				cardTrans.localPosition = Vector3.Lerp(startLocal, targetLocal, i);
				if (!playedLandingSfx && type != 0 && i >= 0.7f)
				{
					playedLandingSfx = true;
					PlayAddCardSfx();
				}
				yield return null;
			}
			cardTrans.localPosition = targetLocal;
			if (!playedLandingSfx && type != 0)
			{
				PlayAddCardSfx();
			}
		}

		public void RemoveCard(int amount)
		{
			if (amount <= 0 || _cardsMap.Count == 0 || _runtimeCards.Count == 0)
			{
				return;
			}
			int heroCardCount = 0;
			for (int i = 0; i < _runtimeCards.Count; i++)
			{
				if (!_runtimeCards[i].IsCharacter)
				{
					heroCardCount++;
				}
			}
			int minKeep = ((heroCardCount <= 0) ? 1 : 2);
			int removable = Mathf.Max(0, _cardsMap.Count - minKeep);
			if (removable <= 0)
			{
				return;
			}
			int removeCount = Mathf.Min(amount, Mathf.Min(removable, Mathf.Min(_cardsMap.Count, _runtimeCards.Count)));
			for (int j = 0; j < removeCount; j++)
			{
				int lastIndex = _cardsMap.Count - 1;
				CardUnit cardToRemove = _cardsMap[lastIndex];
				int slotIdx = ((_slotsMap != null && _slotsMap.Length != 0) ? (lastIndex % _slotsMap.Length) : (-1));
				if (cardToRemove != null)
				{
					PlayCardRemoveAnimation(cardToRemove);
				}
				_cardsMap.RemoveAt(lastIndex);
				_runtimeCards.RemoveAt(lastIndex);
				if (slotIdx >= 0 && slotIdx < _slotsMap.Length)
				{
					List<WheelCardRuntimeData> slotCardList = _slotsMap[slotIdx];
					if (slotCardList.Count > 0)
					{
						slotCardList.RemoveAt(slotCardList.Count - 1);
					}
					if (_visualSlotsMap != null && slotIdx < _visualSlotsMap.Length)
					{
						List<CardUnit> slotVisualList = _visualSlotsMap[slotIdx];
						if (slotVisualList.Count > 0)
						{
							slotVisualList.RemoveAt(slotVisualList.Count - 1);
						}
					}
					UpdateAnchorVisibility(slotIdx);
				}
				_cachedTotalCards = Mathf.Max(0, _cachedTotalCards - 1);
			}
		}

		private void PlayCardRemoveAnimation(CardUnit card)
		{
			if (card == null)
			{
				return;
			}
			card.Transform.SetParent(null);
			Vector3 startPos = card.Transform.position;
			Quaternion startRot = card.Transform.rotation;
			Vector3 backwardDir = -fullBody.forward;
			float randomAngle = UnityEngine.Random.Range(-30f, 30f);
			Vector3 throwDir = Quaternion.Euler(0f, randomAngle, 0f) * backwardDir;
			Vector3 landPos = fullBody.position + throwDir * variable.RemoveThrowDistance;
			landPos.y = variable.TargetGroundY;
			Quaternion landRot = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
			DOVirtual.Float(0f, 1f, variable.RemoveDuration, delegate(float t)
			{
				if (!(card == null) && !(card.Transform == null))
				{
					float x = Mathf.Lerp(startPos.x, landPos.x, t);
					float z = Mathf.Lerp(startPos.z, landPos.z, t);
					float num = Mathf.Lerp(startPos.y, landPos.y, t);
					float num2 = 4f * variable.RemoveJumpHeight * t * (1f - t);
					card.Transform.position = new Vector3(x, num + num2, z);
					float t2 = Mathf.SmoothStep(0f, 1f, t);
					card.Transform.rotation = Quaternion.Slerp(startRot, landRot, t2);
				}
			}).SetEase(Ease.Linear).OnComplete(delegate
			{
				if (card != null)
				{
					PlayCardBounceAnimation(card, landPos, throwDir, landRot);
				}
			});
		}

		private void PlayCardBounceAnimation(CardUnit card, Vector3 startPos, Vector3 slideDir, Quaternion startRot)
		{
			if (card == null)
			{
				return;
			}
			Vector3 finalPos = startPos + slideDir.normalized * variable.BounceSlideDist;
			finalPos.y = variable.TargetGroundY;
			DOVirtual.Float(0f, 1f, variable.BounceDuration, delegate(float t)
			{
				if (!(card == null) && !(card.Transform == null))
				{
					float x = Mathf.Lerp(startPos.x, finalPos.x, t);
					float z = Mathf.Lerp(startPos.z, finalPos.z, t);
					float num = 4f * variable.BounceHeight * t * (1f - t);
					card.Transform.position = new Vector3(x, variable.TargetGroundY + num, z);
					card.Transform.rotation = startRot;
				}
			}).SetEase(Ease.OutQuad).OnComplete(delegate
			{
				if (card != null)
				{
					UnityEngine.Object.Destroy(card.gameObject);
				}
			});
		}

		private float GetForwardSpeed()
		{
			return ForwardSpeedVal;
		}

		public void SetIdle()
		{
			SetState(WheelState.Idle);
		}

		public void SetActive()
		{
			bool wasActive = currentState == WheelState.Active;
			SetState(WheelState.Active);
			if (!wasActive)
			{
				TriggerWheelActiveAnimation();
			}
		}

		public void SetState(WheelState state)
		{
			if (currentState != state)
			{
				if (state == WheelState.Active)
				{
					SyncVisualRotationIfNeeded();
				}
				currentState = state;
				this.OnStateChanged?.Invoke(currentState);
			}
		}

		private void TriggerWheelActiveAnimation()
		{
			EnsureWheelAnimatorsResolved();
			if (wheelAnimators == null || wheelAnimators.Count == 0 || string.IsNullOrEmpty(wheelActiveTrigger))
			{
				return;
			}
			for (int i = 0; i < wheelAnimators.Count; i++)
			{
				Animator animator = wheelAnimators[i];
				if (!(animator == null))
				{
					animator.SetTrigger(wheelActiveTrigger);
				}
			}
		}

		private void EnsureWheelAnimatorsResolved()
		{
			if (wheelAnimators == null)
			{
				wheelAnimators = new List<Animator>();
			}
			bool hasValid = false;
			for (int i = 0; i < wheelAnimators.Count; i++)
			{
				if (wheelAnimators[i] != null)
				{
					hasValid = true;
					break;
				}
			}
			if (hasValid)
			{
				return;
			}
			wheelAnimators.Clear();
			Animator[] allAnimators = GetComponentsInChildren<Animator>(true);
			foreach (Animator animator in allAnimators)
			{
				if (!(animator == null) && !(animator.runtimeAnimatorController == null))
				{
					string objName = animator.gameObject.name;
					string ctrlName = animator.runtimeAnimatorController.name;
					if ((objName.StartsWith("wheel_", StringComparison.OrdinalIgnoreCase) || ctrlName.IndexOf("roll_wheel", StringComparison.OrdinalIgnoreCase) >= 0) && !wheelAnimators.Contains(animator))
					{
						wheelAnimators.Add(animator);
					}
				}
			}
		}

		public IReadOnlyList<CardSpawnRequestData> GetQueuedCardRequests()
		{
			return _queuedRequests;
		}

		public void ClearQueuedRequests()
		{
			_queuedRequests.Clear();
		}

		private void SpawnFromSlot(int slotIndex)
		{
			if (_slotsMap == null || slotIndex < 0 || slotIndex >= _slotsMap.Length)
			{
				return;
			}
			DisableAllSlotOutlines();
			SetEnableSlotOutline(slotIndex, true);
			List<WheelCardRuntimeData> slotCards = _slotsMap[slotIndex];
			int count = slotCards.Count;
			if (count == 0)
			{
				return;
			}
			PruneInactiveSpawnedUnits();
			if (triggerSfx != 0 && MonoSingleton<SoundManager>.Instance != null)
			{
				MonoSingleton<SoundManager>.Instance.PlayOneShot(triggerSfx);
			}
			PlayArrowBounceEffect();
			Vector3 spawnDir = base.transform.forward;
			Vector3 centerPos = ((unitSpawnPoint != null) ? unitSpawnPoint.position : fullBody.position);
			Vector3 rightDir = fullBody.right;
			float unitSpace = UnitHorizontalSpace;
			float totalW = (float)(count - 1) * unitSpace;
			float startX = 0f - totalW / 2f;
			Quaternion spawnRotation = Quaternion.LookRotation(spawnDir);
			for (int i = 0; i < count; i++)
			{
				WheelCardRuntimeData slotCard = slotCards[i];
				if (!slotCard.IsCharacter)
				{
					if (!_warnedUnsupportedCardType)
					{
						Debug.LogWarning("[WheelUnit] Hero slot trigger is not supported in playable yet. Skipping hero spawn.");
						_warnedUnsupportedCardType = true;
					}
					continue;
				}
				int level = slotCard.Level;
				CharacterListDataSO.CharacterEntry characterData = _characterList.GetCharacterByLevel(level);
				if (characterData == null)
				{
					Debug.LogError($"[WheelUnit] No CharacterEntry for level {level}");
					continue;
				}
				float xOffset = startX + (float)i * unitSpace;
				Vector3 pos = centerPos + rightDir * xOffset;
				if (!TryReserveSpawnSlot())
				{
					break;
				}
				CharacterUnit unit = characterData.CharacterPrefab.Spawn(pos, spawnRotation);
				if (unit != null)
				{
					unit.Initialize(level);
					_activeSpawnedUnits.Enqueue(unit);
				}
				else
				{
					Debug.LogError("[WheelUnit] Failed to spawn unit. Prefab: " + ((characterData.CharacterPrefab != null) ? characterData.CharacterPrefab.name : "NULL") + ". Spawn returned null.");
				}
			}
		}

		private void ClearActiveSpawnedUnits()
		{
			while (_activeSpawnedUnits.Count > 0)
			{
				CharacterUnit unit = _activeSpawnedUnits.Dequeue();
				if (!(unit == null) && unit.gameObject.activeInHierarchy)
				{
					unit.Transform.parent = null;
					unit.Transform.localScale = Vector3.one;
					unit.RecycleImmediate();
				}
			}
		}

		private void PruneInactiveSpawnedUnits()
		{
			int count = _activeSpawnedUnits.Count;
			for (int i = 0; i < count; i++)
			{
				CharacterUnit unit = _activeSpawnedUnits.Dequeue();
				if (!(unit == null) && unit.gameObject.activeInHierarchy)
				{
					_activeSpawnedUnits.Enqueue(unit);
				}
			}
		}

		private bool TryReserveSpawnSlot()
		{
			int cap = Mathf.Clamp(maxActiveSpawnedUnits, 1, 96);
			if (_activeSpawnedUnits.Count < cap)
			{
				return true;
			}
			if (despawnOldestWhenOverCap)
			{
			}
			return false;
		}

		private void SyncVisualRotationIfNeeded()
		{
			if (!_rotationSynced && !(visualModel == null))
			{
				_totalRotation = visualModel.localEulerAngles.y;
				_angleAccumulator = 0f;
				_rotationSynced = true;
			}
		}

		private void EnsureSfxSource()
		{
			if (!(sfxSource != null))
			{
				Debug.LogWarning("[WheelUnit] Missing AudioSource on " + base.name + ". Assign in Inspector.");
			}
		}

		private void PlayAddCardSfx()
		{
			AudioClipName sfx = ((addCardSfx != 0) ? addCardSfx : AudioClipName.SFX_DropCard);
			if (sfx == AudioClipName.None)
			{
				return;
			}
			if (MonoSingleton<SoundManager>.Instance != null)
			{
				MonoSingleton<SoundManager>.Instance.PlayOneShot(sfx);
				return;
			}
			AudioClip clip = null;
			float volume = 1f;
			if (clip == null)
			{
				if (_cachedDropCardClip == null)
				{
					_cachedDropCardClip = Resources.Load<AudioClip>($"Sound/{sfx}");
				}
				clip = _cachedDropCardClip;
			}
			if (clip != null)
			{
				EnsureSfxSource();
				if (sfxSource != null)
				{
					sfxSource.PlayOneShot(clip, volume);
				}
			}
		}

		private void PlayArrowBounceEffect()
		{
			if (!(arrowModel == null))
			{
				if (_arrowKickRoutine != null)
				{
					StopCoroutine(_arrowKickRoutine);
				}
				_arrowKickRoutine = StartCoroutine(CoArrowKick());
			}
		}

		private IEnumerator CoArrowKick()
		{
			float startVal = _currentDeflection;
			float targetVal = Mathf.Clamp(startVal + arrowKickForce, 0f - arrowMaxAngle, arrowMaxAngle);
			float t2 = 0f;
			while (t2 < kickDuration)
			{
				t2 += Time.deltaTime;
				float i = Mathf.Clamp01(t2 / Mathf.Max(0.0001f, kickDuration));
				float angle = Mathf.Lerp(startVal, targetVal, i);
				UpdateArrowVisual(angle);
				yield return null;
			}
			t2 = 0f;
			while (t2 < returnDuration)
			{
				t2 += Time.deltaTime;
				float j = Mathf.Clamp01(t2 / Mathf.Max(0.0001f, returnDuration));
				float angle2 = Mathf.Lerp(targetVal, 0f, j);
				UpdateArrowVisual(angle2);
				yield return null;
			}
			UpdateArrowVisual(0f);
			_arrowKickRoutine = null;
		}

		private void UpdateArrowVisual(float angle)
		{
			_currentDeflection = angle;
			if (arrowModel != null)
			{
				arrowModel.localRotation = _arrowInitialRotation * Quaternion.Euler(0f, angle, 0f);
			}
		}

		private void SetupVisualAnchors()
		{
			if (anchorObjects == null)
			{
				return;
			}
			for (int i = 0; i < anchorObjects.Count; i++)
			{
				if (anchorObjects[i] != null)
				{
					anchorObjects[i].SetActive(false);
				}
			}
		}

		private void DisableAllSlotOutlines()
		{
			EnsureOutlineSlotsResolved();
			if (outlineSlots != null)
			{
				for (int j = 0; j < outlineSlots.Count; j++)
				{
					if (outlineSlots[j] != null)
					{
						ApplySlotOutlineRendererState(outlineSlots[j], false);
					}
				}
			}
			if (_visualSlotsMap != null)
			{
				for (int i = 0; i < _visualSlotsMap.Length; i++)
				{
					SetEnableSlotOutline(i, false);
				}
			}
		}

		private void SetEnableSlotOutline(int slotIndex, bool enable)
		{
			if (_slotsMap == null || slotIndex < 0 || slotIndex >= _slotsMap.Length)
			{
				return;
			}
			EnsureOutlineSlotsResolved();
			if (outlineSlots != null && slotIndex < outlineSlots.Count && outlineSlots[slotIndex] != null)
			{
				ApplySlotOutlineRendererState(outlineSlots[slotIndex], enable);
			}
			if (_visualSlotsMap == null || slotIndex >= _visualSlotsMap.Length)
			{
				return;
			}
			List<CardUnit> visualList = _visualSlotsMap[slotIndex];
			if (visualList == null)
			{
				return;
			}
			for (int i = 0; i < visualList.Count; i++)
			{
				if (visualList[i] != null)
				{
					visualList[i].SetEnableOutline(enable);
				}
			}
		}

		private void ApplySlotOutlineRendererState(MeshRenderer renderer, bool enable)
		{
			if (renderer == null)
			{
				return;
			}
			if (!_outlineSlotsUseFallbackTint)
			{
				renderer.enabled = enable;
				return;
			}
			renderer.enabled = true;
			if (_slotOutlineMpb == null)
			{
				_slotOutlineMpb = new MaterialPropertyBlock();
			}
			SlotOutlineVisualState state = GetSlotOutlineVisualState(renderer);
			renderer.GetPropertyBlock(_slotOutlineMpb);
			if (state.ColorPropertyId != -1)
			{
				Color targetColor = (enable ? Color.Lerp(state.BaseColor, new Color(0.85f, 1f, 1f, state.BaseColor.a), 0.75f) : Color.Lerp(state.BaseColor, Color.black, 0.55f));
				targetColor.a = state.BaseColor.a;
				_slotOutlineMpb.SetColor(state.ColorPropertyId, targetColor);
			}
			if (state.HasEmission)
			{
				_slotOutlineMpb.SetColor(SlotEmissionColorId, enable ? (new Color(0.65f, 1f, 1f) * 3f) : Color.black);
			}
			renderer.SetPropertyBlock(_slotOutlineMpb);
		}

		private SlotOutlineVisualState GetSlotOutlineVisualState(MeshRenderer renderer)
		{
			if (renderer != null && _slotOutlineVisualStates.TryGetValue(renderer, out var cached))
			{
				return cached;
			}
			SlotOutlineVisualState slotOutlineVisualState = default(SlotOutlineVisualState);
			slotOutlineVisualState.ColorPropertyId = -1;
			slotOutlineVisualState.HasEmission = false;
			slotOutlineVisualState.BaseColor = Color.white;
			SlotOutlineVisualState state = slotOutlineVisualState;
			if (renderer != null)
			{
				Material mat = renderer.sharedMaterial;
				if (mat != null)
				{
					if (mat.HasProperty(SlotBaseColorId))
					{
						state.ColorPropertyId = SlotBaseColorId;
					}
					else if (mat.HasProperty(SlotColorId))
					{
						state.ColorPropertyId = SlotColorId;
					}
					if (state.ColorPropertyId != -1)
					{
						state.BaseColor = mat.GetColor(state.ColorPropertyId);
					}
					state.HasEmission = mat.HasProperty(SlotEmissionColorId);
				}
				_slotOutlineVisualStates[renderer] = state;
			}
			return state;
		}

		private void EnsureOutlineSlotsResolved()
		{
			int required = ((TotalSlots > 0) ? TotalSlots : 8);
			if (outlineSlots == null)
			{
				outlineSlots = new List<MeshRenderer>(required);
			}
			bool needResolve = outlineSlots.Count == 0;
			if (!needResolve)
			{
				int nonNullCount = 0;
				for (int j = 0; j < outlineSlots.Count; j++)
				{
					if (outlineSlots[j] != null)
					{
						nonNullCount++;
					}
				}
				needResolve = nonNullCount == 0;
			}
			if (!needResolve)
			{
				return;
			}
			_outlineSlotsUseFallbackTint = false;
			outlineSlots.Clear();
			_slotOutlineVisualStates.Clear();
			if (anchorObjects != null && anchorObjects.Count > 0)
			{
				for (int k = 0; k < anchorObjects.Count; k++)
				{
					if (outlineSlots.Count >= required)
					{
						break;
					}
					GameObject go = anchorObjects[k];
					if (go == null)
					{
						outlineSlots.Add(null);
						continue;
					}
					MeshRenderer renderer = go.GetComponent<MeshRenderer>();
					if (renderer == null)
					{
						renderer = go.GetComponentInChildren<MeshRenderer>(true);
					}
					outlineSlots.Add(renderer);
				}
				if (outlineSlots.Count > 0)
				{
					_outlineSlotsUseFallbackTint = true;
				}
			}
			if (outlineSlots.Count != 0 || !(visualModel != null))
			{
				return;
			}
			MeshRenderer[] allRenderers = visualModel.GetComponentsInChildren<MeshRenderer>(true);
			Array.Sort(allRenderers, (MeshRenderer a, MeshRenderer b) => string.CompareOrdinal(a.name, b.name));
			for (int i = 0; i < allRenderers.Length; i++)
			{
				if (outlineSlots.Count >= required)
				{
					break;
				}
				MeshRenderer r = allRenderers[i];
				if (!(r == null) && r.name.IndexOf("count_card", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					outlineSlots.Add(r);
				}
			}
			if (outlineSlots.Count > 0)
			{
				_outlineSlotsUseFallbackTint = true;
			}
		}

		private void UpdateAnchorVisibility(int slotIndex)
		{
			if (anchorObjects != null && slotIndex >= 0 && slotIndex < anchorObjects.Count)
			{
				bool hasCards = false;
				if (_slotsMap != null && slotIndex < _slotsMap.Length)
				{
					hasCards = _slotsMap[slotIndex].Count > 0;
				}
				if (anchorObjects[slotIndex] != null && anchorObjects[slotIndex].activeSelf != hasCards)
				{
					anchorObjects[slotIndex].SetActive(hasCards);
				}
			}
		}
	}
}
