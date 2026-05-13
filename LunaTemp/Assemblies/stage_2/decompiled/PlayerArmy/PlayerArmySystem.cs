using System;
using System.Collections.Generic;
using GamePlay.AnimationSystems;
using GamePlay.Characters;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Crushers;
using GamePlay.Entities;
using GamePlay.Inputs;
using GamePlay.Weapons;
using Pools;
using UnityEngine;
using UnityEngine.Events;
using WeaponCraft;

namespace PlayerArmy
{
	[DisallowMultipleComponent]
	public class PlayerArmySystem : MonoBehaviour, IAttacker, IComponent
	{
		private sealed class UnitAttackSource : IAttacker, IComponent
		{
			private readonly Transform _transform;

			private readonly Vector3 _position;

			private readonly Vector2 _size;

			private readonly int _damage;

			private readonly uint _targetMask;

			public Transform Transform => _transform;

			public EntityType EntityType => EntityType.Character;

			public Vector2 Size => _size;

			public int Damage => _damage;

			public uint TargetMask => _targetMask;

			public Vector3 Position => _position;

			public event Action<IHitable> OnAttackComplete = delegate
			{
			};

			public UnitAttackSource(Transform transform, Vector3 position, Vector2 size, int damage, uint targetMask)
			{
				_transform = transform;
				_position = position;
				_size = size;
				_damage = Mathf.Max(1, damage);
				_targetMask = targetMask;
			}

			public void Initialize()
			{
			}

			public void Dispose()
			{
			}

			public void Setup(int damage)
			{
			}

			public void OnAttackSucceed(IHitable target)
			{
				this.OnAttackComplete?.Invoke(target);
			}
		}

		private const int HoneycombRows = 4;

		private const int HoneycombColumns = 8;

		private const int HardMaxActiveSpawnedUnits = 32;

		private const float HoneycombForwardStepFactor = 0.8660254f;

		private static readonly Vector2Int[] HoneycombDirections = new Vector2Int[6]
		{
			new Vector2Int(1, 0),
			new Vector2Int(1, -1),
			new Vector2Int(0, -1),
			new Vector2Int(-1, 0),
			new Vector2Int(-1, 1),
			new Vector2Int(0, 1)
		};

		[Header("Movement")]
		[SerializeField]
		private Transform bodyRoot;

		[SerializeField]
		private float fallbackForwardSpeed = 6f;

		[SerializeField]
		private float fallbackSpeedChangeRate = 2f;

		[SerializeField]
		[Min(0f)]
		private float inputSensitivity = 0.015f;

		[SerializeField]
		[Min(1f)]
		private float strafeFollowMultiplier = 2f;

		[SerializeField]
		private float xLimit = 4f;

		[SerializeField]
		private float collisionCheckRangeX = 7f;

		[SerializeField]
		private float collisionCheckRangeZ = 22f;

		[SerializeField]
		private Vector2 collisionSize = new Vector2(3f, 3f);

		[Header("Spawn")]
		[SerializeField]
		private CharacterListDataSO characterList;

		[SerializeField]
		[Min(1f)]
		private int fallbackCharacterLevel = 1;

		[SerializeField]
		[Min(1f)]
		private int maxActiveSpawnedUnits = 32;

		[SerializeField]
		[Min(0f)]
		private float unitSpacing = 1.1f;

		[Header("Attack")]
		[SerializeField]
		private PlayerArmyAttackMode attackMode = PlayerArmyAttackMode.ForwardRanged;

		[SerializeField]
		[Min(0.1f)]
		private Vector2 meleeAttackSize = new Vector2(1.4f, 2.2f);

		[SerializeField]
		[Min(0.1f)]
		private Vector2 rangedAttackSize = new Vector2(1.8f, 6f);

		[SerializeField]
		[Min(0f)]
		private float attackOriginOffset = 0.9f;

		[SerializeField]
		[Min(0.05f)]
		private float attackInterval = 0.75f;

		[SerializeField]
		[Min(1f)]
		private int attackDamage = 1;

		[SerializeField]
		[Min(0.1f)]
		private float projectileDistance = 6f;

		[SerializeField]
		[Min(0.05f)]
		private float projectileDuration = 0.55f;

		[SerializeField]
		private float projectileRotationSpeed = 540f;

		[SerializeField]
		private WeaponUnit weaponProjectilePrefab;

		[Header("Refs")]
		[SerializeField]
		private InputManager inputManager;

		[SerializeField]
		private PlayerArmyEffectSystem effectSystem;

		[Header("Runtime Units")]
		[SerializeField]
		private List<CharacterUnit> characterUnits = new List<CharacterUnit>();

		private PlayerArmyState currentState = PlayerArmyState.Active;

		private float _currentForwardSpeed;

		private float _targetX;

		private readonly HashSet<int> _currentEnemyContactIds = new HashSet<int>();

