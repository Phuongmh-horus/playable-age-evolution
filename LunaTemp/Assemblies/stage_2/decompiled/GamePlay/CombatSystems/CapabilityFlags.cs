using System;

namespace GamePlay.CombatSystems
{
	[Flags]
	public enum CapabilityFlags : uint
	{
		None = 0u,
		Move = 1u,
		Attack = 2u,
		Hit = 4u,
		Heal = 8u,
		Jump = 0x10u,
		Animator = 0x20u,
		Oscillate = 0x40u,
		Effector = 0x80u
	}
}
