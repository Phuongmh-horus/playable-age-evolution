using System;
using System.Collections.Generic;
using GamePlay.AnimationSystems;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using GamePlay.OscillationSystems;
using UnityEngine;

namespace GamePlay.Items
{
	public class ItemUnit : PoolEntity, IAttacker, IComponent, IHitable
	{
		[Header("Attack Settings")]
		[SerializeField]
		private int damage = 0;

		[SerializeField]
		private LayerMask targetMask = -1;

		[Tooltip("Kích thước dùng cho tính toán hit/overlap (nếu hệ thống cần).")]
		[SerializeField]
		private Vector2 size = Vector2.one;

		[Header("Collision Config (Strict Logic)")]
		[SerializeField]
		private ShapeType shapeType = ShapeType.Box;

		[SerializeField]
		protected Vector3 colliderOffsets = Vector3.zero;

		[SerializeField]
		protected Vector3 colliderSize = Vector3.one;

		[Header("Components References")]
		[SerializeField]
		private List<MonoBehaviour> _components = new List<MonoBehaviour>();

		[HideInInspector]
		public CapabilityPack Pack;

		[HideInInspector]
		public CapabilityFlags ActiveFlags;

		[Header("Offset Properties")]
		public float LeftOffset;

		public float RightOffset;

		[Header("Death Scale Effect")]
		[SerializeField]
		public DeathScaleEffect deathScaleEffect;

		[Header("Tutorial Element")]
		[SerializeField]
		protected GamePlayTutElement _tutElement;

		[Header("Runtime Fallbacks")]
		[SerializeField]
		private bool autoAddHitTextFlyEffectAtRuntime = true;

		private bool _initDataFirst;

		private int _lastHitFrame = -1;

		private IAttacker _lastAttacker;

		private HitTextFlyEffect _hitTextFlyEffect;

		public bool IsActive => base.isActiveAndEnabled;

		public new virtual EntityType EntityType => _entityType;

		public virtual Vector2 Size => size;

		public virtual int Damage => damage;

		public virtual uint TargetMask => (uint)targetMask.value;

		public virtual Vector3 Position => base.transform.position;

		public new Transform Transform => base.transform;

		public virtual bool IsEnabled => base.isActiveAndEnabled;

		public event Action<IHitable> OnAttackComplete;

		public event Action<IAttacker> OnHitComplete;

		public ColliderData GetColliderData()
		{
			Vector3 worldScale = base.transform.lossyScale;
			Quaternion rot = base.transform.rotation;
			Vector3 localHalfExtents = new Vector3(colliderSize.x * Mathf.Abs(worldScale.x) * 0.5f, colliderSize.y * Mathf.Abs(worldScale.y) * 0.5f, colliderSize.z * Mathf.Abs(worldScale.z) * 0.5f);
			Matrix4x4 i = Matrix4x4.Rotate(rot);
			Vector3 worldHalfExtents = new Vector3(Mathf.Abs(i.m00 * localHalfExtents.x) + Mathf.Abs(i.m01 * localHalfExtents.y) + Mathf.Abs(i.m02 * localHalfExtents.z), Mathf.Abs(i.m10 * localHalfExtents.x) + Mathf.Abs(i.m11 * localHalfExtents.y) + Mathf.Abs(i.m12 * localHalfExtents.z), Mathf.Abs(i.m20 * localHalfExtents.x) + Mathf.Abs(i.m21 * localHalfExtents.y) + Mathf.Abs(i.m22 * localHalfExtents.z));
			ColliderData result = default(ColliderData);
			result.Type = shapeType;
			result.Size = worldHalfExtents;
			result.Offset = ((shapeType == ShapeType.Box) ? colliderSize.z : colliderSize.x);
			result.CategoryBits = (uint)(1 << (int)EntityType);
			return result;
		}

		private void ConfigureCollider()
		{
		}

		public void OnHit(IAttacker source)
		{
			HandleHitComplete(source);
			this.OnHitComplete?.Invoke(source);
		}

