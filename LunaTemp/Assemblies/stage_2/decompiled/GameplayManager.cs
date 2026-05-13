using System.Collections;
using System.Collections.Generic;
using GamePlay.AnimationSystems;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Crushers;
using GamePlay.Enemies;
using GamePlay.Items;
using GamePlay.Managers;
using GamePlay.Map;
using GamePlay.OscillationSystems;
using PlayerArmy;
using UnityEngine;
using UnityEngine.Events;
using WeaponCraft;

public class GameplayManager : MonoSingleton<GameplayManager>, IGameplayFlow
{
	[Header("Playable Level (drag trực tiếp - không dùng DataManager/ConfigHolder)")]
	[SerializeField]
	private EraDataSO playableEra;

	[SerializeField]
	private ContentDataSO playableContent;

	[Header("Playable Config")]
	[SerializeField]
	private bool activeTurnable = true;

	[SerializeField]
	private bool disableEndGameCameraSwitch = true;

	[SerializeField]
	private bool useCtaOnlyEndgameMode = false;

	[SerializeField]
	private List<CardSpawnRequestData> initialCards;

	[SerializeField]
	private AudioClipName winEndcardSfx = AudioClipName.SFX_Level_Complete;

	[Header("Refs")]
	[SerializeField]
	private MapGenerator mapGenerator;

	[SerializeField]
	private MapContentGenerator contentGenerator;

	[Header("Player/Wheel")]
	[HideInInspector]
	public WheelUnit Turnable;

	public float TurnableSpawnOffset = 7.5f;

	public bool followHorizontal = true;

	[Header("Player/Army (New System)")]
	[SerializeField]
	private PlayerArmySystem playerArmyPrefab;

	[Header("Gameplay Variables")]
	public GamePlayVariable gamePlayVariable;

	[Header("Startup Performance")]
	[SerializeField]
	private int initItemsPerFrame = 12;

	[SerializeField]
	private int spawnItemsPerFrame = 20;

	[Header("Startup Flow")]
	[SerializeField]
	private bool waitForTapBeforeGameplay = true;

	[SerializeField]
	private bool autoStartIfTutorialMissing = true;

	[Header("Milestone (Playable)")]
	[SerializeField]
	private bool showMilestoneOnWin = true;

	[SerializeField]
	private float milestoneEndcardDelay = 1f;

	public static bool IsGameStarted;

	private bool _endGameSfxPlayed;

	private WeaponItem _mainWeapon;

	private int gold;

	private int gem;

	public UnityAction<WeaponItem> OnWeaponChange;

	public UnityAction<int> OnGoldChanged;

	public UnityAction<int> OnGemChanged;

	private Coroutine _startGameRoutine;

	private Coroutine _endGameRoutine;

	private readonly List<CardSpawnRequestData> _singleRequestBuffer = new List<CardSpawnRequestData>(1);

	private readonly List<IHitable> _collisionHitablesBuffer = new List<IHitable>(128);

	private readonly List<Transform> _collisionTransformsBuffer = new List<Transform>(128);

	private MilestoneOnMap _currentMilestone;

	private bool _hasMilestoneOverride;

	private Vector3 _milestoneWorldPosOverride;

	public EraDataSO PlayableEra => playableEra;

	public PlayerArmySystem ActiveArmy { get; private set; }

	private bool IsArmyMode => playerArmyPrefab != null;

	public int Gold => gold;

	public int Gem => gem;

	public WeaponItem MainWeapon => _mainWeapon;

	public Transform PlayerTransform => (IsArmyMode && ActiveArmy != null) ? ActiveArmy.BodyTransform : ((Turnable != null) ? Turnable.Transform : null);

	bool IGameplayFlow.IsGameStarted => IsGameStarted;

	public void AddGold(int amount)
	{
		if (amount > 0)
		{
			gold += amount;
			OnGoldChanged?.Invoke(gold);
		}
	}

	public void AddCash(int amount)
	{
		if (amount > 0)
		{
			gem += amount;
			OnGemChanged?.Invoke(gem);
		}
	}

	public bool TrySpendGold(int amount)
	{
		if (amount <= 0)
		{
			return true;
		}
		if (gold < amount)
		{
			return false;
		}
		gold -= amount;
		OnGoldChanged?.Invoke(gold);
		return true;
	}

