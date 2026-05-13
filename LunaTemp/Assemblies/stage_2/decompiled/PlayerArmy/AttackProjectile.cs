using System.Collections.Generic;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using UnityEngine;

namespace PlayerArmy
{
	[DisallowMultipleComponent]
	public class AttackProjectile : PoolEntity
	{
		[Header("Components")]
		[SerializeField]
		private List<MonoBehaviour> components = new List<MonoBehaviour>();

		[Header("Target")]
		[SerializeField]
		private AttackComponent.AttackTargetPreset attackTargetPreset = AttackComponent.AttackTargetPreset.PlayerProjectile;

		[HideInInspector]
		public CapabilityPack Pack;

		[HideInInspector]
		public CapabilityFlags ActiveFlags;

		protected override void Awake()
		{
			base.Awake();
			BuildCapabilityPack();
		}

		public void Launch(Vector3 startPoint, float groundY, Vector3 direction, float distance, float duration, float arcHeight, float rotationSpeed, int damage)
		{
			BuildCapabilityPack();
			if (Pack.Attacker is AttackComponent attackComponent)
			{
				attackComponent.SetTargetPreset(attackTargetPreset);
				attackComponent.Setup(damage);
			}
			if ((ActiveFlags & CapabilityFlags.Attack) != 0 && Pack.Attacker != null)
			{
				Pack.Attacker.Initialize();
			}
			if ((ActiveFlags & CapabilityFlags.Move) != 0 && Pack.Mover != null)
			{
				Pack.Mover.Initialize();
			}
			base.transform.position = startPoint;
			base.transform.rotation = ((direction.sqrMagnitude > 0.0001f) ? Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.z).normalized) : Quaternion.identity);
			EnemyProjectileSystem.RegisterProjectile(base.transform, startPoint, groundY, direction, distance, duration, arcHeight, rotationSpeed, Pack.Attacker, Pack.Mover);
		}

		public void DisposeProjectile()
		{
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
