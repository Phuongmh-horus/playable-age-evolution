using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public interface IComponent
	{
		Transform Transform { get; }

		void Initialize();

		void Dispose();
	}
}
