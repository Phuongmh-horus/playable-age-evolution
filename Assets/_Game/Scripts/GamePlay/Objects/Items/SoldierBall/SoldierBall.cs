using System.Collections.Generic;
using GamePlay.AnimationSystems;
using GamePlay.Characters;
using GamePlay.Entities;
using Pools;
using TMPro;
using UnityEngine;

namespace GamePlay.Items
{
    public class SoldierBall : StatModifierItem<SoldierBallData>
    {
        [Header("Spawn Settings")]
        [SerializeField] private Transform slot;
        [SerializeField] private float soldierScale = 1.5f;
        [SerializeField] private float unitHorizontalSpace = 1.2f;

        [Header("Upgrade Settings")]
        [SerializeField] private GameObject upgradeShowObject;

        [Header("Health Settings")]
        [SerializeField] private TextMeshPro healthText;

        [Header("Model Settings")]
        [SerializeField] private SawRotate wheelRotate;
        public bool IsStopMove = true;

        private CharacterListDataSO _characterListData;
        private readonly List<CharacterUnit> _beltUnits = new List<CharacterUnit>();

        protected override void OnValidate()
        {
            base.OnValidate();

            if (Data != null)
            {
                Data.Type = StatType.Character;
            }

            if (_entityType == GamePlay.Entities.EntityType.None || _entityType == GamePlay.Entities.EntityType.FinishTower)
            {
                _entityType = GamePlay.Entities.EntityType.Obstacle;
            }
        }

        protected void OnDisable()
        {
            ClearBelts();
        }

        public override void Initialize()
        {
            if (_entityType == GamePlay.Entities.EntityType.None || _entityType == GamePlay.Entities.EntityType.FinishTower)
            {
                _entityType = GamePlay.Entities.EntityType.Obstacle;
            }

            ClearBelts();

            if (Data != null && Data.ChangeType == SoldierBallData.EChangeType.Increase)
            {
                if (upgradeShowObject != null)
                {
                    upgradeShowObject.SetActive(false);
                }

                var characterPrefab = GetCharacterUnitPrefab();
                if (characterPrefab != null)
                {
                    SpawnSoldier(characterPrefab);
                }
            }
            else if (Data != null && Data.ChangeType == SoldierBallData.EChangeType.Upgrade)
            {
                if (upgradeShowObject != null)
                {
                    upgradeShowObject.SetActive(true);
                }
            }

            base.Initialize();

            if (Pack.Healable != null)
            {
                UpdateHealthText(Pack.Healable.GetCurrentHealth());
            }

            SetRotate(false);
        }

        protected override void HandleWheelCollision()
        {
            // Match the source WaveDefense flow: SoldierBall is resolved by damage/health,
            // not by direct wheel overlap.
        }

        protected override void HandleHealthChange(int current, int max)
        {
            UpdateHealthText(current);

            if (current <= 0)
            {
                GameplayManager.Instance?.ChangeStatModifierData(Data);
                DespawnInterval();
                OnBreak();
            }
        }

        protected virtual void OnBreak()
        {
        }

        private CharacterUnit GetCharacterUnitPrefab()
        {
            if (_characterListData == null)
            {
                if (GameplayManager.Instance != null && GameplayManager.Instance.PlayableEra != null)
                {
                    _characterListData = GameplayManager.Instance.PlayableEra.CharacterList;
                }

                if (_characterListData == null && ConfigHolder.Instance != null)
                {
                    var eraConfig = ConfigHolder.Instance.GetCurrentEraConfig();
                    _characterListData = eraConfig != null ? eraConfig.CharacterList : null;
                }
            }

            if (_characterListData == null)
            {
#if UNITY_EDITOR
                Debug.LogError("Character list data is null");
#endif
                return null;
            }

            int level = Mathf.Max(1, Data != null ? Data.Level : 1);
            var characterData = _characterListData.GetCharacterByLevel(level);
            return characterData != null ? characterData.CharacterPrefab : null;
        }

        private void SpawnSoldier(CharacterUnit belt)
        {
            if (slot == null || belt == null || Data == null)
            {
                return;
            }

            Vector3 centerPos = slot.position;
            Vector3 rightDir = slot.right;
            Quaternion spawnRotation = Quaternion.Euler(0, 180, 0);

            int amount = Mathf.Max(0, Data.Value);
            float startX = -((amount - 1) * unitHorizontalSpace / 2f);

            for (int i = 0; i < amount; i++)
            {
                float xOffset = startX + i * unitHorizontalSpace;
                Vector3 pos = centerPos + rightDir * xOffset;

                CharacterUnit unit = belt.Spawn(pos, spawnRotation, slot);
                unit.Transform.localScale = new Vector3(soldierScale, soldierScale, soldierScale);
                unit.PlayAnimation(AnimationType.Idle);

                _beltUnits.Add(unit);
            }
        }

        private void ClearBelts()
        {
            int innerCount = _beltUnits.Count;
            for (int j = 0; j < innerCount; j++)
            {
                if (_beltUnits[j] != null)
                {
                    _beltUnits[j].Transform.parent = null;
                    _beltUnits[j].Transform.localScale = Vector3.one;
                    _beltUnits[j].Despawn();
                }
            }

            _beltUnits.Clear();
        }

        protected void UpdateHealthText(int health)
        {
            if (healthText == null) return;

            healthText.text = health > 0 ? health.ToString() : "";
        }

        private void SetRotate(bool isRotating)
        {
            wheelRotate?.SetRotating(isRotating);
        }

        protected override void DespawnInterval()
        {
            ClearBelts();

            base.DespawnInterval();
        }
    }
}
