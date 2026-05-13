using GamePlay.Enemies;
using UnityEngine;

public class ConfigHolder : MonoSingleton<ConfigHolder>
{
	[Header("Gameplay Configs")]
	public CampaignConfigSO CampaignConfigSO;

	public GamePlayVariable GamePlayVariable;

	public EnemyVariable EnemyVariable;

	public ItemConfigSO ItemConfigSO;

	public EraDataSO GetCurrentEraConfig()
	{
		if (DataManager.PlayerData == null)
		{
			if (MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.PlayableEra != null)
			{
				return MonoSingleton<GameplayManager>.Instance.PlayableEra;
			}
			return null;
		}
		LevelSaveData playerData = DataManager.PlayerData.LevelSaveData;
		return (CampaignConfigSO != null) ? CampaignConfigSO.GetEraDataById(playerData.TimeLineId, playerData.EraId) : null;
	}

	public EvolutionConfigSO GetCurrentEvolutionConfig()
	{
		EraDataSO era = GetCurrentEraConfig();
		return (era != null) ? era.EvolutionConfig : null;
	}

	public ItemDataSO GetCurrentItemConfig()
	{
		EraDataSO era = GetCurrentEraConfig();
		return (era != null) ? era.ItemConfig : null;
	}

	public string GetEraName(int timelineId, int eraId)
	{
		if (CampaignConfigSO == null)
		{
			return string.Empty;
		}
		EraDataSO eraData = CampaignConfigSO.GetEraDataById(timelineId, eraId);
		return (eraData != null) ? eraData.EraName : string.Empty;
	}
}