		public virtual void Setup(int newDamage)
		{
			damage = newDamage;
		}

		public virtual void OnAttackSucceed(IHitable target)
		{
			this.OnAttackComplete?.Invoke(target);
		}

		public virtual void OnUpdate(float dt)
		{
		}

		public virtual void Dispose()
		{
		}

		protected virtual void InitComponent()
		{
			ConfigureCollider();
			if (_initDataFirst)
			{
				return;
			}
			Pack = default(CapabilityPack);
			ActiveFlags = CapabilityFlags.None;
			if (_components == null)
			{
				_components = new List<MonoBehaviour>();
			}
			for (int i = 0; i < _components.Count; i++)
			{
				MonoBehaviour mb = _components[i];
				if (!(mb == null) && mb is IComponent val)
				{
					if (val is IHitable hitable)
					{
						Pack.Hitable = hitable;
						ActiveFlags |= CapabilityFlags.Hit;
					}
					if (val is IHealable healable)
					{
						Pack.Healable = healable;
						ActiveFlags |= CapabilityFlags.Heal;
					}
					if (val is IAnimator animator)
					{
						Pack.Animator = animator;
						ActiveFlags |= CapabilityFlags.Animator;
					}
					if (val is IOscillator oscillator)
					{
						Pack.Oscillator = oscillator;
						ActiveFlags |= CapabilityFlags.Oscillate;
					}
					if (val is IEffector effector)
					{
						Pack.Effector = effector;
						ActiveFlags |= CapabilityFlags.Effector;
					}
				}
			}
			if (Pack.Hitable == null)
			{
				if ((object)this != null)
				{
					Pack.Hitable = this;
					ActiveFlags |= CapabilityFlags.Hit;
				}
			}
			_initDataFirst = true;
		}

		public virtual void Initialize()
		{
			InitComponent();
			if ((bool)_tutElement)
			{
				_tutElement.Initialize();
			}
			if ((ActiveFlags & CapabilityFlags.Hit) != 0 && Pack.Hitable != this)
			{
				Pack.Hitable.Initialize();
			}
			if ((ActiveFlags & CapabilityFlags.Heal) != 0)
			{
				Pack.Healable.Initialize();
			}
			if ((ActiveFlags & CapabilityFlags.Animator) != 0)
			{
				Pack.Animator.Initialize();
			}
			Pack.Oscillator?.Initialize();
			if ((ActiveFlags & CapabilityFlags.Effector) != 0)
			{
				Pack.Effector.Initialize();
			}
			bool hasItemOffsets = !Mathf.Approximately(LeftOffset, 0f) || !Mathf.Approximately(RightOffset, 0f);
			if ((ActiveFlags & CapabilityFlags.Oscillate) == 0 || Pack.Oscillator != null)
			{
			}
			if ((ActiveFlags & CapabilityFlags.Oscillate) != 0 && Pack.Oscillator != null && hasItemOffsets)
			{
				Pack.Oscillator.Setup(LeftOffset, RightOffset);
			}
			if ((ActiveFlags & CapabilityFlags.Oscillate) != 0 && Pack.Oscillator != null && (hasItemOffsets || !Mathf.Approximately(Pack.Oscillator.LeftOffset, 0f) || !Mathf.Approximately(Pack.Oscillator.RightOffset, 0f)))
			{
				OscillationSystem.Register(Transform, Pack, ActiveFlags);
			}
			if ((ActiveFlags & CapabilityFlags.Hit) != 0 && Pack.Hitable != null)
			{
				ColliderData colData = Pack.Hitable.GetColliderData();
				bool isHitComponent = Pack.Hitable is HitComponent;
				CollisionSystem.Register(Pack.Hitable, base.transform);
			}
			RegisterEvents(true);
			WarmupHitTextRuntimeCache();
		}

