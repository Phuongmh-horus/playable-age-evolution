using System.Collections.Generic;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using UnityEngine;

namespace GamePlay.Weapons
{
	public class WeaponUnit : PoolEntity
	{
		[Header("Components References (MonoBehaviours implementing IComponent)")]
		[SerializeField]
		private List<MonoBehaviour> components = new List<MonoBehaviour>();

		[SerializeField]
		private Transform childrenRoot;

		[Header("childrenRoot Transform Cache")]
		[SerializeField]
		private Vector3 renderPosition;

		[SerializeField]
		private Vector3 renderEulerAngle;

		[HideInInspector]
		public CapabilityPack Pack;

		[HideInInspector]
		public CapabilityFlags ActiveFlags;

		protected override void Awake()
		{
			base.Awake();
			BuildCapabilityPack();
		}

		public void Initialize()
		{
			if (Pack.Mover == null || Pack.Attacker == null)
			{
				BuildCapabilityPack();
			}
			if ((ActiveFlags & CapabilityFlags.Move) != 0 && Pack.Mover != null)
			{
				Pack.Mover.Initialize();
			}
			if ((ActiveFlags & CapabilityFlags.Attack) != 0 && Pack.Attacker != null)
			{
				Pack.Attacker.Initialize();
				if (Pack.Attacker is AttackComponent attackComp)
				{
					attackComp.SetTargetPreset(AttackComponent.AttackTargetPreset.Enemy);
				}
			}
			RegisterEvents(true);
		}

		[ContextMenu("Cache childrenRoot location")]
		public void CacheChildrenRootTransform()
		{
			if (!(childrenRoot == null))
			{
				renderPosition = childrenRoot.localPosition;
				renderEulerAngle = childrenRoot.localEulerAngles;
			}
		}

		public void SetFly()
		{
			if (!(childrenRoot == null))
			{
				childrenRoot.localPosition = renderPosition;
				childrenRoot.localRotation = Quaternion.Euler(renderEulerAngle);
			}
		}

		[ContextMenu("Set Default")]
		public void SetDefault()
		{
			if (!(childrenRoot == null))
			{
				childrenRoot.localPosition = Vector3.zero;
				childrenRoot.localRotation = Quaternion.identity;
			}
		}

		public bool Launch(Vector3 startPoint, Vector3 direction, float distance, float duration, float arcHeight, float rotationSpeed, int damage, EnemyProjectileSystem.ProjectileSpinAxis spinAxis = EnemyProjectileSystem.ProjectileSpinAxis.X, EnemyProjectileSystem.ProjectileMotionMode motionMode = EnemyProjectileSystem.ProjectileMotionMode.Arc)
		{
			Initialize();
			if (Pack.Attacker == null)
			{
				return false;
			}
			Pack.Attacker.Setup(damage);
			if (Pack.Attacker is AttackComponent attackComp)
			{
				attackComp.SetTargetPreset(AttackComponent.AttackTargetPreset.PlayerProjectile);
			}
			Vector3 launchDirection = direction;
			if (motionMode == EnemyProjectileSystem.ProjectileMotionMode.Arc)
			{
				launchDirection.y = 0f;
			}
			if (launchDirection.sqrMagnitude < 0.0001f)
			{
				launchDirection = Vector3.forward;
			}
			launchDirection.Normalize();
			base.transform.SetPositionAndRotation(startPoint, Quaternion.LookRotation(launchDirection));
			EnemyProjectileSystem.RegisterProjectile(base.transform, startPoint, startPoint.y, launchDirection, Mathf.Max(0.1f, distance), Mathf.Max(0.01f, duration), Mathf.Max(0f, arcHeight), rotationSpeed, Pack.Attacker, Pack.Mover, spinAxis, motionMode);
			return true;
		}

		public void Dispose()
		{
			DespawnInterval();
		}

		private void RegisterEvents(bool register)
		{
			if (register)
			{
				if (Pack.Mover != null)
				{
					Pack.Mover.OnMovementComplete += HandleMoveComplete;
				}
				if (Pack.Attacker != null)
				{
					Pack.Attacker.OnAttackComplete += HandleAttackComplete;
				}
			}
			else
			{
				if (Pack.Mover != null)
				{
					Pack.Mover.OnMovementComplete -= HandleMoveComplete;
				}
				if (Pack.Attacker != null)
				{
					Pack.Attacker.OnAttackComplete -= HandleAttackComplete;
				}
			}
		}

		private void HandleMoveComplete()
		{
			DespawnInterval();
		}

		private void HandleAttackComplete(IHitable target)
		{
			DespawnInterval();
		}

		private void DespawnInterval()
		{
			if ((ActiveFlags & CapabilityFlags.Move) != 0 && Pack.Mover != null)
			{
				Pack.Mover.Dispose();
			}
			if ((ActiveFlags & CapabilityFlags.Attack) != 0 && Pack.Attacker != null)
			{
				Pack.Attacker.Dispose();
			}
			RegisterEvents(false);
			Despawn();
		}

		private void BuildCapabilityPack()
		{
			Pack = default(CapabilityPack);
			ActiveFlags = CapabilityFlags.None;
			if (components == null)
			{
				components = new List<MonoBehaviour>();
			}
			bool hasValid = false;
			for (int i = 0; i < components.Count; i++)
			{
				if (components[i] != null)
				{
					hasValid = true;
					break;
				}
			}
			if (!hasValid)
			{
				components.Clear();
				MonoBehaviour[] monos = GetComponentsInChildren<MonoBehaviour>(true);
				foreach (MonoBehaviour mb3 in monos)
				{
					if (!(mb3 == null) && !(mb3 == this) && mb3 is IComponent)
					{
						components.Add(mb3);
					}
				}
			}
			for (int l = 0; l < components.Count; l++)
			{
				MonoBehaviour mb = components[l];
				if (!(mb == null))
				{
					if (mb is IMover mover)
					{
						Pack.Mover = mover;
						ActiveFlags |= CapabilityFlags.Move;
					}
					if (mb is IAttacker attacker)
					{
						Pack.Attacker = attacker;
						ActiveFlags |= CapabilityFlags.Attack;
					}
				}
			}
			if (Pack.Attacker != null && Pack.Mover != null)
			{
				return;
			}
			MonoBehaviour[] monos2 = GetComponentsInChildren<MonoBehaviour>(true);
			foreach (MonoBehaviour mb2 in monos2)
			{
				if (!(mb2 == null) && !(mb2 == this))
				{
					if (Pack.Attacker == null && mb2 is IAttacker attacker2)
					{
						Pack.Attacker = attacker2;
						ActiveFlags |= CapabilityFlags.Attack;
					}
					if (Pack.Mover == null && mb2 is IMover mover2)
					{
						Pack.Mover = mover2;
						ActiveFlags |= CapabilityFlags.Move;
					}
					if (Pack.Attacker != null && Pack.Mover != null)
					{
						break;
					}
				}
			}
		}
	}
}
