using System;

namespace GamePlay.ComponentSystems
{
	public interface IJumper : IComponent
	{
		uint TargetMask { get; }

		event Action<IHitable> OnJumperComplete;

		void OnJumpSucceed(IHitable target);
	}
}
