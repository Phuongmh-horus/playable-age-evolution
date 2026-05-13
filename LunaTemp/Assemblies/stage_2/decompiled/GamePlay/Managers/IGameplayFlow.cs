namespace GamePlay.Managers
{
	public interface IGameplayFlow
	{
		bool IsGameStarted { get; }

		void OnCashTowerDestroyed();
	}
}
