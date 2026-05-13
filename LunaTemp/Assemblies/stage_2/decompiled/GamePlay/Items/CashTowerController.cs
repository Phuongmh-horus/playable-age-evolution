using System;
using System.Collections;
using System.Collections.Generic;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Effects;
using GamePlay.Entities;
using GamePlay.HealthSystems;
using GamePlay.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace GamePlay.Items
{
	public class CashTowerController : ItemUnit
	{
		[Header("Refs")]
		[SerializeField]
		private HealthComponent healthComponent;

		[SerializeField]
		private TMP_Text currentHpText;

		[SerializeField]
		private TMP_Text maxHpText;

		[SerializeField]
		private BlockDebrisController blockDebrisController;

		[SerializeField]
		private HitTextFlyEffect hitTextFlyEffect;

		[Header("Visuals")]
		[SerializeField]
		private MeshRenderer baseMesh;

		[SerializeField]
		private Color baseColor = Color.white;

		[SerializeField]
		private Transform towerVisualRoot;

		[SerializeField]
		private string[] colorPropertyNames = new string[3] { "_BaseColor", "_Color", "_TintColor" };

		[Header("Sound Effects")]
		[SerializeField]
		private AudioClipName destroySfx;

		[SerializeField]
		private AudioClipName hitByWheelSfx;

		[Header("Money Drop")]
		[SerializeField]
		private Transform moneyRoot;

		[SerializeField]
		private float moneyDropImpulse = 1.5f;

		[SerializeField]
		private float moneyGroundY = 0f;

		[SerializeField]
		private bool dropMoneyOnWheelDestroy = true;

		[Header("Hit Scale Pulse")]
		[SerializeField]
		private float scaleUp = 1.08f;

		[SerializeField]
		private float scaleUpDuration = 0.08f;

		[SerializeField]
		private float scaleDownDuration = 0.15f;

		[Header("Events")]
		[Tooltip("Nếu không tìm được IGameplayFlow trong scene, event này sẽ được gọi khi tower chết.")]
		[SerializeField]
		private UnityEvent onTowerDestroyedFallback;

		[Header("Flow")]
		[SerializeField]
		private MonoBehaviour flowProvider;

		private IGameplayFlow _flow;

		private bool _deathHandled;

		private Vector3 _originalScale;

		private Coroutine _scalePulseRoutine;

		private bool _registeredCollision;

		[SerializeField]
		private HitComponent _hitComponent;

		private readonly List<MeshRenderer> _cachedColorRenderers = new List<MeshRenderer>(16);

		private readonly List<int> _cachedColorPropertyIds = new List<int>(16);

		private MaterialPropertyBlock _colorMpb;

		private bool _warnedMissingHitComponentRuntime;

		private new void Awake()
		{
			if (_entityType == EntityType.None || _entityType == EntityType.Item)
			{
				_entityType = EntityType.FinishTower;
			}
		}

		public override void Initialize()
		{
			base.Initialize();
			EnsureCollisionRegistration();
			if (healthComponent != null)
			{
				Pack.Healable = healthComponent;
				ActiveFlags |= CapabilityFlags.Heal;
				Pack.Healable.Initialize();
				RegisterEvents(false);
				RegisterEvents(true);
			}
			_deathHandled = false;
			if (hitTextFlyEffect != null)
			{
				hitTextFlyEffect.enabled = true;
			}
			CacheMoneyItems();
			BuildColorRendererCache();
			ApplyColor(baseColor);
			_originalScale = base.transform.localScale;
			if (healthComponent != null)
			{
				HandleHealthChanged(healthComponent.CurrentHealth, healthComponent.MaxHealth);
			}
		}

		private void OnEnable()
		{
			ResolveFlow();
			EnsureCollisionRegistration();
			if (healthComponent != null)
			{
				healthComponent.OnHealthChanged += HandleHealthChanged;
				HandleHealthChanged(healthComponent.CurrentHealth, healthComponent.MaxHealth);
			}
		}

		private void OnDisable()
		{
			if (healthComponent != null)
			{
				healthComponent.OnHealthChanged -= HandleHealthChanged;
			}
			if (_registeredCollision && Pack.Hitable != null)
			{
				CollisionSystem.Unregister(Pack.Hitable);
				_registeredCollision = false;
			}
		}

		private void ResolveFlow()
		{
			_flow = flowProvider as IGameplayFlow;
		}

		private void EnsureCollisionRegistration()
		{
			if (!Application.isPlaying || _registeredCollision)
			{
				return;
			}
			if (_hitComponent == null && !_warnedMissingHitComponentRuntime)
			{
				_warnedMissingHitComponentRuntime = true;
			}
			if (!(_hitComponent == null))
			{
				_hitComponent.Initialize();
				if (Pack.Hitable != null && Pack.Hitable != _hitComponent)
				{
					CollisionSystem.Unregister(Pack.Hitable);
				}
				Pack.Hitable = _hitComponent;
				ActiveFlags |= CapabilityFlags.Hit;
				CollisionSystem.Register(_hitComponent, base.transform);
				_registeredCollision = true;
			}
		}

		private void HandleHealthChanged(int current, int max)
		{
			if (currentHpText != null)
			{
				currentHpText.text = TextUtility.ToShortNumberString(current);
			}
			if (maxHpText != null)
			{
				maxHpText.text = TextUtility.ToShortNumberString(max);
			}
		}

		protected override void HandleHealthChange(int current, int max)
		{
			if (current <= 0 && !_deathHandled)
			{
				_deathHandled = true;
				Debug.Log($"[CashTowerController] Tower destroyed. Current HP: {current}/{max}", this);
				HandleDead();
				Debug.Log("[CashTowerController] Calling DespawnInterval after death handling.", this);
				DespawnInterval();
			}
		}

		protected override void HandleNonWheelCollision(IAttacker source)
		{
			base.HandleNonWheelCollision(source);
			PlayScalePulse();
			if (!_deathHandled && healthComponent != null && healthComponent.CurrentHealth <= 0)
			{
				_deathHandled = true;
				Debug.Log("[CashTowerController] Tower destroyed. Current HP: Unknow", this);
				HandleDead();
				Debug.Log("[CashTowerController] Calling DespawnInterval after death handling.", this);
				DespawnInterval();
			}
		}

		private void HandleDead()
		{
			BreakTowerVisuals();
			DropMoneyItems();
			if (blockDebrisController != null)
			{
				blockDebrisController.TriggerDebrisEffect();
			}
			if (MonoSingleton<SoundManager>.Instance != null && destroySfx != 0)
			{
				MonoSingleton<SoundManager>.Instance.PlayOneShot(destroySfx);
			}
			onTowerDestroyedFallback?.Invoke();
		}

		protected override void HandleWheelCollision()
		{
			if (GameplayManager.IsGameStarted)
			{
				GameplayManager.IsGameStarted = false;
				RegisterEvents(false);
				if (MonoSingleton<SoundManager>.Instance != null && hitByWheelSfx != 0)
				{
					MonoSingleton<SoundManager>.Instance.PlayOneShot(hitByWheelSfx);
				}
				if (dropMoneyOnWheelDestroy && !_deathHandled)
				{
					_deathHandled = true;
					HandleDead();
					DespawnInterval();
				}
				MonoSingleton<GameplayManager>.Instance.PauseGame();
				if (MonoSingleton<GameplayManager>.Instance != null)
				{
					MonoSingleton<GameplayManager>.Instance.SetMilestoneOverridePosition(base.transform.position);
				}
				MonoSingleton<GameplayManager>.Instance.EndGame(true);
			}
		}

		public void ApplyColor(Color color)
		{
			baseColor = color;
			ApplyColorToRenderers();
			if (blockDebrisController != null)
			{
				blockDebrisController.BaseColor = baseColor;
			}
		}

		private void ApplyColorToRenderers()
		{
			if (_cachedColorRenderers.Count == 0 || _cachedColorRenderers.Count != _cachedColorPropertyIds.Count)
			{
				BuildColorRendererCache();
			}
			if (_cachedColorRenderers.Count == 0)
			{
				return;
			}
			if (_colorMpb == null)
			{
				_colorMpb = new MaterialPropertyBlock();
			}
			for (int i = 0; i < _cachedColorRenderers.Count; i++)
			{
				MeshRenderer renderer = _cachedColorRenderers[i];
				if (!(renderer == null))
				{
					int propId = _cachedColorPropertyIds[i];
					if (propId != 0)
					{
						renderer.GetPropertyBlock(_colorMpb);
						_colorMpb.SetColor(propId, baseColor);
						renderer.SetPropertyBlock(_colorMpb);
					}
				}
			}
		}

		protected override void DespawnInterval()
		{
			base.DespawnInterval();
		}

		private void BuildColorRendererCache()
		{
			_cachedColorRenderers.Clear();
			_cachedColorPropertyIds.Clear();
			Transform root = ((towerVisualRoot != null) ? towerVisualRoot : base.transform);
			if (root == null)
			{
				return;
			}
			MeshRenderer[] renderers = root.GetComponentsInChildren<MeshRenderer>(true);
			foreach (MeshRenderer renderer in renderers)
			{
				if (renderer == null || IsMoneyRenderer(renderer))
				{
					continue;
				}
				Material mat = renderer.sharedMaterial;
				if (!(mat == null))
				{
					int propId = ResolveColorPropertyId(mat);
					if (propId != 0)
					{
						_cachedColorRenderers.Add(renderer);
						_cachedColorPropertyIds.Add(propId);
					}
				}
			}
		}

		private int ResolveColorPropertyId(Material mat)
		{
			if (mat == null)
			{
				return 0;
			}
			if (colorPropertyNames != null)
			{
				for (int i = 0; i < colorPropertyNames.Length; i++)
				{
					string prop = colorPropertyNames[i];
					if (!string.IsNullOrEmpty(prop) && mat.HasProperty(prop))
					{
						return Shader.PropertyToID(prop);
					}
				}
			}
			if (mat.HasProperty("_BaseColor"))
			{
				return Shader.PropertyToID("_BaseColor");
			}
			if (mat.HasProperty("_Color"))
			{
				return Shader.PropertyToID("_Color");
			}
			if (mat.HasProperty("_TintColor"))
			{
				return Shader.PropertyToID("_TintColor");
			}
			return 0;
		}

		private bool IsMoneyRenderer(MeshRenderer renderer)
		{
			if (renderer == null)
			{
				return false;
			}
			if (renderer.name.StartsWith("finish_money", StringComparison.Ordinal))
			{
				return true;
			}
			if (moneyRoot != null && moneyRoot != towerVisualRoot && moneyRoot != base.transform && renderer.transform.IsChildOf(moneyRoot))
			{
				return true;
			}
			return renderer.name.IndexOf("money", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		private void CacheMoneyItems()
		{
			if (moneyRoot == null)
			{
				moneyRoot = ((towerVisualRoot != null) ? towerVisualRoot : base.transform);
			}
		}

		private void DropMoneyItems()
		{
			Transform root = ((moneyRoot != null) ? moneyRoot : base.transform);
			if (root == null)
			{
				return;
			}
			Transform[] children = root.GetComponentsInChildren<Transform>(true);
			int droppedCount = 0;
			foreach (Transform t in children)
			{
				if (t == null || t == root)
				{
					continue;
				}
				bool isMoneyName = t.name.StartsWith("finish_money", StringComparison.Ordinal);
				CurrencyDropItem existingCurrency = t.GetComponent<CurrencyDropItem>();
				if (!isMoneyName && existingCurrency == null)
				{
					continue;
				}
				t.SetParent(null, true);
				t.gameObject.SetActive(true);
				Rigidbody rb = t.GetComponent<Rigidbody>();
				if (rb != null)
				{
					UnityEngine.Object.Destroy(rb);
				}
				CurrencyDropItem currency = ((existingCurrency != null) ? existingCurrency : t.gameObject.AddComponent<CurrencyDropItem>());
				if (!(currency == null))
				{
					currency.Initialize();
					currency.SetAutoClaimOnGround(false);
					currency.SetClaimType(CurrencyType.Cash);
					currency.SetGroundY(moneyGroundY);
					float value = ((currency.Amount > 0f) ? currency.Amount : 1f);
					Vector3 dir = (t.position - base.Transform.position).normalized;
					if (dir == Vector3.zero)
					{
						dir = UnityEngine.Random.onUnitSphere;
					}
					Vector3 velocity = dir * moneyDropImpulse;
					currency.Initialize(velocity, value, true);
					droppedCount++;
				}
			}
			if (droppedCount == 0)
			{
				DropCurrencyEffect effect = GetComponentInChildren<DropCurrencyEffect>(true);
				if (effect != null)
				{
					effect.SpawnCurrency(root.position);
				}
				else
				{
					Debug.LogWarning("[CashTower] No finish_money children and no DropCurrencyEffect on " + base.gameObject.name + ".");
				}
			}
		}

		private void BreakTowerVisuals()
		{
			if (towerVisualRoot == null)
			{
				towerVisualRoot = base.transform.Find("Tower") ?? base.transform;
			}
			if (towerVisualRoot == null)
			{
				return;
			}
			Transform[] children = towerVisualRoot.GetComponentsInChildren<Transform>(true);
			foreach (Transform t in children)
			{
				if (!(t == null) && !string.IsNullOrEmpty(t.name) && !t.name.StartsWith("finish_money", StringComparison.Ordinal) && (t.name.StartsWith("finish_tower", StringComparison.Ordinal) || t.name.StartsWith("tower_m", StringComparison.Ordinal)))
				{
					t.gameObject.SetActive(false);
				}
			}
		}

		private void PlayScalePulse()
		{
			if (base.isActiveAndEnabled)
			{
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
	}
}
