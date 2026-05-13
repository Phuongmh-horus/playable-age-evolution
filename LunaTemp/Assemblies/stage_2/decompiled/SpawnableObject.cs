using System;
using System.Collections.Generic;
using GamePlay.Enemies;
using GamePlay.HealthSystems;
using GamePlay.Items;
using UnityEngine;

[Serializable]
public class SpawnableObject
{
	[Tooltip("Prefab của object")]
	public ItemUnit Prefab;

	[Tooltip("Vị trí spawn trên map (distance từ đầu map)")]
	public float PositionOnMap;

	[Tooltip("Offset vị trí (x, y, z)")]
	public Vector3 PositionOffset;

	[Tooltip("Rotation của object")]
	public Vector3 Rotation;

	[Tooltip("Scale của object")]
	public Vector3 Scale = Vector3.one;

	[Header("Property Overrides")]
	[Tooltip("Override properties của ItemUnit khi spawn")]
	[SerializeReference]
	public List<ItemUnitPropertyOverride> propertyOverrides = new List<ItemUnitPropertyOverride>();

	[Header("Health Override (Playable)")]
	[Tooltip("Fallback for Luna: override max HP without SerializeReference.")]
	public bool overrideMaxHp;

	public int maxHp = 10;

	public void ApplyPropertyOverrides(ItemUnit itemUnit)
	{
		if (propertyOverrides != null && itemUnit != null)
		{
			foreach (ItemUnitPropertyOverride propertyOverride in propertyOverrides)
			{
				propertyOverride?.ApplyOverrides(itemUnit);
			}
		}
		if (!(itemUnit != null) || !overrideMaxHp)
		{
			return;
		}
		HealthComponent health = itemUnit.GetComponentInChildren<HealthComponent>(true);
		if (health != null)
		{
			health.SetMaxHealth(maxHp);
			if (itemUnit is EnemyUnit enemyUnit)
			{
				enemyUnit.MarkHealthOverriddenFromContent();
			}
		}
	}
}
