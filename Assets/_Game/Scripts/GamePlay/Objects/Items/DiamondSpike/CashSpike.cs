using System;
using CardSystem.Application;
using UnityEngine;

public class CashSpike : DiamondSpike
{
    private Transform[] _fullSpawnPositions;

    private int GetActiveCashCount()
    {
        var reborn = CardSystem.BuffSystems.IngameBuffEffectSystem.GetCombatRebornUpgradeSnapshot();
        int count = ((reborn != null && reborn.MoneyStackCapacity > 0)
            ? Mathf.RoundToInt(reborn.MoneyStackCapacity)
            : 5) * 2; // Each "stack" corresponds to 2 pieces, so multiply by 2 for total pieces
        int maxAvailable = _fullSpawnPositions?.Length ?? (_diamondSpawnPositions?.Length ?? 0);
        return Mathf.Min(count, maxAvailable);
    }

    protected override int GetGemGainPerPiece()
    {
        var currentEra = ConfigHolder.Instance?.GetCurrentEraConfig();
        var incomeConfig = currentEra?.IncomeConfig;
        if (incomeConfig == null) return base.GetGemGainPerPiece();
        // Replace DataManager usage with a fixed level for playable ads
        int currentLevel = 1; 
        int total = incomeConfig.GetIncomePointsForLevel(currentLevel);
        // Each break releases 2 pieces visually; split the total so they sum back to the
        // full income value. Odd totals give the extra 1 to the first piece of the pair.
        // e.g. total=11 → piece 0: 6, piece 1: 5 → sum=11
        bool isFirstOfPair = (_diamondsReleased % 2) == 0;
        return isFirstOfPair ? (total + 1) / 2 : total / 2;
    }



    /// <summary>
    /// HP chia theo số BREAKS (= stacks / 2), mỗi break thả đúng 2 stacks cùng lúc.
    /// </summary>
    protected override int ComputeTargetReleasedCount(int current, int max, int totalDiamonds)
    {
        int numBreaks = Mathf.Max(1, totalDiamonds / 2);
        float healthPerBreak = (float)max / numBreaks;
        int breaksAlive = Mathf.CeilToInt(current / healthPerBreak);
        int breaksReleased = Mathf.Clamp(numBreaks - breaksAlive, 0, numBreaks);
        return Mathf.Clamp(breaksReleased * 2, 0, totalDiamonds);
    }

    protected override void OnStartGamePlayHandler()
    {
        ApplyRebornSpawnPositions();
        base.OnStartGamePlayHandler();
    }

    private void ApplyRebornSpawnPositions()
    {
        if (_fullSpawnPositions == null && _diamondSpawnPositions != null)
            _fullSpawnPositions = _diamondSpawnPositions;

        if (_fullSpawnPositions == null) return;

        foreach (var pos in _fullSpawnPositions)
            if (pos != null) pos.gameObject.SetActive(false);

        int count = GetActiveCashCount();
        _diamondSpawnPositions = new Transform[count];
        Array.Copy(_fullSpawnPositions, _diamondSpawnPositions, count);
    }

    public override void Initialize()
    {
        base.Initialize();
    }

    public override void OnSpawn()
    {
        base.OnSpawn();
    }
}
