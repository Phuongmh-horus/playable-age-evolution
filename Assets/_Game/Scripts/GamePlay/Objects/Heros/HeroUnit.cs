using System;
using System.Collections.Generic;
using GamePlay.Characters;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Effects;
using Pools;
using UnityEngine;
using UnityEngine.Serialization;
using CharacterInfo = GamePlay.Characters.CharacterInfo;

namespace GamePlay.Heros
{
    public class HeroUnit : CharacterUnit
    {
        [Header("Weapons Settings")]
        [SerializeField] protected bool hasWeaponVfx;
        [SerializeField] protected VisualEffect weaponVfxPrefab;


        #region SETUPS

        protected override CharacterInfo GetCharacterInfo(int id, int level)
        {
            var eraConfig = ConfigHolder.Instance.GetCurrentEraConfig();
            if (!eraConfig)
            {
                Debug.LogWarning("$CharacterUnit: eraConfig is null");
                return null;
            }

            var heroList = eraConfig.HeroList;
            if (!heroList)
            {
                Debug.LogWarning($"CharacterUnit: levelConfig is null on {gameObject.name}");
                return null;
            }

            var heroTuple = heroList.GetHeroTupleById(id);
            var heroUpgrade = heroTuple.GetHeroUpgradeInfoByLevel(level);

            // Lấy info cho level hiện tại
            if (heroUpgrade != null)
            {
                return new CharacterInfo
                {
                    Id = id,
                    Level = level,
                    Damage = heroUpgrade.StatOverride.Damage,
                    Weapon = heroTuple.HeroData.WeaponPrefab,
                    Shield = null,
                };
            }

#if UNITY_EDITOR
            Debug.LogError($"HeroUnit: levelConfig is null on {gameObject.name}");
#endif

            return null;
        }

        #endregion

        protected override int ApplyBuffToDamage(int baseDamage)
        {
            return CardSystem.Application.CardBuffApplier.ApplyHeroDamageBuff(baseDamage);
        }

        public void PlayWeaponVfx()
        {
            if (!hasWeaponVfx || weaponVfxPrefab == null) return;

            VisualEffect weaponVfxIns = weaponVfxPrefab.Spawn(parent:weaponHolder, localPosition:Vector3.zero, localRotation:Quaternion.Euler(0, 0, 300));
            weaponVfxIns.Transform.parent = null;
            weaponVfxIns.Transform.localScale = Vector3.one;
        }

    }
}
