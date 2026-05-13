using GamePlay.ComponentSystems;
using GamePlay.Items;

public class FinishRaceTrigger : ItemUnit
{
	protected override void HandleHitComplete(IAttacker source)
	{
	}

	protected override void HandleWheelCollision()
	{
		RegisterEvents(false);
		MonoSingleton<GameplayManager>.Instance.BeginFinishRace();
	}
}
