using UnityEngine;

[CreateAssetMenu(fileName = "ItemConfig", menuName = "Game Config/Item/Item Config")]
public class ItemConfigSO : ScriptableObject
{
	[Header("Fire Rate")]
	public float MinFireRate;

	public float MaxFireRate;

	[Header("Fire Range")]
	public float MinFireRange;

	public float MaxFireRange;
}
