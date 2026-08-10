using System.Collections.Generic;
using GamePlay.AnimationSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Weapons;
using Pools;
using UnityEngine;

namespace GamePlay.Enemies
{
    // Lightweight runtime state per enemy.
    public class EnemyData
    {
        public EnemyUnit Causer;
        public bool IsActive;
    }

    public class EnemyManager : MonoSingleton<EnemyManager>
    {
        private readonly List<EnemyData> _enemies = new List<EnemyData>(64);
        public int EnemyCount => _enemies.Count;

        private EnemyData _currentEnemy;
        private bool _isGameplayPaused;
        private readonly List<AttackComponent> _attackComponentsBuffer = new List<AttackComponent>(8);

        protected override void Awake()
        {
            base.Awake();
            enabled = false;
        }

        public void RegisterEnemy(EnemyUnit causer)
        {
            if (causer == null) return;

            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i] == null || _enemies[i].Causer != causer) continue;
                _enemies[i].IsActive = true;
                return;
            }

            var data = new EnemyData
            {
                Causer = causer,
                IsActive = true
            };

            _enemies.Add(data);
            if (!enabled) enabled = true;
        }

        public void UnregisterEnemy(EnemyUnit causer)
        {
            for (int i = 0; i < _enemies.Count; i++)
            {
                var enemy = _enemies[i];
                if (enemy == null || enemy.Causer != causer) continue;

                enemy.IsActive = false;
                break;
            }

            CompactInactiveEnemies();
        }

        public void SetAllEnemiesIdle()
        {
            if (_enemies == null || _enemies.Count == 0) return;

            for (int i = 0; i < _enemies.Count; i++)
            {
                var enemyData = _enemies[i];
                if (enemyData == null || !enemyData.IsActive) continue;

                var enemy = enemyData.Causer;
                if (enemy == null || !enemy.isActiveAndEnabled) continue;

                enemy.PlayAnimation(AnimationType.Idle);
            }
        }

        private void Update()
        {
            if (!GameplayManager.IsGameStarted)
            {
                if (!_isGameplayPaused)
                {
                    _isGameplayPaused = true;
                }
                return;
            }

            if (_isGameplayPaused)
            {
                _isGameplayPaused = false;

                // When transitioning from paused (pre-game) to active,
                // switch all enemies from Idle to Move animation
                for (int i = 0; i < _enemies.Count; i++)
                {
                    var e = _enemies[i];
                    if (e != null && e.IsActive && e.Causer != null)
                    {
                        e.Causer.PlayAnimation(AnimationType.Move);
                    }
                }
            }

            int count = _enemies.Count;
            if (count == 0) return;

            bool needsCompact = false;

            for (int i = 0; i < count; i++)
            {
                _currentEnemy = _enemies[i];

                if (_currentEnemy == null || !_currentEnemy.IsActive)
                {
                    needsCompact = true;
                    continue;
                }

                if (_currentEnemy.Causer == null)
                {
                    _currentEnemy.IsActive = false;
                    needsCompact = true;
                    continue;
                }
            }

            if (needsCompact)
            {
                CompactInactiveEnemies();
            }

            if (_enemies.Count == 0)
            {
                enabled = false;
            }
        }

        public void UnregisterAllEnemies()
        {
            for (int i = 0; i < _enemies.Count; i++)
            {
                var enemy = _enemies[i];
                if (enemy == null) continue;
                enemy.IsActive = false;
            }

            _enemies.Clear();
            enabled = false;
        }

        private void CompactInactiveEnemies()
        {
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                var enemy = _enemies[i];
                if (enemy != null && enemy.IsActive && enemy.Causer != null) continue;

                _enemies.RemoveAt(i);
            }
        }
    }
}
