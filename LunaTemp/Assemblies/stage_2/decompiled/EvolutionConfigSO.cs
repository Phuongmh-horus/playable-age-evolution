using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EvolutionConfig", menuName = "Game Config/Evolution Config")]
public class EvolutionConfigSO : ScriptableObject
{
	[Serializable]
	public class EvolutionLevel
	{
		[Tooltip("Level number (starting from 1)")]
		public int Level;

		[Tooltip("Points required to reach this level")]
		public int PointsRequired;
	}

	[Serializable]
	public class LevelUpgrade
	{
		public int Level;

		public int Points;
	}

	[Header("Evolution Settings")]
	public List<EvolutionLevel> EvolutionLevels = new List<EvolutionLevel>();

	public List<LevelUpgrade> LevelUpgrades = new List<LevelUpgrade>();

	[Header("Statistics")]
	public int TotalPoints;

	public int TotalPointsRequired;

	private Dictionary<int, LevelUpgrade> _levelUpgradeCache;

	private bool _isLevelUpgradeCacheBuilt = false;

	private int _minLevelUpgrade;

	private int _maxLevelUpgrade;

	private Dictionary<int, EvolutionLevel> _evolutionLevelCache;

	private bool _isEvolutionLevelCacheBuilt = false;

	private void BuildLevelUpgradeCache()
	{
		if (_isLevelUpgradeCacheBuilt)
		{
			return;
		}
		_levelUpgradeCache = new Dictionary<int, LevelUpgrade>(LevelUpgrades.Count);
		_minLevelUpgrade = int.MaxValue;
		_maxLevelUpgrade = int.MinValue;
		foreach (LevelUpgrade upgrade in LevelUpgrades)
		{
			if (_levelUpgradeCache.TryAdd(upgrade.Level, upgrade))
			{
				if (upgrade.Level < _minLevelUpgrade)
				{
					_minLevelUpgrade = upgrade.Level;
				}
				if (upgrade.Level > _maxLevelUpgrade)
				{
					_maxLevelUpgrade = upgrade.Level;
				}
			}
			else
			{
				Debug.LogWarning($"Duplicate level {upgrade.Level} found in LevelUpgrades!");
			}
		}
		_isLevelUpgradeCacheBuilt = true;
	}

	private void BuildEvolutionLevelCache()
	{
		if (_isEvolutionLevelCacheBuilt)
		{
			return;
		}
		_evolutionLevelCache = new Dictionary<int, EvolutionLevel>(EvolutionLevels.Count);
		foreach (EvolutionLevel evolutionLevel in EvolutionLevels)
		{
			if (!_evolutionLevelCache.TryAdd(evolutionLevel.Level, evolutionLevel))
			{
				Debug.LogWarning($"Duplicate level {evolutionLevel.Level} found in EvolutionLevels!");
			}
		}
		_isEvolutionLevelCacheBuilt = true;
	}

	public LevelUpgrade GetLevelUpgradeByLevel(int level)
	{
		BuildLevelUpgradeCache();
		if (_levelUpgradeCache.TryGetValue(level, out var upgrade))
		{
			return upgrade;
		}
		Debug.LogWarning($"LevelUpgrade for level {level} not found!");
		return null;
	}

	public LevelUpgrade GetLevelUpgrade(int level)
	{
		if (LevelUpgrades == null || LevelUpgrades.Count == 0)
		{
			Debug.LogWarning("LevelUpgrades is empty!");
			return null;
		}
		BuildLevelUpgradeCache();
		int clampedLevel = Mathf.Clamp(level, _minLevelUpgrade, _maxLevelUpgrade);
		if (_levelUpgradeCache.TryGetValue(clampedLevel, out var upgrade))
		{
			return upgrade;
		}
		Debug.LogWarning($"LevelUpgrade for clamped level {clampedLevel} not found! Returning first upgrade.");
		return LevelUpgrades[0];
	}

	public EvolutionLevel GetEvolutionLevelByLevel(int level)
	{
		BuildEvolutionLevelCache();
		if (_evolutionLevelCache.TryGetValue(level, out var evolutionLevel))
		{
			return evolutionLevel;
		}
		Debug.LogWarning($"EvolutionLevel for level {level} not found!");
		return null;
	}

	public void ResetCache()
	{
		_isLevelUpgradeCacheBuilt = false;
		_levelUpgradeCache?.Clear();
		_isEvolutionLevelCacheBuilt = false;
		_evolutionLevelCache?.Clear();
	}

	private void OnValidate()
	{
		for (int j = 0; j < EvolutionLevels.Count; j++)
		{
			if (EvolutionLevels[j] != null)
			{
				EvolutionLevels[j].Level = j + 1;
			}
		}
		for (int i = 0; i < LevelUpgrades.Count; i++)
		{
			if (LevelUpgrades[i] != null)
			{
				LevelUpgrades[i].Level = i + 1;
			}
		}
		TotalPoints = 0;
		foreach (LevelUpgrade upgrade in LevelUpgrades)
		{
			if (upgrade != null)
			{
				TotalPoints += upgrade.Points;
			}
		}
		TotalPointsRequired = 0;
		foreach (EvolutionLevel evolutionLevel in EvolutionLevels)
		{
			if (evolutionLevel != null)
			{
				TotalPointsRequired += evolutionLevel.PointsRequired;
			}
		}
		ResetCache();
	}

	public int GetPointsRequiredForLevel(int level)
	{
		if (level <= 0)
		{
			return -1;
		}
		if (EvolutionLevels == null || EvolutionLevels.Count == 0)
		{
			return level * 10;
		}
		return GetEvolutionLevelByLevel(level)?.PointsRequired ?? (-1);
	}

	public bool CanNextLevel(int currentLevel, int currentPoints)
	{
		int requirePoint = GetPointsRequiredForLevel(currentLevel + 1);
		return currentPoints >= requirePoint;
	}

	public int GetMaxLevel()
	{
		if (EvolutionLevels == null || EvolutionLevels.Count == 0)
		{
			return 5;
		}
		return EvolutionLevels.Count;
	}
}
