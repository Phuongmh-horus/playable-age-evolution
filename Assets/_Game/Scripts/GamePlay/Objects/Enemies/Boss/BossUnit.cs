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

            PlayAnimation(AnimationType.Attack, waitForAction: waitAttackAnimation, onComplete: () =>
            {
                HandleKillHero();
                if (isHandleKillHero) return;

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
