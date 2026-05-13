using System;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay.Items
{
	[Serializable]
	public class CapacityIncreaseFactoryData : StatModifierData
	{
		[Tooltip("Cấp độ hiện tại")]
		public int Level = 1;

		private int _currentUpgradeValue;

		private Dictionary<int, int> _cacheCharacterFactoryUpgrade;

		private Dictionary<int, int> GetUpgradeDict()
		{
			if (_cacheCharacterFactoryUpgrade != null && _cacheCharacterFactoryUpgrade.Count > 0)
			{
				return _cacheCharacterFactoryUpgrade;
			}
			_cacheCharacterFactoryUpgrade = new Dictionary<int, int>();
			EraDataSO era = null;
			if (MonoSingleton<ConfigHolder>.Instance != null)
			{
				era = MonoSingleton<ConfigHolder>.Instance.GetCurrentEraConfig();
				CharacterFactoryUpgradeDataSO upgradeConfig = ((era != null) ? era.CharacterFactoryUpgradeConfig : null);
				if (upgradeConfig != null && upgradeConfig.UpgradeDict != null && upgradeConfig.UpgradeDict.Count > 0)
				{
					_cacheCharacterFactoryUpgrade = upgradeConfig.UpgradeDict;
					return _cacheCharacterFactoryUpgrade;
				}
			}
			if (MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.PlayableEra != null)
			{
				era = MonoSingleton<GameplayManager>.Instance.PlayableEra;
				CharacterFactoryUpgradeDataSO upgradeConfig2 = era.CharacterFactoryUpgradeConfig;
				if (upgradeConfig2 != null && upgradeConfig2.UpgradeDict != null && upgradeConfig2.UpgradeDict.Count > 0)
				{
					_cacheCharacterFactoryUpgrade = upgradeConfig2.UpgradeDict;
					return _cacheCharacterFactoryUpgrade;
				}
			}
			if (era != null && era.CharacterList != null)
			{
				Dictionary<int, int> dictFromCharacters = BuildUpgradeDictFromCharacters(era.CharacterList);
				if (dictFromCharacters != null && dictFromCharacters.Count > 0)
				{
					_cacheCharacterFactoryUpgrade = dictFromCharacters;
					Debug.LogWarning("[CapacityIncreaseFactoryData] Upgrade config missing. Using Character damage-based thresholds.");
					return _cacheCharacterFactoryUpgrade;
				}
			}
			if (_cacheCharacterFactoryUpgrade == null || _cacheCharacterFactoryUpgrade.Count == 0)
			{
				_cacheCharacterFactoryUpgrade = new Dictionary<int, int>
				{
					{ 0, 0 },
					{ 1, 1 }
				};
				Debug.LogWarning("[CapacityIncreaseFactoryData] Upgrade config missing. Using minimal fallback {0:0,1:1}.");
			}
			return _cacheCharacterFactoryUpgrade;
		}

		public int GetMaxLevel()
		{
			GetUpgradeDict();
			if (_cacheCharacterFactoryUpgrade == null || _cacheCharacterFactoryUpgrade.Count == 0)
			{
				return 0;
			}
			int maxKey = 0;
			foreach (int key in _cacheCharacterFactoryUpgrade.Keys)
			{
				if (key > maxKey)
				{
					maxKey = key;
				}
			}
			return maxKey;
		}

		private Dictionary<int, int> BuildUpgradeDictFromCharacters(CharacterListDataSO list)
		{
			if (list == null || list.Characters == null || list.Characters.Count == 0)
			{
				return null;
			}
			Dictionary<int, int> dict = new Dictionary<int, int> { { 0, 0 } };
			for (int i = 0; i < list.Characters.Count; i++)
			{
				CharacterListDataSO.CharacterEntry data = list.Characters[i];
				int level = i + 1;
				int damage = (dict[level] = ((data == null) ? 1 : Mathf.Max(1, data.UnitDamage + data.WeaponDamage)));
			}
			return dict;
		}

		public override void AdjustValue(int amount)
		{
			GetUpgradeDict();
			if (Armor > 0)
			{
				Armor--;
			}
			else
			{
				if (_cacheCharacterFactoryUpgrade == null || _cacheCharacterFactoryUpgrade.Count == 0)
				{
					return;
				}
				if (Level < 1)
				{
					Level = 1;
				}
				int maxLevel = _cacheCharacterFactoryUpgrade.Count;
				if (Level >= maxLevel)
				{
					_currentUpgradeValue = 0;
					return;
				}
				_currentUpgradeValue += amount;
				while (true)
				{
					if (Level >= maxLevel)
					{
						_currentUpgradeValue = 0;
						break;
					}
					int reqExp = _cacheCharacterFactoryUpgrade.GetValueOrDefault(Level);
					if (_currentUpgradeValue < reqExp)
					{
						break;
					}
					_currentUpgradeValue -= reqExp;
					Level++;
				}
			}
		}

		public float GetUpgradeProgress()
		{
			GetUpgradeDict();
			if (_cacheCharacterFactoryUpgrade == null || _cacheCharacterFactoryUpgrade.Count == 0)
			{
				return 0f;
			}
			int maxLevel = _cacheCharacterFactoryUpgrade.Count;
			if (Level >= maxLevel)
			{
				return 1f;
			}
			int reqExp = _cacheCharacterFactoryUpgrade.GetValueOrDefault(Level);
			if (reqExp <= 0)
			{
				return 1f;
			}
			return (float)_currentUpgradeValue / (float)reqExp;
		}

		public override void ResetValue()
		{
			base.ResetValue();
			_currentUpgradeValue = 0;
			Level = 1;
		}
	}
}
