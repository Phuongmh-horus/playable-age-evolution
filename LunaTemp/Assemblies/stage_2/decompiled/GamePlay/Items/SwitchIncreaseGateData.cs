using System;
using System.Collections.Generic;

namespace GamePlay.Items
{
	[Serializable]
	public class SwitchIncreaseGateData : StatModifierData
	{
		public List<SwitchIncreaseGateRewardConfig> RewardConfigs = new List<SwitchIncreaseGateRewardConfig>();
	}
}
