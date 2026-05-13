using System;

namespace GamePlay.ComponentSystems
{
	public interface IHealable : IComponent
	{
		bool IsDead { get; }

		event Action<int, int> OnHealthChange;

		void TakeDamage(IAttacker source);

		int GetCurrentHealth();

		int GetMaxHealth();
	}
}