		protected void RegisterEvents(bool register)
		{
			if (register)
			{
				if (Pack.Hitable != null)
				{
					Pack.Hitable.OnHitComplete += HandleHitComplete;
				}
				if (Pack.Healable != null)
				{
					Pack.Healable.OnHealthChange += HandleHealthChange;
				}
			}
			else
			{
				if (Pack.Hitable != null)
				{
					Pack.Hitable.OnHitComplete -= HandleHitComplete;
				}
				if (Pack.Healable != null)
				{
					Pack.Healable.OnHealthChange -= HandleHealthChange;
				}
			}
		}

		protected virtual void HandleHitComplete(IAttacker source)
		{
			if (source != null && (_lastHitFrame != Time.frameCount || _lastAttacker != source))
			{
				_lastHitFrame = Time.frameCount;
				_lastAttacker = source;
				if ((ActiveFlags & CapabilityFlags.Effector) != 0)
				{
					Pack.Effector.PlayEffect(EffectType.Hit);
				}
				if (source.EntityType == EntityType.Wheel)
				{
					HandleWheelCollision();
				}
				else
				{
					HandleNonWheelCollision(source);
				}
			}
		}

		protected virtual void HandleHealthChange(int current, int max)
		{
			if (current <= 0)
			{
				DespawnInterval();
			}
		}

		protected virtual void HandleWheelCollision()
		{
			DespawnInterval();
		}

		protected virtual void HandleNonWheelCollision(IAttacker source)
		{
			HitTextFlyEffect hitText = GetHitTextFlyEffect();
			if (source != null && hitText != null)
			{
				hitText.OnHit(Mathf.Max(1, source.Damage));
			}
			Pack.Healable?.TakeDamage(source);
		}

		protected virtual void DespawnInterval()
		{
			RegisterEvents(false);
			if ((ActiveFlags & CapabilityFlags.Oscillate) != 0 && Pack.Oscillator != null && (!Mathf.Approximately(Pack.Oscillator.LeftOffset, 0f) || !Mathf.Approximately(Pack.Oscillator.RightOffset, 0f) || !Mathf.Approximately(LeftOffset, 0f) || !Mathf.Approximately(RightOffset, 0f)))
			{
				OscillationSystem.Unregister(Pack.Oscillator);
			}
			if ((ActiveFlags & CapabilityFlags.Hit) != 0 && Pack.Hitable != null)
			{
				CollisionSystem.Unregister(Pack.Hitable);
			}
			if ((ActiveFlags & CapabilityFlags.Hit) != 0)
			{
				Pack.Hitable.Dispose();
			}
			if ((ActiveFlags & CapabilityFlags.Heal) != 0)
			{
				Pack.Healable.Dispose();
			}
			if ((ActiveFlags & CapabilityFlags.Animator) != 0)
			{
				Pack.Animator.Dispose();
			}
			if ((ActiveFlags & CapabilityFlags.Oscillate) != 0)
			{
				Pack.Oscillator.Dispose();
			}
			if ((ActiveFlags & CapabilityFlags.Effector) != 0)
			{
				Pack.Effector.Dispose();
			}
			if (deathScaleEffect != null)
			{
				deathScaleEffect.PlayDeathEffect(base.Despawn);
			}
			else
			{
				Despawn();
			}
		}

		private HitTextFlyEffect GetHitTextFlyEffect()
		{
			if (_hitTextFlyEffect != null)
			{
				return _hitTextFlyEffect;
			}
			_hitTextFlyEffect = GetComponentInChildren<HitTextFlyEffect>(true);
			if (_hitTextFlyEffect == null && autoAddHitTextFlyEffectAtRuntime && Application.isPlaying)
			{
				_hitTextFlyEffect = base.gameObject.AddComponent<HitTextFlyEffect>();
			}
			return _hitTextFlyEffect;
		}

		private void WarmupHitTextRuntimeCache()
		{
			HitTextFlyEffect hitText = GetComponentInChildren<HitTextFlyEffect>(true);
			if (!(hitText == null))
			{
				_hitTextFlyEffect = hitText;
				hitText.WarmupRuntimeCaches();
			}
		}
	}
}