	public bool TrySpendGem(int amount)
	{
		if (amount <= 0)
		{
			return true;
		}
		if (gem < amount)
		{
			return false;
		}
		gem -= amount;
		OnGemChanged?.Invoke(gem);
		return true;
	}

	public void ResetGold(int value = 0)
	{
		gold = Mathf.Max(0, value);
		OnGoldChanged?.Invoke(gold);
	}

	public void ResetGem(int value = 0)
	{
		gem = Mathf.Max(0, value);
		OnGemChanged?.Invoke(gem);
	}

	private void Start()
	{
		DataManager.InitData();
		StartCoroutine(CoBootPlayable());
	}

	private IEnumerator CoBootPlayable()
	{
		yield return StartCoroutine(CoLoadPlayableLevel());
		yield return StartCoroutine(CoInitializeGeneratedContent());
		StartGame();
	}

	private void Update()
	{
		if (IsGameStarted)
		{
			float dt = Time.deltaTime;
			HitTextFlyEffect.TickActiveControllers(dt);
			DeathScaleEffect.TickActiveEffects(dt);
			BrickFallMotion.TickActiveMotions(dt);
			MonoSingleton<OscillationSystem>.Instance?.ManualUpdate();
			CombatSystem.Instance?.ManualUpdate();
		}
	}

	public void ReloadLevel()
	{
		StartCoroutine(CoReload());
	}