		private readonly HashSet<int> _previousEnemyContactIds = new HashSet<int>();

		private readonly Queue<CharacterUnit> _activeSpawnedUnits = new Queue<CharacterUnit>();

		private readonly Dictionary<int, float> _nextAttackTimes = new Dictionary<int, float>();

		private GameObject _weaponOverridePrefab;

		private int _baseAttackDamage = 1;

		private int _resolvedWeaponDamage;

		private float _baseFireRange;

		private float _fireRangeBonus;

		public IReadOnlyList<CharacterUnit> Units => characterUnits;

		public PlayerArmyEffectSystem EffectSystem => effectSystem;

		public PlayerArmyState CurrentState => currentState;

		public int ResolvedWeaponDamage => _resolvedWeaponDamage;

		public bool IsActive => currentState != PlayerArmyState.Idle;

		public Transform BodyTransform => (bodyRoot != null) ? bodyRoot : base.transform;

		public Transform Transform => base.transform;

		public bool IsEnabled => base.isActiveAndEnabled;

		public Vector3 Position => (bodyRoot != null) ? bodyRoot.position : base.transform.position;

		public EntityType EntityType => EntityType.Wheel;

		public Vector2 Size => collisionSize;

		public int Damage => ResolveEffectiveAttackDamage();

		public uint TargetMask => 1378136u;

		public event Action<IHitable> OnAttackComplete;

		private void Awake()
		{
			ResolveDependencies();
			CacheDefaultState();
			ResetRuntimeSpawnState();
		}

		public void Initialize()
		{
			ResolveDependencies();
			CacheDefaultState();
			ClearSceneUnits();
			ResetRuntimeSpawnState();
		}

		private void Start()
		{
			Initialize();
			currentState = PlayerArmyState.Active;
			SubscribeWeaponChange();
		}

		private void OnDestroy()
		{
			UnsubscribeWeaponChange();
		}

		private void SubscribeWeaponChange()
		{
			GameplayManager manager = MonoSingleton<GameplayManager>.Instance;
			if (manager != null)
			{
				manager.OnWeaponChange = (UnityAction<WeaponItem>)Delegate.Combine(manager.OnWeaponChange, new UnityAction<WeaponItem>(OnWeaponChanged));
			}
			GameEventBus.OnAddWheelCard = (Action)Delegate.Combine(GameEventBus.OnAddWheelCard, new Action(HandleAddArmyCardEvent));
		}

		private void UnsubscribeWeaponChange()
		{
			GameplayManager manager = MonoSingleton<GameplayManager>.Instance;
			if (manager != null)
			{
				manager.OnWeaponChange = (UnityAction<WeaponItem>)Delegate.Remove(manager.OnWeaponChange, new UnityAction<WeaponItem>(OnWeaponChanged));
			}
			GameEventBus.OnAddWheelCard = (Action)Delegate.Remove(GameEventBus.OnAddWheelCard, new Action(HandleAddArmyCardEvent));
		}

		private void HandleAddArmyCardEvent()
		{
			SpawnUnits(fallbackCharacterLevel, 1);
		}

		private void OnWeaponChanged(WeaponItem weapon)
		{
			ApplyWeaponOverrideToAllUnits(_weaponOverridePrefab = ResolveWeaponPrefab(weapon));
			WeaponUnit projectilePrefab = ResolveProjectilePrefab(weapon);
			UpdateProjectilePrefab(projectilePrefab);
		}

		private void ApplyWeaponOverrideToAllUnits(GameObject prefab)
		{
			for (int i = 0; i < characterUnits.Count; i++)
			{
				CharacterUnit unit = characterUnits[i];
				if (!(unit == null))
				{
					unit.SetWeaponPrefabOverride(prefab);
				}
			}
		}

		private GameObject ResolveWeaponPrefab(WeaponItem weapon)
		{
			_resolvedWeaponDamage = 0;
			RefreshCombatDamage();
			if (weapon == null)
			{
				return null;
			}
			CharacterListDataSO list = ResolveCharacterList();
			if (list == null)
			{
				return null;
			}
			CharacterListDataSO.CharacterEntry entry = list.GetCharacterByLevel(weapon.Tier);
			if (entry != null && entry.WeaponPrefab != null)
			{
				_resolvedWeaponDamage = Mathf.Max(0, entry.WeaponDamage);
				RefreshCombatDamage();
				return entry.WeaponPrefab;
			}
			RefreshCombatDamage();
			return null;
		}

		private WeaponUnit ResolveProjectilePrefab(WeaponItem weapon)
		{
			if (weapon == null)
			{
				return null;
			}
			GameObject weaponPrefab = ResolveWeaponPrefab(weapon);
			if (weaponPrefab == null)
			{
				return null;
			}
			return weaponPrefab.GetComponent<WeaponUnit>();
		}

		private void UpdateProjectilePrefab(WeaponUnit prefab)
		{
			if (prefab == null)
			{
				weaponProjectilePrefab = null;
			}
			else
			{
				weaponProjectilePrefab = prefab;
			}
		}

