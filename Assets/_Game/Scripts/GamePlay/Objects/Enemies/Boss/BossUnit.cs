using System;
using DG.Tweening;
using GamePlay.AnimationSystems;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using UnityEngine;

namespace GamePlay.Enemies
{
    public class BossUnit : EnemyUnit
    {
        public static event Action<float> OnHealthChanged = delegate { };

        public static event Action OnWheelCollision = delegate { };

        [Header("Boss Settings")]
        [SerializeField] private float despawnDelayAfterWheelCollision = 2f;

        public override void Initialize()
        {
            if (_entityType == EntityType.None || _entityType == EntityType.Enemy)
            {
                _entityType = EntityType.Boss;
            }

            base.Initialize();

            // Disable fly text on boss per user request
            var flyText = GetComponentInChildren<HitTextFlyEffect>(true);
            if (flyText != null)
            {
                flyText.enabled = false;
            }

            if (_healthComponent != null)
            {
                _healthComponent.OnTakeDamaged -= HandleBossDamaged;
                _healthComponent.OnTakeDamaged += HandleBossDamaged;
            }
        }

        protected override void DespawnInterval()
        {
            if (_healthComponent != null)
            {
                _healthComponent.OnTakeDamaged -= HandleBossDamaged;
            }
            base.DespawnInterval();
        }

        private void HandleBossDamaged(int damage)
        {
            if (damage > 0)
            {
                // Play EffectType.Hit with a forward offset
                Vector3 hitPos = transform.position + transform.forward * 1.5f;
                Pack.Effector?.PlayEffect(EffectType.Hit, hitPos, transform.rotation);
            }
        }

        private void FixedUpdate()
        {
            if ((Pack.Healable?.IsDead ?? false) || _isAttacked) return;

            var army = GameplayManager.Instance?.ActiveArmy;
            if (army != null && army.Units.Count > 0)
            {
                float closestDist = float.MaxValue;
                GamePlay.Characters.CharacterUnit closestUnit = null;

                for (int i = 0; i < army.Units.Count; i++)
                {
                    var unit = army.Units[i];
                    if (unit != null && unit.IsActive && !(unit.Pack.Healable?.IsDead ?? false))
                    {
                        float dist = Vector3.Distance(transform.position, unit.transform.position);
                        if (dist < closestDist)
                        {
                            closestDist = dist;
                            closestUnit = unit;
                        }
                    }
                }

                if (closestUnit != null && closestDist < 1.0f)
                {
                    Pack.Mover?.OnMovementFinished();
                    HandlePlayerArmyMeleeContact(closestUnit.Pack.Attacker);
                }
            }
        }

        protected override void HandleWheelCollision()
        {
            if (_isAttacked) return;
            _isAttacked = true;

            PlayableWaveDefenseEntitySystem.Instance?.Unregister(this);

            PlayAnimation(AnimationType.Attack, waitForAction: waitAttackAnimation, onComplete: () =>
            {
                HandleKillHero();
                if (isHandleKillHero) return;

                OnWheelCollision?.Invoke();
                OnWheelCollision = delegate { };
            });

            DespawnAfterWheelCollision();
        }

        public override void HandlePlayerArmyMeleeContact(IAttacker armySource)
        {
            if (_isAttacked) return;
            _isAttacked = true;

            PlayableWaveDefenseEntitySystem.Instance?.Unregister(this);
            SoundManager.Instance?.PlayOneShot(AudioClipName.SFX_EnemyAttack);

            PlayAnimation(AnimationType.Attack, waitForAction: waitAttackAnimation, onComplete: () =>
            {
                HandleKillHero();
                if (isHandleKillHero) return;

                // [FIX] Deal damage directly if not using HandleKillHero
                if (armySource is IHitable hitableArmy)
                {
                    hitableArmy.OnHit(this);
                }
                else if (GameplayManager.Instance != null && GameplayManager.Instance.ActiveArmy != null)
                {
                    var army = GameplayManager.Instance.ActiveArmy;
                    if (army.Units.Count > 0)
                    {
                        army.Units[0].OnHit(this);
                    }
                }

                OnWheelCollision?.Invoke();
                OnWheelCollision = delegate { };
            });
            DespawnAfterWheelCollision();
        }

        protected override void HandleHealthChange(int current, int max)
        {
            OnHealthChanged?.Invoke(current);
            base.HandleHealthChange(current, max);
        }

        private void DespawnAfterWheelCollision()
        {
            if (despawnDelayAfterWheelCollision > 0f)
            {
                DOVirtual.DelayedCall(despawnDelayAfterWheelCollision, DespawnInterval, false)
                    .SetTarget(this);
                return;
            }

            DespawnInterval();
        }
    }
}
