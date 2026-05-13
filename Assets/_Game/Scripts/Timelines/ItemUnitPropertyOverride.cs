using System;
using UnityEngine;
using GamePlay.Items;

/// <summary>
/// Base class cho việc override properties của ItemUnit khi spawn
/// </summary>
[Serializable]
public abstract class ItemUnitPropertyOverride
{
    /// <summary>
    /// Apply các override lên ItemUnit instance
    /// </summary>
    public abstract void ApplyOverrides(ItemUnit itemUnit);
}