		private void Update()
		{
			if (currentState != 0 && GameplayManager.IsGameStarted)
			{
				PruneInactiveSpawnedUnits();
				float dt = Time.deltaTime;
				UpdateMovement(dt);
				UpdateCollisionChecks();
				PruneInactiveSpawnedUnits();
				if (currentState == PlayerArmyState.Active)
				{
					UpdateCharacterAttacks();
				}
			}
		}

		public void AddUnit(CharacterUnit unit, bool parentToRoot = true)
		{
			AddUnit(unit, parentToRoot, true);
		}

		public void AddUnit(CharacterUnit unit, bool parentToRoot, bool initialize)
		{
			if (unit == null || characterUnits.Contains(unit))
			{
				return;
			}
			characterUnits.Add(unit);
			if (parentToRoot)
			{
				unit.transform.SetParent(GetBodyRoot(), true);
			}
			if (initialize)
			{
				InitializeRuntimeUnit(unit, ResolveSpawnLevel((unit.Level > 0) ? unit.Level : fallbackCharacterLevel));
				return;
			}
			RegisterRuntimeUnit(unit);
			SetNextAttackTime(unit, Time.time + attackInterval);
			if (!_activeSpawnedUnits.Contains(unit))
			{
				_activeSpawnedUnits.Enqueue(unit);
			}
		}

		public bool RemoveUnit(CharacterUnit unit, bool deactivate = false)
		{
			if (unit == null)
			{
				return false;
			}
			if (!characterUnits.Remove(unit))
			{
				return false;
			}
			UnregisterRuntimeUnit(unit, deactivate);
			return true;
		}

		public void ClearUnits(bool deactivate = false)
		{
			for (int i = characterUnits.Count - 1; i >= 0; i--)
			{
				UnregisterRuntimeUnit(characterUnits[i], deactivate);
			}
			characterUnits.Clear();
			_activeSpawnedUnits.Clear();
			_nextAttackTimes.Clear();
		}

		public CharacterUnit SpawnCharacterUnit(int level, Vector3 position, Quaternion rotation, float? nextAttackTime = null, bool playMoveAnimation = false)
		{
			if (!TryReserveSpawnSlot())
			{
				return null;
			}
			CharacterUnit unit = CreateRuntimeCharacterUnit(level, position, rotation, nextAttackTime, playMoveAnimation);
			if (unit == null)
			{
				return null;
			}
			if (!characterUnits.Contains(unit))
			{
				characterUnits.Add(unit);
			}
			return unit;
		}

		private CharacterUnit CreateRuntimeCharacterUnit(int level, Vector3 position, Quaternion rotation, float? nextAttackTime = null, bool playMoveAnimation = false)
		{
			int resolvedLevel = ResolveSpawnLevel(level);
			CharacterListDataSO list = ResolveCharacterList();
			if (list == null)
			{
				return null;
			}
			CharacterListDataSO.CharacterEntry entry = list.GetCharacterByLevel(resolvedLevel);
			if (entry == null || entry.CharacterPrefab == null)
			{
				return null;
			}
			CharacterUnit unit = entry.CharacterPrefab.Spawn(position, rotation, GetBodyRoot());
			if (unit == null)
			{
				return null;
			}
			InitializeRuntimeUnit(unit, resolvedLevel, nextAttackTime, playMoveAnimation);
			return unit;
		}

		private int ResolveSpawnLevel(int requestedLevel)
		{
			int desiredLevel = Mathf.Max(1, (requestedLevel > 0) ? requestedLevel : fallbackCharacterLevel);
			CharacterListDataSO list = ResolveCharacterList();
			if (list == null)
			{
				return desiredLevel;
			}
			Dictionary<int, CharacterListDataSO.CharacterEntry> lookup = list.GetCharacterLookup();
			if (lookup == null || lookup.Count == 0)
			{
				return desiredLevel;
			}
			if (lookup.ContainsKey(desiredLevel))
			{
				return desiredLevel;
			}
			if (lookup.ContainsKey(fallbackCharacterLevel))
			{
				return fallbackCharacterLevel;
			}
			int lowestLevel = int.MaxValue;
			foreach (int key in lookup.Keys)
			{
				if (key < lowestLevel)
				{
					lowestLevel = key;
				}
			}
			return (lowestLevel != int.MaxValue) ? lowestLevel : desiredLevel;
		}

