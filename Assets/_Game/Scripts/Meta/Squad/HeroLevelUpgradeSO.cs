using System;
using UnityEngine;
using CardSystem.Data;

namespace GamePlay.Meta.Squad
{
    /// <summary>
    /// Loại nâng cấp khi hero đạt một mức level nhất định.
    /// </summary>
    public enum HeroLevelUpgradeType
    {
        /// <summary>Tăng % giá trị chính (ValuePercent / ChancePercent) của buff được chỉ định.</summary>
        IncreaseBuff_ValuePercent = 0,

        /// <summary>Tăng % ChancePercent của buff được chỉ định (dùng cho passive chance).</summary>
        IncreaseBuff_ChancePercent = 1,

        /// <summary>Giảm ShotThreshold trong SamuraiConfig của buff được chỉ định.</summary>
        DecreaseSamurai_ShotThreshold = 2,

        /// <summary>Tăng % SecondaryPercent của buff được chỉ định (dùng cho Lucky tier 3 rate).</summary>
        IncreaseBuff_SecondaryPercent = 3,

        /// <summary>Ghi đè toàn bộ tiers trong MulticastConfig của LuckyConfig thuộc buff được chỉ định.</summary>
        OverrideLucky_MulticastTiers = 4,

        /// <summary>Giảm SpinInterval (chu kỳ xoay passive) trong AxeConfig của buff được chỉ định.</summary>
        DecreaseAxeTempest_SpinInterval = 5,
    }

    /// <summary>
    /// Định nghĩa một nâng cấp đặc biệt khi hero đạt level <see cref="TriggerLevel"/>.
    /// Mỗi hero có danh sách riêng, khai báo trong <see cref="HeroSkillSetSO"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "HeroLevelUpgrade", menuName = "AgeBreakers/Hero System/HeroLevelUpgradeSO", order = 5)]
    public class HeroLevelUpgradeSO : ScriptableObject
    {
        public string NameI2Key;
        [Header("Trigger")]
        [Tooltip("Level hero cần đạt để kích hoạt nâng cấp này")]
        public int TriggerLevel;

        [Header("Effect")]
        public HeroLevelUpgradeType Type;

        [Tooltip("Giá trị thay đổi — đơn vị tuỳ Type (%, số nguyên, ...)")]
        public float Value;

        [Header("Target Buff")]
        [Tooltip("Buff bị ảnh hưởng. Để null nếu Type không cần target cụ thể.")]
        public BuffDefinition TargetBuff;

        [Header("Multicast (GDD §4.1)")]
        public MulticastConfig Multicast = new MulticastConfig();

        [Header("Upgrades Description")]
        public string DescriptionI2Key;

#if UNITY_EDITOR
        [Header("Notes")]
        [TextArea(2, 4)]
        public string Notes;
#endif
    }
}
