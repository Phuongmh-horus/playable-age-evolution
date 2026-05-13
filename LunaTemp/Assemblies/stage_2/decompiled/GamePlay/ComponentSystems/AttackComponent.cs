using System;
using GamePlay.Entities;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public class AttackComponent : BaseComponent, IAttacker, IComponent
	{
		public enum AttackTargetPreset
		{
			Default,
			Character,
			Enemy,
			Wheel,
			PlayerProjectile
		}

		[Header("Attack Config (Active Check)")]
		[SerializeField]
		protected int damage = 1;

		[SerializeField]
		protected Vector2 size = Vector2.one;

		[Header("Target Config")]
		[Tooltip("Primary target. Character should use AttackTargetPreset for multiple targets.")]
		[SerializeField]
		protected EntityType attackTarget = EntityType.Enemy;

		[Tooltip("Use preset for common attack patterns")]
		[SerializeField]
		protected AttackTargetPreset targetPreset = AttackTargetPreset.Default;

		[Tooltip("Final mask (auto-calculated or manual). Shows combined targets.")]
		[SerializeField]
		protected uint targetMask;

		[Header("Debug")]
		[SerializeField]
		protected bool isCustomCaster;

		[SerializeField]
		protected Transform casterTransform;

		public Vector2 Size => size;

		public int Damage => damage;

		public uint TargetMask => targetMask;

		public Vector3 Position
		{
			get
			{
				if (isCustomCaster && casterTransform != null)
				{
					return casterTransform.position;
				}
				return base.CachePosition;
			}
		}

		public static string TargetMaskPropertyName => "targetMask";

		public event Action<IHitable> OnAttackComplete = delegate
		{
		};

		public override void Initialize()
		{
			base.Initialize();
			this.OnAttackComplete = delegate
			{
			};
			if (size.x >= 1f || size.y >= 1f)
			{
				size = new Vector2(0.5f, 0.6f);
			}
			targetMask = CalculateTargetMask();
			if (targetMask == 0)
			{
				Debug.LogWarning("[AttackComponent] " + base.gameObject.name + " has targetMask=0! Will not hit anything.");
			}
		}

		public void SetTargetPreset(AttackTargetPreset preset)
		{
			targetPreset = preset;
			targetMask = GetPresetMask(preset);
		}

		private uint CalculateTargetMask()
		{
			if (poolEntity == null)
			{
				poolEntity = GetComponentInParent<PoolEntity>();
			}
			if (targetPreset != 0)
			{
				return GetPresetMask(targetPreset);
			}
			if (attackTarget == EntityType.Enemy && base.EntityType == EntityType.Character)
			{
				return GetPresetMask(AttackTargetPreset.Character);
			}
			if (attackTarget == EntityType.None && base.EntityType != 0)
			{
				AttackTargetPreset preset = AttackTargetPreset.Default;
				if (base.EntityType == EntityType.Character)
				{
					preset = AttackTargetPreset.Character;
				}
				else if (base.EntityType == EntityType.Enemy)
				{
					preset = AttackTargetPreset.Enemy;
				}
				else if (base.EntityType == EntityType.Wheel)
				{
					preset = AttackTargetPreset.Wheel;
				}
				return GetPresetMask(preset);
			}
			if (attackTarget == EntityType.All)
			{
				return uint.MaxValue;
			}
			int targetVal = (int)attackTarget;
			if (targetVal <= 0 || targetVal >= 32)
			{
				return 0u;
			}
			return (uint)(1 << targetVal);
		}

		private uint GetPresetMask(AttackTargetPreset preset)
		{
			switch (preset)
			{
			case AttackTargetPreset.Character:
				return 264016u;
			case AttackTargetPreset.Enemy:
				return 6u;
			case AttackTargetPreset.Wheel:
				return 263000u;
			case AttackTargetPreset.PlayerProjectile:
				return 1378128u;
			default:
				return 0u;
			}
		}

		public void OnAttackSucceed(IHitable target)
		{
			this.OnAttackComplete?.Invoke(target);
		}

		public void Setup(int dam)
		{
			damage = dam;
		}
	}
}