		private void SpawnUnits(int level, int amount, float? nextAttackTime = null, bool playMoveAnimation = false)
		{
			int spawnCount = Mathf.Max(0, amount);
			if (spawnCount > 0)
			{
				int resolvedLevel = ResolveSpawnLevel(level);
				Transform root = GetBodyRoot();
				Quaternion rotation = root.rotation;
				int startIndex = characterUnits.Count;
				int totalCount = startIndex + spawnCount;
				for (int i = 0; i < spawnCount; i++)
				{
					int index = startIndex + i;
					Vector3 spawnPosition = GetHoneycombSpawnPosition(root, index, totalCount);
					SpawnCharacterUnit(resolvedLevel, spawnPosition, rotation, nextAttackTime, playMoveAnimation);
				}
				if (_weaponOverridePrefab != null)
				{
					ApplyWeaponOverrideToAllUnits(_weaponOverridePrefab);
				}
			}
		}

		private float ResolveSharedNextAttackTimeForSpawn()
		{
			float nextAttackTime = Time.time + attackInterval;
			bool hasNextAttackTime = false;
			for (int i = 0; i < characterUnits.Count; i++)
			{
				CharacterUnit unit = characterUnits[i];
				if (!(unit == null) && unit.IsActive)
				{
					int id = unit.GetInstanceID();
					if (_nextAttackTimes.TryGetValue(id, out var unitNextAttackTime) && (!hasNextAttackTime || unitNextAttackTime < nextAttackTime))
					{
						nextAttackTime = unitNextAttackTime;
						hasNextAttackTime = true;
					}
				}
			}
			return nextAttackTime;
		}

		public void PlayEffect(EffectType effectType, Transform anchor = null, Action onComplete = null, float waitForAction = 0f)
		{
			effectSystem?.PlayEffect(effectType, (anchor != null) ? anchor : GetBodyRoot(), onComplete, waitForAction);
		}

		public void PlayEffectAt(EffectType effectType, Vector3 position, Quaternion rotation, Action onComplete = null, float waitForAction = 0f)
		{
			effectSystem?.PlayEffectAt(effectType, position, rotation, GetBodyRoot(), onComplete, waitForAction);
		}

		public void OnAttackSucceed(IHitable target)
		{
			this.OnAttackComplete?.Invoke(target);
		}

		public void Setup(int damage)
		{
			_baseAttackDamage = Mathf.Max(1, damage);
			RefreshCombatDamage();
		}

		public void ApplyFireRangeModifier(int value)
		{
			if (value != 0)
			{
				_fireRangeBonus += value;
				RefreshFireRange();
			}
		}

		private void ApplyUnitCombatProfile(CharacterListDataSO.CharacterEntry entry)
		{
			if (entry != null)
			{
				_baseAttackDamage = Mathf.Max(1, entry.UnitDamage);
				_baseFireRange = Mathf.Max(0.1f, entry.FireRange);
				RefreshCombatDamage();
				RefreshFireRange();
			}
		}

		private void RefreshCombatDamage()
		{
			attackDamage = Mathf.Max(1, _baseAttackDamage + Mathf.Max(0, _resolvedWeaponDamage));
		}

		private void RefreshFireRange()
		{
			projectileDistance = Mathf.Max(0.1f, _baseFireRange + _fireRangeBonus);
		}

		private int ResolveEffectiveAttackDamage()
		{
			return Mathf.Max(1, attackDamage);
		}

		public void OnUpdate(float dt)
		{
		}

		public void Dispose()
		{
			ClearUnits(true);
		}

		public void SetIdle()
		{
			currentState = PlayerArmyState.Idle;
		}

		public void SetActive()
		{
			currentState = PlayerArmyState.Active;
		}

		public void AddCards(List<CardSpawnRequestData> requests, CardSpawnEffectType effectType)
		{
			if (requests != null && requests.Count != 0)
			{
				float syncNextAttackTime = ResolveSharedNextAttackTimeForSpawn();
				bool playMoveAnimation = effectType != CardSpawnEffectType.DropWithoutAction;
				for (int i = 0; i < requests.Count; i++)
				{
					CardSpawnRequestData req = requests[i];
					int level = ((req.Level > 0) ? req.Level : fallbackCharacterLevel);
					int amount = Mathf.Max(1, req.Amount);
					SpawnUnits(level, amount, syncNextAttackTime, playMoveAnimation);
				}
			}
		}

		public void ApplyFireRateModifier(int value)
		{
			if (value == 0)
			{
				return;
			}
			attackInterval = Mathf.Max(0.05f, attackInterval - (float)value * 0.05f);
			projectileDuration = Mathf.Max(0.05f, projectileDuration - (float)value * 0.05f);
			float nextAttackTime = Time.time + attackInterval;
			for (int i = 0; i < characterUnits.Count; i++)
			{
				CharacterUnit unit = characterUnits[i];
				if (!(unit == null) && unit.IsActive)
				{
					_nextAttackTimes[unit.GetInstanceID()] = nextAttackTime;
				}
			}
		}

