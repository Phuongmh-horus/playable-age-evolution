using GamePlay.AnimationSystems;
using GamePlay.ComponentSystems;

namespace GamePlay.CombatSystems
{
	public struct CapabilityPack
	{
		public IAnimator Animator;

		public IMover Mover;

		public IAttacker Attacker;

		public IJumper Jumper;

		public IHitable Hitable;

		public IHealable Healable;

		public IOscillator Oscillator;

		public IEffector Effector;
	}
}
