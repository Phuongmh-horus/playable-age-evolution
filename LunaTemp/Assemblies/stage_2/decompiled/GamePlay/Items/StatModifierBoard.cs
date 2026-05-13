namespace GamePlay.Items
{
	public class StatModifierBoard : StatModifierItem<StatModifierBoardData>
	{
		protected override void HandleWheelCollision()
		{
			MonoSingleton<GameplayManager>.Instance.ChangeStatModifierData(Data);
		}
	}
}