		public void UpgradeAllUnitsToLevel(int level, bool includeWeapon = true)
		{
			int targetLevel = Mathf.Max(1, level);
			List<CharacterUnit> snapshot = new List<CharacterUnit>(characterUnits);
			for (int i = 0; i < snapshot.Count; i++)
			{
				CharacterUnit oldUnit = snapshot[i];
				if (oldUnit == null)
				{
					continue;
				}
				int oldUnitId = oldUnit.GetInstanceID();
				if (!_nextAttackTimes.TryGetValue(oldUnitId, out var nextAttackTime))
				{
					nextAttackTime = Time.time + attackInterval;
				}
				Vector3 position = oldUnit.transform.position;
				Quaternion rotation = oldUnit.transform.rotation;
				CharacterUnit newUnit = CreateRuntimeCharacterUnit(targetLevel, position, rotation, nextAttackTime, true);
				if (newUnit == null)
				{
					continue;
				}
				if (!RemoveUnit(oldUnit, true))
				{
					newUnit.RecycleImmediate();
					continue;
				}
				int insertIndex = Mathf.Clamp(i, 0, characterUnits.Count);
				characterUnits.Insert(insertIndex, newUnit);
				if (!includeWeapon)
				{
					newUnit.Setup(targetLevel, false);
				}
			}
		}

		public void PlayAnimationForAllUnits(AnimationType animationType, float waitForAction = 0f)
		{
			List<CharacterUnit> snapshot = new List<CharacterUnit>(characterUnits);
			for (int i = 0; i < snapshot.Count; i++)
			{
				CharacterUnit unit = snapshot[i];
				if (!(unit == null))
				{
					unit.PlayAnimation(animationType, waitForAction);
				}
			}
		}

		public IReadOnlyList<CardSpawnRequestData> GetQueuedCardRequests()
		{
			return null;
		}

		public void ClearQueuedRequests()
		{
		}

		private void ResolveDependencies()
		{
			if (bodyRoot == null)
			{
				bodyRoot = base.transform;
			}
			if (inputManager == null)
			{
				inputManager = InputManager.Instance;
			}
			if (effectSystem == null)
			{
				effectSystem = GetComponentInChildren<PlayerArmyEffectSystem>(true);
			}
			if (characterUnits == null)
			{
				characterUnits = new List<CharacterUnit>();
			}
		}

		private CharacterListDataSO ResolveCharacterList()
		{
			if (characterList != null)
			{
				return characterList;
			}
			if (MonoSingleton<GameplayManager>.Instance != null)
			{
				EraDataSO era = MonoSingleton<GameplayManager>.Instance.PlayableEra;
				if (era != null)
				{
					characterList = era.CharacterList;
				}
			}
			return characterList;
		}

		private void ClearSceneUnits()
		{
			CharacterUnit[] sceneUnits = GetComponentsInChildren<CharacterUnit>(true);
			foreach (CharacterUnit unit in sceneUnits)
			{
				if (!(unit == null))
				{
					unit.RecycleImmediate();
				}
			}
			characterUnits.Clear();
			_activeSpawnedUnits.Clear();
			_nextAttackTimes.Clear();
		}

		private void ResetRuntimeSpawnState()
		{
			_activeSpawnedUnits.Clear();
			_nextAttackTimes.Clear();
		}

		private Vector3 GetHoneycombSpawnPosition(Transform root, int index, int totalCount)
		{
			int cappedTotal = Mathf.Max(1, Mathf.Min(totalCount, Mathf.Min(maxActiveSpawnedUnits, 32)));
			int safeIndex = Mathf.Clamp(index, 0, cappedTotal - 1);
			if (safeIndex == 0)
			{
				return root.position;
			}
			int ring = 1;
			int remaining;
			for (remaining = safeIndex - 1; remaining >= 6 * ring; ring++)
			{
				remaining -= 6 * ring;
			}
			Vector2Int axial = GetHoneycombRingAxialPosition(ring, remaining);
			float spacing = Mathf.Max(0.01f, unitSpacing);
			float xStep = spacing;
			float zStep = spacing * 0.8660254f;
			Vector3 position = root.position;
			position += root.right * (((float)axial.x + (float)axial.y * 0.5f) * xStep);
			position += root.forward * ((float)axial.y * zStep);
			float jitterSeed = (float)safeIndex * 0.618034f;
			float jitterX = (Mathf.PerlinNoise(jitterSeed, (float)cappedTotal * 0.13f) - 0.5f) * spacing * 0.18f;
			float jitterZ = (Mathf.PerlinNoise((float)cappedTotal * 0.17f, jitterSeed) - 0.5f) * zStep * 0.18f;
			position += root.right * jitterX;
			return position + root.forward * jitterZ;
		}

