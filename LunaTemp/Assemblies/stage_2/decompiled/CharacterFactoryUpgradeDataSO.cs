using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterFactoryUpgradeConfig", menuName = "Game Config/Character Factory Upgrade Data")]
public class CharacterFactoryUpgradeDataSO : ScriptableObject
{
	[Serializable]
	public struct UpgradeConfig
	{
		public int Level;

		public int Value;

		public int RequiredExp;

		public UpgradeConfig(int level, int value)
		{
			Level = level;
			Value = value;
			RequiredExp = value;
		}
	}

	[Tooltip("Index của List chính là Level. Giá trị là RequiredExp để đạt level đó.")]
	[SerializeField]
	private List<int> upgradeValues;

	private List<UpgradeConfig> _upgradeConfigsCache;

	private Dictionary<int, int> _upgradeDict;

	public IReadOnlyList<UpgradeConfig> UpgradeConfigs
	{
		get
		{
			if (_upgradeConfigsCache == null)
			{
				_upgradeConfigsCache = BuildUpgradeConfigs();
			}
			return _upgradeConfigsCache;
		}
	}

	public Dictionary<int, int> UpgradeDict
	{
		get
		{
			if (_upgradeDict == null)
			{
				BuildDictionary();
			}
			return _upgradeDict;
		}
	}

	private List<UpgradeConfig> BuildUpgradeConfigs()
	{
		List<UpgradeConfig> list = new List<UpgradeConfig>();
		if (upgradeValues == null)
		{
			return list;
		}
		for (int i = 0; i < upgradeValues.Count; i++)
		{
			list.Add(new UpgradeConfig(i, upgradeValues[i]));
		}
		return list;
	}

	private void BuildDictionary()
	{
		_upgradeDict = new Dictionary<int, int>();
		if (upgradeValues != null)
		{
			for (int i = 0; i < upgradeValues.Count; i++)
			{
				_upgradeDict[i] = upgradeValues[i];
			}
		}
	}

	public int GetValueAtLevel(int level)
	{
		if (upgradeValues == null || level < 0 || level >= upgradeValues.Count)
		{
			return -1;
		}
		return upgradeValues[level];
	}
}
