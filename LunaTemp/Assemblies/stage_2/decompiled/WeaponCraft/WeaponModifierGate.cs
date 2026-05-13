using System.Collections;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using GamePlay.HealthSystems;
using GamePlay.Items;
using TMPro;
using UnityEngine;

namespace WeaponCraft
{
	public class WeaponModifierGate : StatModifierItem<WeaponModifierGateData>
	{
		private static readonly int FillAmountProp = Shader.PropertyToID("_FillAmount");

		[Header("Health Visual Settings")]
		[SerializeField]
		private SpriteRenderer progressSprite;

		[SerializeField]
		private float progressMinFill = 0.532f;

		[SerializeField]
		private float progressMaxFill = 0.792f;

		private MaterialPropertyBlock _progressMpb;

		private int _valueCollect;

		private int _countCollect;

		private const string collectFormat = "x {0}";

		[SerializeField]
		private TMP_Text collectText;

		[Header("Hit Component")]
		[SerializeField]
		private HitComponent hitComponent;

		[Header("Effect Component")]
		[SerializeField]
		private EffectComponent effectComponent;

		[Header("Health Component")]
		[SerializeField]
		private HealthComponent healthComponent;

		[Header("Hit Scale Pulse")]
		[SerializeField]
		private float scaleUp = 1.08f;

		[SerializeField]
		private float scaleUpDuration = 0.08f;

		[SerializeField]
		private float scaleDownDuration = 0.15f;

		private Vector3 _originalScale;

		private Coroutine _scalePulseRoutine;

		private int _lastScalePulseFrame = -1;

		private bool _awaitingCraftReset;

		protected new void Awake()
		{
			_progressMpb = new MaterialPropertyBlock();
			if (_entityType == EntityType.None)
			{
				_entityType = EntityType.PowerGate;
			}
			if (progressSprite == null)
			{
				progressSprite = GetComponentInChildren<SpriteRenderer>(true);
			}
			if (collectText == null)
			{
				collectText = GetComponentInChildren<TMP_Text>(true);
			}
			if (effectComponent == null)
			{
				effectComponent = GetComponentInChildren<EffectComponent>(true);
			}
			_originalScale = base.transform.localScale;
		}

		public override void Initialize()
		{
			base.Initialize();
			_awaitingCraftReset = false;
			_valueCollect = 0;
			_countCollect = 0;
			_originalScale = base.transform.localScale;
			bool shouldRefreshEvents = false;
			if (healthComponent == null)
			{
				healthComponent = GetComponentInChildren<HealthComponent>(true);
			}
			if (healthComponent != null)
			{
				shouldRefreshEvents = true;
				Pack.Healable = healthComponent;
				ActiveFlags |= CapabilityFlags.Heal;
				healthComponent.Initialize();
				healthComponent.SetImmortal(false);
				healthComponent.SetMaxHealth(healthComponent.MaxHealth);
				RegisterHealthVisualEvents();
				UpdateHealthVisual(healthComponent.CurrentHealth, healthComponent.MaxHealth);
			}
			if (hitComponent == null)
			{
				hitComponent = GetComponentInChildren<HitComponent>(true);
			}
			if (hitComponent != null)
			{
				shouldRefreshEvents = true;
				if (Pack.Hitable != null && Pack.Hitable != hitComponent)
				{
					CollisionSystem.Unregister(Pack.Hitable);
				}
				Pack.Hitable = hitComponent;
				ActiveFlags |= CapabilityFlags.Hit;
				hitComponent.Initialize();
				CollisionSystem.Register(hitComponent, hitComponent.transform);
			}
			if (effectComponent == null)
			{
				effectComponent = GetComponentInChildren<EffectComponent>(true);
			}
			if (effectComponent != null)
			{
				Pack.Effector = effectComponent;
				ActiveFlags |= CapabilityFlags.Effector;
				effectComponent.Initialize();
			}
			UpdateCollectVirual();
			if (shouldRefreshEvents)
			{
				RegisterEvents(false);
				RegisterEvents(true);
			}
		}

		private void UpdateCollectVirual()
		{
			if (collectText != null)
			{
				collectText.text = $"x {_countCollect + (Data?.Value ?? 0)}";
			}
		}

		private void OnDisable()
		{
			UnregisterHealthVisualEvents();
			if (_scalePulseRoutine != null)
			{
				StopCoroutine(_scalePulseRoutine);
				_scalePulseRoutine = null;
			}
		}