		private static Vector2Int GetHoneycombRingAxialPosition(int ring, int offsetInRing)
		{
			ring = Mathf.Max(1, ring);
			int step = Mathf.Max(0, offsetInRing);
			List<Vector2Int> positions = new List<Vector2Int>(ring * 6);
			Vector2Int axial = Vector2Int.zero;
			for (int j = 0; j < ring; j++)
			{
				axial += HoneycombDirections[4];
			}
			for (int side = 0; side < 6; side++)
			{
				for (int i = 0; i < ring; i++)
				{
					positions.Add(axial);
					axial += HoneycombDirections[side];
				}
			}
			positions.Sort(delegate(Vector2Int a, Vector2Int b)
			{
				float a2 = Mathf.Abs(a.y);
				float num = Mathf.Abs(b.y);
				if (!Mathf.Approximately(a2, num))
				{
					return a2.CompareTo(num);
				}
				if (a.y != b.y)
				{
					return a.y.CompareTo(b.y);
				}
				float a3 = (float)a.x + (float)a.y * 0.5f;
				float num2 = (float)b.x + (float)b.y * 0.5f;
				return (!Mathf.Approximately(a3, num2)) ? a3.CompareTo(num2) : a.x.CompareTo(b.x);
			});
			return positions[Mathf.Clamp(step, 0, positions.Count - 1)];
		}

		private void CacheDefaultState()
		{
			Transform root = GetBodyRoot();
			_targetX = root.localPosition.x;
			_currentForwardSpeed = fallbackForwardSpeed;
			_baseFireRange = projectileDistance;
			_fireRangeBonus = 0f;
			RefreshCombatDamage();
			RefreshFireRange();
		}

		private void UpdateMovement(float dt)
		{
			float targetSpeed = fallbackForwardSpeed;
			float speedChangeRate = Mathf.Max(0.01f, fallbackSpeedChangeRate);
			_currentForwardSpeed = Mathf.Lerp(_currentForwardSpeed, targetSpeed, dt * speedChangeRate);
			base.transform.position += base.transform.forward * (_currentForwardSpeed * dt);
			if (inputManager == null)
			{
				inputManager = InputManager.Instance;
			}
			float inputDelta = ((inputManager != null) ? inputManager.GetMoveDelta() : 0f);
			float inputGain = Mathf.Clamp(inputSensitivity * 100f, 0.5f, 3f);
			float scaledInputDelta = inputDelta * inputGain;
			float tempTargetX = _targetX + scaledInputDelta * strafeFollowMultiplier;
			tempTargetX = Mathf.Clamp(tempTargetX, 0f - xLimit, xLimit);
			Transform root = GetBodyRoot();
			Vector3 localPos = root.localPosition;
			float baseSmoothness = 0.15f;
			float effectiveSmoothness = Mathf.Clamp01(baseSmoothness * Mathf.Max(1f, strafeFollowMultiplier));
			float newX = Mathf.Lerp(localPos.x, tempTargetX, effectiveSmoothness);
			root.localPosition = new Vector3(newX, localPos.y, localPos.z);
			_targetX = tempTargetX;
		}

		private void UpdateCollisionChecks()
		{
			CollisionSystem collisionSystem = CollisionSystem.Instance;
			if (collisionSystem == null || collisionSystem.Count <= 0)
			{
				_previousEnemyContactIds.Clear();
				_currentEnemyContactIds.Clear();
				return;
			}
			_currentEnemyContactIds.Clear();
			Vector3 myPos = Position;
			Vector2 mySize = Size;
			uint myMask = TargetMask;
			float myHalfX = mySize.x * 0.5f;
			float myHalfZ = mySize.y * 0.5f;
			float preCullX = Mathf.Max(myHalfX + 1f, collisionCheckRangeX);
			float preCullZ = Mathf.Max(myHalfZ + 1f, collisionCheckRangeZ);
			for (int i = 0; i < collisionSystem.Count; i++)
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
				if (!hitX || !hitZ)
				{
					continue;
				}
				if (target.EntityType == EntityType.Enemy)
				{
					int enemyInstanceId = targetTr.GetInstanceID();
					_currentEnemyContactIds.Add(enemyInstanceId);
					if (!_previousEnemyContactIds.Contains(enemyInstanceId))
					{
						ResolveEnemyContact(target, tPos);
					}
				}
				else if (IsEnvironmentTarget(target.EntityType))
				{
					target.OnHit(this);
				}
			}
			_previousEnemyContactIds.Clear();
			_previousEnemyContactIds.UnionWith(_currentEnemyContactIds);
		}

		private void UpdateCharacterAttacks()
		{
			if (characterUnits.Count == 0)
			{
				return;
			}
			float now = Time.time;
			for (int i = 0; i < characterUnits.Count; i++)
			{
				CharacterUnit unit = characterUnits[i];
				if (!(unit == null) && unit.IsActive)
				{
					int id = unit.GetInstanceID();
					if (_nextAttackTimes.TryGetValue(id, out var nextAttackTime) && !(now < nextAttackTime))
					{
						TryPerformAttack(unit);
						_nextAttackTimes[id] = now + Mathf.Max(0.05f, attackInterval);
					}
				}
			}
		}