	private IEnumerator CoReload()
	{
		IsGameStarted = false;
		yield return StartCoroutine(CoLoadPlayableLevel());
		yield return StartCoroutine(CoInitializeGeneratedContent());
		CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.Waiting, CameraFollow.TransitionMode.Instant);
		StartGame();
	}

	private IEnumerator CoLoadPlayableLevel()
	{
		if (playableEra == null || playableContent == null)
		{
			Debug.LogError($"[GameplayManager] playableEra({playableEra == null})/playableContent({playableContent == null}) is null. Drag vào Inspector.");
			yield break;
		}
		if (!(mapGenerator != null) || mapGenerator.GetActiveSegments().Count <= 0 || (mapGenerator != null && mapGenerator.CurrentMapData != null && mapGenerator.CurrentMapData != playableEra.MapData))
		{
			mapGenerator.GenerateMap(playableEra.MapData);
		}
		if (IsArmyMode)
		{
			yield return StartCoroutine(CoSpawnPlayerArmy(playableEra));
		}
		else
		{
			yield return StartCoroutine(CoSpawnTurnTable(playableEra));
		}
		if (MonoSingleton<EnemyManager>.Instance != null)
		{
			MonoSingleton<EnemyManager>.Instance.UnregisterAllEnemies();
		}
		else
		{
			Debug.LogWarning("[GameplayManager] EnemyManager.Instance is NULL!");
		}
		EnemyProjectileSystem.UnregisterPlayer();
		yield return null;
		if (contentGenerator != null)
		{
			if (contentGenerator.HasPrebakedContent())
			{
				contentGenerator.UsePrebakedContent(false);
			}
			else
			{
				yield return StartCoroutine(contentGenerator.GenerateContentDataAsync(playableContent, false, Mathf.Max(1, spawnItemsPerFrame)));
			}
		}
		else
		{
			Debug.LogError("[GameplayManager] contentGenerator is NULL!");
		}
		TrackPreviewCameraState trackPreview = CameraManager.Instance.GetCameraFollow().GetStateByName(CameraFollow.CameraStateName.TrackPreview) as TrackPreviewCameraState;
		if ((bool)trackPreview && mapGenerator.activeSegments != null && mapGenerator.activeSegments.Count > 0)
		{
			trackPreview.startPoint = mapGenerator.activeSegments[0].EntryPoint;
			trackPreview.endPoint = mapGenerator.activeSegments[mapGenerator.activeSegments.Count - 1].ExitPoint;
		}
		StaticCameraState finishView = CameraManager.Instance.GetCameraFollow().GetStateByName(CameraFollow.CameraStateName.Finish) as StaticCameraState;
		if ((bool)finishView && (bool)contentGenerator.GateNewEraTrans)
		{
			finishView.SetTargetTransform(contentGenerator.GateNewEraTrans);
		}
		if (_currentMilestone != null)
		{
			_currentMilestone.Despawn();
			_currentMilestone = null;
		}
		if (playableEra.Milestone != null && contentGenerator != null)
		{
			_currentMilestone = contentGenerator.SpawnMilestoneItem(playableEra.Milestone);
			if (_currentMilestone != null)
			{
				_currentMilestone.gameObject.SetActive(false);
			}
		}
	}

	private IEnumerator CoInitializeGeneratedContent()
	{
		if (contentGenerator == null)
		{
			yield break;
		}
		List<ItemUnit> items = contentGenerator.generatedObjects;
		if (items == null || items.Count == 0)
		{
			yield break;
		}
		int batchSize = Mathf.Max(1, initItemsPerFrame);
		for (int i = 0; i < items.Count; i++)
		{
			ItemUnit item = items[i];
			if (item != null)
			{
				item.Initialize();
			}
			if ((i + 1) % batchSize == 0)
			{
				yield return null;
			}
		}
	}

	private IEnumerator CoSpawnTurnTable(EraDataSO eraData)
	{
		Transform playerSpawnRect = mapGenerator.GetSpawnPlayerTransform();
		if (playerSpawnRect == null)
		{
			yield break;
		}
		TurntableDataSO turntable = eraData.Turntable;
		if (!(turntable == null) && !(turntable.TurntablePrefab == null))
		{
			if ((bool)Turnable)
			{
				Object.Destroy(Turnable.gameObject);
				Turnable = null;
				yield return null;
			}
			Turnable = Object.Instantiate(turntable.TurntablePrefab, base.transform);
			Turnable.Transform.position = playerSpawnRect.position + Vector3.forward * TurnableSpawnOffset;
			Turnable.Transform.rotation = playerSpawnRect.rotation;
			if (mapGenerator != null)
			{
				Transform wheelTransform = ((Turnable.fullBody != null) ? Turnable.fullBody : Turnable.Transform);
				mapGenerator.BindWheelTransform(wheelTransform);
			}
			Turnable.SetIdle();
			EnemyProjectileSystem.RegisterPlayer(Turnable);
			if (followHorizontal)
			{
				CameraManager.Instance.SetPlayerTransform(Turnable.fullBody);
			}
			else
			{
				CameraManager.Instance.SetPlayerTransform(Turnable.Transform);
			}
		}
	}

	private IEnumerator CoSpawnPlayerArmy(EraDataSO eraData)
	{
		Transform playerSpawnRect = mapGenerator.GetSpawnPlayerTransform();
		if (!(playerSpawnRect == null))
		{
			if (ActiveArmy != null)
			{
				Object.Destroy(ActiveArmy.gameObject);
				ActiveArmy = null;
				yield return null;
			}
			ActiveArmy = Object.Instantiate(playerArmyPrefab, base.transform);
			ActiveArmy.transform.position = playerSpawnRect.position + Vector3.forward * TurnableSpawnOffset;
			ActiveArmy.transform.rotation = playerSpawnRect.rotation;
			if (mapGenerator != null)
			{
				mapGenerator.BindWheelTransform(ActiveArmy.BodyTransform);
			}
			CameraManager.Instance.SetPlayerTransform(ActiveArmy.BodyTransform);
			ActiveArmy.Initialize();
			ActiveArmy.SetIdle();
		}
	}

	public void StartGame(bool activeTurnable = true)
	{
		gamePlayVariable?.ResetNewGame();
		CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.FollowPlayer);
		CollisionSystem.UnregisterAll();
		_collisionHitablesBuffer.Clear();
		_collisionTransformsBuffer.Clear();
		if (contentGenerator != null && contentGenerator.generatedObjects != null)
		{
			List<ItemUnit> generated = contentGenerator.generatedObjects;
			int expected = generated.Count;
			if (_collisionHitablesBuffer.Capacity < expected)
			{
				_collisionHitablesBuffer.Capacity = expected;
			}
			if (_collisionTransformsBuffer.Capacity < expected)
			{
				_collisionTransformsBuffer.Capacity = expected;
			}
			foreach (ItemUnit g in generated)
			{
				if (!(g == null) && g.Pack.Hitable != null)
				{
					_collisionHitablesBuffer.Add(g.Pack.Hitable);
					Component hitableComponent = g.Pack.Hitable as Component;
					_collisionTransformsBuffer.Add((hitableComponent != null) ? hitableComponent.transform : g.Transform);
				}
			}
		}
		CollisionSystem.RegisterBatch(_collisionHitablesBuffer, _collisionTransformsBuffer);
		MonoSingleton<ConveyorManager>.Instance.SetGatePositions(contentGenerator.generatedObjects);
		gamePlayVariable?.ResetCharacterVariable();
		gamePlayVariable?.ResetWheelVariable();
		ResetGold();
		ResetGem();
		EnsureWeaponCraftStarterItem();
		IsGameStarted = false;
		if (activeTurnable)
		{
			if (IsArmyMode && ActiveArmy != null)
			{
				ActiveArmy.SetIdle();
				List<CardSpawnRequestData> seedCards2 = ((initialCards != null && initialCards.Count > 0) ? initialCards : BuildInitialWheelCardsFromRuntimeState());
				ActiveArmy.AddCards(seedCards2, CardSpawnEffectType.DropWithoutAction);
				if (_startGameRoutine != null)
				{
					StopCoroutine(_startGameRoutine);
					_startGameRoutine = null;
				}
				_startGameRoutine = StartCoroutine(CoActivateAfterInitialCards(0f));
			}
			else if (Turnable != null)
			{
				Turnable.SetIdle();
				List<CardSpawnRequestData> seedCards = ((initialCards != null && initialCards.Count > 0) ? initialCards : BuildInitialWheelCardsFromRuntimeState());
				Turnable.AddCards(seedCards, CardSpawnEffectType.DropWithoutAction);
				float spawnDelay = GetInitialCardSpawnDelay(seedCards, false);
				if (_startGameRoutine != null)
				{
					StopCoroutine(_startGameRoutine);
					_startGameRoutine = null;
				}
				_startGameRoutine = StartCoroutine(CoActivateAfterInitialCards(spawnDelay));
			}
			else
			{
				Debug.LogError("[GameplayManager] Turnable is NULL! Cannot activate wheel.");
				IsGameStarted = true;
			}
		}
		else
		{
			IsGameStarted = true;
		}
	}

	private float GetInitialCardSpawnDelay(List<CardSpawnRequestData> requests, bool includeDropAnimation = true)
	{
		if (!includeDropAnimation)
		{
			return 0f;
		}
		if (requests == null || requests.Count == 0)
		{
			return 0f;
		}
		int totalCards = 0;
		for (int i = 0; i < requests.Count; i++)
		{
			totalCards += Mathf.Max(0, requests[i].Amount);
		}
		if (totalCards <= 0)
		{
			return 0f;
		}
		float delayPerCard = 0.05f;
		float dropDuration = 0.3f;
		if (gamePlayVariable != null && gamePlayVariable.WheelVariable != null)
		{
			delayPerCard = gamePlayVariable.WheelVariable.DelayPerCard;
			dropDuration = gamePlayVariable.WheelVariable.DropDuration;
		}
		return Mathf.Max(0f, (float)(totalCards - 1) * delayPerCard + dropDuration);
	}

	private List<CardSpawnRequestData> BuildInitialWheelCardsFromRuntimeState()
	{
		int cardCount = 1;
		int cardLevel = 1;
		if (DataManager.PlayerData != null && DataManager.PlayerData.WheelData != null)
		{
			cardCount = Mathf.Max(1, DataManager.PlayerData.WheelData.CardCount);
			cardLevel = Mathf.Max(1, DataManager.PlayerData.WheelData.CardLevel);
		}
		List<CardSpawnRequestData> result = new List<CardSpawnRequestData>(cardCount);
		for (int i = 0; i < cardCount; i++)
		{
			result.Add(new CardSpawnRequestData(cardLevel, 1, CardType.Character));
		}
		return result;
	}

	private IEnumerator CoActivateAfterInitialCards(float delay)
	{
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		bool shouldWaitForTap = waitForTapBeforeGameplay;
		if (shouldWaitForTap && autoStartIfTutorialMissing && (!(LunaUIManager.Instance != null) || !LunaUIManager.Instance.IsTutorialVisible))
		{
			shouldWaitForTap = false;
		}
		if (shouldWaitForTap)
		{
			Turnable?.SetIdle();
			ActiveArmy?.SetIdle();
			IsGameStarted = false;
		}
		else
		{
			Turnable?.SetActive();
			ActiveArmy?.SetActive();
			IsGameStarted = true;
		}
		_startGameRoutine = null;
	}

	public void BeginFinishRace()
	{
		CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.FollowPlayerBeforeWin);
	}

	public void EndGame(bool isWin)
	{
		IsGameStarted = false;
		Turnable?.SetIdle();
		ActiveArmy?.SetIdle();
		EnemyProjectileSystem.ClearAllProjectiles();
		if (isWin && ActiveArmy != null)
		{
			ActiveArmy.PlayAnimationForAllUnits(AnimationType.ConveyorJump);
		}
		if (useCtaOnlyEndgameMode && isWin)
		{
			if (showMilestoneOnWin && TryPlayMilestone())
			{
				if (_endGameRoutine != null)
				{
					StopCoroutine(_endGameRoutine);
				}
				_endGameRoutine = StartCoroutine(CoFinishWinAfterMilestoneCtaOnly());
				return;
			}
			CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.Finish);
			LunaUIManager lunaUi = LunaUIManager.Instance;
			if (lunaUi != null)
			{
				lunaUi.ShowCtaOnlyEndgame();
			}
			else
			{
				GameEventBus.OnShowCTA?.Invoke();
			}
			if (playableEra != null)
			{
				StartCoroutine(IsArmyMode ? CoSpawnPlayerArmy(playableEra) : CoSpawnTurnTable(playableEra));
			}
			return;
		}
		if (!disableEndGameCameraSwitch)
		{
			if (isWin)
			{
				CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.Finish);
			}
			else
			{
				CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.LoseState);
			}
		}
		if (isWin)
		{
			if (showMilestoneOnWin && TryPlayMilestone())
			{
				if (_endGameRoutine != null)
				{
					StopCoroutine(_endGameRoutine);
				}
				_endGameRoutine = StartCoroutine(CoFinishWinAfterMilestone());
			}
			else
			{
				ExecuteWinEndFlow();
			}
		}
		else
		{
			GameEventBus.OnGameEnd?.Invoke(false);
		}
	}

	public void SetMilestoneOverridePosition(Vector3 worldPos)
	{
		_hasMilestoneOverride = true;
		_milestoneWorldPosOverride = worldPos;
	}

	private bool TryPlayMilestone()
	{
		if (_currentMilestone == null || contentGenerator == null)
		{
			return false;
		}
		if (_hasMilestoneOverride)
		{
			float positionOnMap = _milestoneWorldPosOverride.z - contentGenerator.Position.z;
			contentGenerator.SetPositionOnMap(_currentMilestone.transform, positionOnMap);
			_currentMilestone.PlayAnimOpen();
			_hasMilestoneOverride = false;
			return true;
		}
		if (contentGenerator.MilestonePoints == null || contentGenerator.MilestonePoints.Count == 0)
		{
			return false;
		}
		float maxPos = float.MinValue;
		foreach (float p in contentGenerator.MilestonePoints)
		{
			if (p > maxPos)
			{
				maxPos = p;
			}
		}
		if (maxPos <= float.MinValue)
		{
			return false;
		}
		contentGenerator.SetPositionOnMap(_currentMilestone.transform, maxPos);
		_currentMilestone.PlayAnimOpen();
		return true;
	}

	private IEnumerator CoFinishWinAfterMilestone()
	{
		float delay = Mathf.Max(0f, milestoneEndcardDelay);
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		ExecuteWinEndFlow();
		_endGameRoutine = null;
	}

	private IEnumerator CoFinishWinAfterMilestoneCtaOnly()
	{
		float delay = Mathf.Max(0f, milestoneEndcardDelay);
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		CameraManager.Instance.SetCameraStateByName(CameraFollow.CameraStateName.Finish);
		LunaUIManager lunaUi = LunaUIManager.Instance;
		if (lunaUi != null)
		{
			lunaUi.ShowCtaOnlyEndgame();
		}
		else
		{
			GameEventBus.OnShowCTA?.Invoke();
		}
		if (playableEra != null)
		{
			StartCoroutine(IsArmyMode ? CoSpawnPlayerArmy(playableEra) : CoSpawnTurnTable(playableEra));
		}
		_endGameRoutine = null;
	}

	private void ExecuteWinEndFlow()
	{
		if (!_endGameSfxPlayed && MonoSingleton<SoundManager>.Instance != null)
		{
			AudioClipName sfx = ((winEndcardSfx != 0) ? winEndcardSfx : AudioClipName.SFX_Level_Complete);
			if (sfx != 0)
			{
				MonoSingleton<SoundManager>.Instance.PlayOneShot(sfx);
			}
			_endGameSfxPlayed = true;
		}
		GameEventBus.OnGameEnd?.Invoke(true);
		GameEventBus.OnShowCTA?.Invoke();
	}

	public void EndGame()
	{
		EndGame(true);
	}

	public void OnCashTowerDestroyed()
	{
		EndGame(true);
	}

	public void PauseGame()
	{
		Turnable?.SetIdle();
		ActiveArmy?.SetIdle();
	}

	public void ContinueGame()
	{
		Turnable?.SetActive();
		ActiveArmy?.SetActive();
	}

	public void ChangeStatModifierData<TData>(TData statModifierData) where TData : StatModifierData
	{
		if (statModifierData.Type == StatType.None || statModifierData.Armor > 0)
		{
			return;
		}
		switch (statModifierData.Type)
		{
		case StatType.FireRate:
			gamePlayVariable.ChangeFireRateVariable(statModifierData.Value);
			if (ActiveArmy != null)
			{
				ActiveArmy.ApplyFireRateModifier(statModifierData.Value);
			}
			break;
		case StatType.FireRange:
			gamePlayVariable.ChangeFireRangeVariable(statModifierData.Value);
			if (ActiveArmy != null)
			{
				ActiveArmy.ApplyFireRangeModifier(statModifierData.Value);
			}
			break;
		case StatType.Character:
			if (statModifierData is CapacityIncreaseGateData gateData)
			{
				if (gateData.RequestDataList != null && gateData.RequestDataList.Count > 0)
				{
					for (int i = 0; i < gateData.RequestDataList.Count; i++)
					{
						CardSpawnRequestData req = gateData.RequestDataList[i];
					}
					AddCardsToPlayer(gateData.RequestDataList, CardSpawnEffectType.Drop);
				}
				else
				{
					Debug.LogError("[GameplayManager] ERROR: RequestDataList is EMPTY! No cards will be added from Gate!");
				}
			}
			else if (statModifierData is CapacityIncreaseFactoryData factoryData)
			{
				_singleRequestBuffer.Clear();
				_singleRequestBuffer.Add(new CardSpawnRequestData
				{
					Amount = factoryData.Value,
					Level = factoryData.Level
				});
				AddCardsToPlayer(_singleRequestBuffer, CardSpawnEffectType.Drop);
			}
			else
			{
				Debug.LogWarning("[GameplayManager] Unknown StatModifierData type for Character: " + statModifierData.GetType().Name);
			}
			break;
		case StatType.MoveSpeed:
			gamePlayVariable.ChangeMoveSpeedVariable(statModifierData.Value);
			break;
		case StatType.EvolutionPoint:
			gamePlayVariable.ChangeEvolutionPointVariable(statModifierData.Value);
			break;
		}
	}

	public void ResetStatModifierData(StatType statType)
	{
		if (statType != 0 && statType == StatType.MoveSpeed)
		{
			gamePlayVariable.ResetWheelVariable_MoveSpeed();
		}
	}

	public void SetMainWeapon(WeaponItem weapon)
	{
		_mainWeapon = weapon;
		OnWeaponChange?.Invoke(weapon);
	}

	private void AddCardsToPlayer(List<CardSpawnRequestData> cards, CardSpawnEffectType effect)
	{
		if (IsArmyMode)
		{
			ActiveArmy?.AddCards(cards, effect);
		}
		else
		{
			Turnable?.AddCards(cards, effect);
		}
	}

	private void EnsureWeaponCraftStarterItem()
	{
		WeaponCraftSystem craftSystem = MonoSingleton<WeaponCraftSystem>.Instance;
		if (!(craftSystem == null) && (craftSystem.Items == null || craftSystem.Items.Count == 0))
		{
			craftSystem.ReceiveItem(1, base.transform.position);
		}
	}
}
