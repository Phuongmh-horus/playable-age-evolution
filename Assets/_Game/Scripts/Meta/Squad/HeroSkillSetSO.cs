using System.Collections.Generic;
using UnityEngine;
using CardSystem.Data;

namespace GamePlay.Meta.Squad
{
    [CreateAssetMenu(menuName = "AgeBreakers/Hero System/HeroSkillSetSO", fileName = "HeroSkillSetSO")]
    public class HeroSkillSetSO : ScriptableObject
    {
        [SerializeField] private int heroId;

        [Header("Passive Skill")]
        [SerializeField] private BuffDefinition passiveSkill;

        [Header("Active Skills (Uncommon / Rare / Epic / Legendary x2 / Mythic)")]
        [SerializeField] private List<BuffDefinition> skillBuffs = new List<BuffDefinition>();

        [Header("Level Upgrades")]
        [Tooltip("Danh sách nâng cấp đặc biệt theo level (Lv5/10/15/20/25/30). Mỗi entry là 1 HeroLevelUpgradeSO.")]
        [SerializeField] private List<HeroLevelUpgradeSO> levelUpgrades = new List<HeroLevelUpgradeSO>();

        public int HeroId => heroId;
        public BuffDefinition PassiveSkill => passiveSkill;
        public IReadOnlyList<BuffDefinition> SkillBuffs => skillBuffs;

        /// <summary>Trả về skill cuối trong danh sách (Mythic slot), hoặc null nếu không có.</summary>
        public BuffDefinition GetMythicSkill()
        {
            if (skillBuffs == null || skillBuffs.Count == 0) return null;
            return skillBuffs[skillBuffs.Count - 1];
        }

        /// <summary>Trả về danh sách tất cả level upgrades của hero này.</summary>
        public IReadOnlyList<HeroLevelUpgradeSO> LevelUpgrades => levelUpgrades;

        /// <summary>Trả về upgrade tại đúng triggerLevel, hoặc null nếu không có.</summary>
        public HeroLevelUpgradeSO GetLevelUpgrade(int level)
        {
            for (int i = 0; i < levelUpgrades.Count; i++)
            {
                if (levelUpgrades[i] != null && levelUpgrades[i].TriggerLevel == level)
                    return levelUpgrades[i];
            }
            return null;
        }
    }
}
