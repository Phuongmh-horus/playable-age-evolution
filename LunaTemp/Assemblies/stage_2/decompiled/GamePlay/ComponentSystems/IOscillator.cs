namespace GamePlay.ComponentSystems
{
	public interface IOscillator : IComponent
	{
		float LeftOffset { get; }

		float RightOffset { get; }

		void Setup(float leftOffset, float rightOffset);
	}
}