		private bool TryPerformAttack(CharacterUnit unit)
		{
			PlayerArmyAttackMode playerArmyAttackMode = attackMode;
			PlayerArmyAttackMode playerArmyAttackMode2 = playerArmyAttackMode;
			if (playerArmyAttackMode2 == PlayerArmyAttackMode.ThrownProjectile)
			{
				return TryPerformThrownProjectileAttack(unit);
			}
			return TryPerformDirectAttack(unit);
		}

		private bool TryPerformDirectAttack(CharacterUnit unit)
		{
			if (unit == null || !unit.IsActive)
			{
				return false;
			}
			CollisionSystem collisionSystem = CollisionSystem.Instance;
			if (collisionSystem == null || collisionSystem.Count <= 0)
			{
				return false;
			}
			Vector2 attackWindow = ResolveAttackWindow();
			Vector3 forward = unit.transform.forward;
			Vector3 right = unit.transform.right;
			Vector3 origin = unit.transform.position + forward * Mathf.Max(0f, attackOriginOffset);
			float range = Mathf.Max(0.1f, attackWindow.y);
			float halfWidth = Mathf.Max(0.05f, attackWindow.x * 0.5f);
			IHitable bestTarget = null;
			float bestForward = float.MaxValue;
			Vector3 bestTargetPos = default(Vector3);
			for (int i = 0; i < collisionSystem.Count; i++)
			{
				IHitable target = collisionSystem.GetTargetBySortedIndex(i);
				if (target == null || !target.IsActive || target == unit)
				{
					continue;
				}
				Transform targetTr = collisionSystem.GetTransform(i);
				if (targetTr == null)
				{
					continue;
				}
				ColliderData colData = collisionSystem.GetColliderData(i);
				uint categoryBits = ((colData.CategoryBits != 0) ? colData.CategoryBits : ((uint)(1 << (int)target.EntityType)));
				if ((TargetMask & categoryBits) == 0)
				{
					continue;
				}
				Vector3 delta = targetTr.position - origin;
				float forwardDist = Vector3.Dot(delta, forward);
				if (!(forwardDist < 0f) && !(forwardDist > range))
				{
					float lateralDist = Mathf.Abs(Vector3.Dot(delta, right));
					float targetHalfWidth = Mathf.Max(Mathf.Abs(colData.Size.x), Mathf.Abs(colData.Size.z));
					if (!(lateralDist > halfWidth + targetHalfWidth) && !(forwardDist >= bestForward))
					{
						bestForward = forwardDist;
						bestTarget = target;
						bestTargetPos = targetTr.position;
					}
				}
			}
			if (bestTarget == null)
			{
				return false;
			}
			unit.PlayAnimation(AnimationType.Attack, 0f);
			int effectiveDamage = ResolveEffectiveAttackDamage();
			UnitAttackSource attackSource = new UnitAttackSource(unit.transform, origin, attackWindow, effectiveDamage, TargetMask);
			attackSource.OnAttackSucceed(bestTarget);
			bestTarget.OnHit(attackSource);
			this.OnAttackComplete?.Invoke(bestTarget);
			if (effectSystem != null)
			{
				effectSystem.PlayEffectAt(EffectType.Attack, bestTargetPos, Quaternion.identity, unit.transform);
			}
			return true;
		}

		private bool TryPerformThrownProjectileAttack(CharacterUnit unit)
		{
			if (unit == null || !unit.IsActive)
			{
				return false;
			}
			if (weaponProjectilePrefab == null)
			{
				return TryPerformDirectAttack(unit);
			}
			unit.ShowWeapon();
			unit.PlayAnimation(AnimationType.Attack, 0.4f, delegate
			{
				if (GameplayManager.IsGameStarted && !(unit == null) && unit.IsActive)
				{
					Vector3 forward = unit.transform.forward;
					Transform projectilePoint = unit.ProjectilePoint;
					Vector3 vector = ((projectilePoint != null) ? projectilePoint.position : (unit.transform.position + forward * Mathf.Max(0f, attackOriginOffset)));
					Quaternion rotation = unit.transform.rotation;
					float distance = Mathf.Max(0.1f, projectileDistance);
					float duration = Mathf.Max(0.55f, projectileDuration);
					int damage = ResolveEffectiveAttackDamage();
					WeaponUnit weaponUnit = weaponProjectilePrefab.Spawn(vector, rotation);
					if (weaponUnit == null)
					{
						TryPerformDirectAttack(unit);
					}
					else
					{
						weaponUnit.SetFly();
						if (!weaponUnit.Launch(vector, forward, distance, duration, 0f, projectileRotationSpeed * (3.14159265f / 180f), damage, EnemyProjectileSystem.ProjectileSpinAxis.Y, EnemyProjectileSystem.ProjectileMotionMode.Straight))
						{
							weaponUnit.Despawn();
							TryPerformDirectAttack(unit);
						}
						unit.PlayAttackEffect();
						unit.HideWeapon();
					}
				}
			});
			return true;
		}