		private void OnDestroy()
		{
			UnregisterHealthVisualEvents();
			if (_scalePulseRoutine != null)
			{
				StopCoroutine(_scalePulseRoutine);
				_scalePulseRoutine = null;
			}
		}

		protected override void AdjustStatModifierValue(int value = 0)
		{
			if (value > 0)
			{
				_valueCollect += value;
				RecalculateCountCollect();
			}
		}

		protected override void HandleWheelCollision()
		{
			CraftStoredReward();
			PlayScalePulse();
			base.HandleWheelCollision();
			Pack.Effector?.PlayEffect(EffectType.Land, base.transform.position, Quaternion.identity);
		}

		protected override void HandleNonWheelCollision(IAttacker source)
		{
			base.HandleNonWheelCollision(source);
			PlayScalePulse();
		}

		protected override void HandleHealthChange(int current, int max)
		{
			if (current <= 0)
			{
				_awaitingCraftReset = true;
				Pack.Effector?.PlayEffect(EffectType.Break);
				if (healthComponent != null)
				{
					healthComponent.SetMaxHealth(max);
				}
			}
			else
			{
				if (_awaitingCraftReset && current >= max)
				{
					_awaitingCraftReset = false;
				}
				base.HandleHealthChange(current, max);
			}
		}

		private void RegisterHealthVisualEvents()
		{
			if (!(healthComponent == null))
			{
				healthComponent.OnHealthChange -= HandleHealthVisualChanged;
				healthComponent.OnHealthChange += HandleHealthVisualChanged;
			}
		}

		private void UnregisterHealthVisualEvents()
		{
			if (!(healthComponent == null))
			{
				healthComponent.OnHealthChange -= HandleHealthVisualChanged;
			}
		}

		private void HandleHealthVisualChanged(int current, int max)
		{
			UpdateHealthVisual(current, max);
		}

		private void RecalculateCountCollect()
		{
			int maxHealth = ((!(healthComponent != null)) ? 1 : Mathf.Max(1, healthComponent.MaxHealth));
			_countCollect = Mathf.Max(0, _valueCollect / maxHealth);
		}

		private void UpdateHealthVisual(int currentHealth, int maxHealth)
		{
			if (maxHealth > 0 && !(progressSprite == null))
			{
				float healthPercent = (float)Mathf.Clamp(currentHealth, 0, maxHealth) / (float)maxHealth;
				float fillAmount = Mathf.Lerp(progressMinFill, progressMaxFill, Mathf.Clamp01(healthPercent));
				UpdateCollectVirual();
				if (_progressMpb == null)
				{
					_progressMpb = new MaterialPropertyBlock();
				}
				progressSprite.GetPropertyBlock(_progressMpb);
				_progressMpb.SetFloat(FillAmountProp, fillAmount);
				progressSprite.SetPropertyBlock(_progressMpb);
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

		private void CraftStoredReward()
		{
			if (Data != null)
			{
				WeaponCraftSystem system = ResolveWeaponCraftSystem();
				if (!(system == null))
				{
					int tier = ResolveCollectTier(system);
					int amount = Mathf.Max(1, _countCollect + Data.Value);
					Vector3 spawnPosition = ((base.Transform != null) ? base.Transform.position : base.transform.position);
					system.ReceiveItem(tier, spawnPosition, amount);
					_valueCollect = 0;
					_countCollect = 0;
					UpdateCollectVirual();
				}
			}
		}

		private int ResolveCollectTier(WeaponCraftSystem system)
		{
			if (Data != null && Data.TierRequestList != null && Data.TierRequestList.Count > 0)
			{
				return ResolveTierByConfig(system, Data.TierRequestList[0].Tier);
			}
			int fallbackTier = Mathf.Max(1, (Data == null) ? 1 : Data.Value);
			return ResolveTierByConfig(system, fallbackTier);
		}

		private int ResolveTierByConfig(WeaponCraftSystem system, int tier)
		{
			int resolvedTier = Mathf.Max(1, tier);
			if (system == null || system.Config == null)
			{
				return resolvedTier;
			}
			return Mathf.Min(resolvedTier, system.Config.MaxTier);
		}

		private WeaponCraftSystem ResolveWeaponCraftSystem()
		{
			return MonoSingleton<WeaponCraftSystem>.Instance;
		}
	}
}