		private Vector2 ResolveAttackWindow()
		{
			switch (attackMode)
			{
			case PlayerArmyAttackMode.Melee:
				return meleeAttackSize;
			default:
				return new Vector2(rangedAttackSize.x, Mathf.Max(0.1f, projectileDistance));
			}
		}

		private void InitializeRuntimeUnit(CharacterUnit unit, int level, float? nextAttackTime = null, bool playMoveAnimation = false)
		{
			if (!(unit == null))
			{
				if (unit.transform.parent != GetBodyRoot())
				{
					unit.transform.SetParent(GetBodyRoot(), true);
				}
				unit.Initialize(level, true);
				unit.Setup(level);
				CharacterListDataSO list = ResolveCharacterList();
				if (list != null)
				{
					ApplyUnitCombatProfile(list.GetCharacterByLevel(level));
				}
				if (_weaponOverridePrefab != null)
				{
					unit.SetWeaponPrefabOverride(_weaponOverridePrefab);
				}
				else
				{
					unit.ShowWeapon();
				}
				unit.PlayAnimation((!playMoveAnimation) ? AnimationType.Idle : AnimationType.Move, 0f);
				RegisterRuntimeUnit(unit);
				SetNextAttackTime(unit, nextAttackTime ?? (Time.time + attackInterval));
				if (!_activeSpawnedUnits.Contains(unit))
				{
					_activeSpawnedUnits.Enqueue(unit);
				}
			}
		}

		private void RegisterRuntimeUnit(CharacterUnit unit)
		{
			if (!(unit == null))
			{
				CollisionSystem.Register(unit, unit.transform);
				EnemyProjectileSystem.RegisterTarget(unit);
			}
		}

		private void UnregisterRuntimeUnit(CharacterUnit unit, bool deactivate)
		{
			if (!(unit == null))
			{
				CollisionSystem.Unregister(unit);
				EnemyProjectileSystem.UnregisterTarget(unit);
				_nextAttackTimes.Remove(unit.GetInstanceID());
				if (deactivate && unit.gameObject.activeInHierarchy)
				{
					unit.RecycleImmediate();
				}
				else if (unit.gameObject.activeInHierarchy)
				{
					unit.RecycleImmediate();
				}
			}
		}

		private void PruneInactiveSpawnedUnits()
		{
			for (int i = characterUnits.Count - 1; i >= 0; i--)
			{
				CharacterUnit unit = characterUnits[i];
				if (!(unit != null) || !unit.IsActive)
				{
					UnregisterRuntimeUnit(unit, false);
					characterUnits.RemoveAt(i);
				}
			}
			_activeSpawnedUnits.Clear();
			for (int j = 0; j < characterUnits.Count; j++)
			{
				CharacterUnit unit2 = characterUnits[j];
				if (unit2 != null && unit2.IsActive)
				{
					_activeSpawnedUnits.Enqueue(unit2);
				}
			}
		}

		private bool TryReserveSpawnSlot()
		{
			PruneInactiveSpawnedUnits();
			int cap = Mathf.Clamp(maxActiveSpawnedUnits, 1, 32);
			return _activeSpawnedUnits.Count < cap;
		}

		private void SetNextAttackTime(CharacterUnit unit, float nextAttackTime)
		{
			if (!(unit == null))
			{
				_nextAttackTimes[unit.GetInstanceID()] = nextAttackTime;
			}
		}

		private bool IsEnvironmentTarget(EntityType entityType)
		{
			return entityType == EntityType.CapacityFactory || entityType == EntityType.CapacityGate || entityType == EntityType.ResourceTower || entityType == EntityType.PowerGate || entityType == EntityType.Item || entityType == EntityType.FinishTrigger || entityType == EntityType.FinishTower || entityType == EntityType.GateNewEra;
		}

		private void ResolveEnemyContact(IHitable enemyTarget, Vector3 enemyPos)
		{
			if (enemyTarget != null)
			{
				if (TryGetClosestActiveCharacterUnit(enemyPos, out var victim))
				{
					victim.OnHit((enemyTarget as IAttacker) ?? this);
				}
				enemyTarget.OnHit(this);
			}
		}

		private bool TryGetClosestActiveCharacterUnit(Vector3 enemyPos, out CharacterUnit victim)
		{
			victim = null;
			float bestDistance = float.MaxValue;
			for (int i = 0; i < characterUnits.Count; i++)
			{
				CharacterUnit unit = characterUnits[i];
				if (!(unit == null) && unit.IsActive)
				{
					Vector3 delta = unit.Position - enemyPos;
					delta.y = 0f;
					float distance = delta.sqrMagnitude;
					if (!(distance >= bestDistance))
					{
						bestDistance = distance;
						victim = unit;
					}
				}
			}
			return victim != null;
		}

		private Transform GetBodyRoot()
		{
			return (bodyRoot != null) ? bodyRoot : base.transform;
		}
	}
}
