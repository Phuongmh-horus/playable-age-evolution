using GamePlay.ComponentSystems;
using UnityEngine;

namespace GamePlay.Components
{
	public class OscillatorComponent : BaseComponent, IOscillator, IComponent
	{
		[Header("Oscillation Config")]
		[SerializeField]
		private float leftOffset = 2f;

		[SerializeField]
		private float rightOffset = 5f;

		public float LeftOffset => leftOffset;

		public float RightOffset => rightOffset;

		public void Setup(float leftOffs, float rightOffs)
		{
			leftOffset = leftOffs;
			rightOffset = rightOffs;
		}

		public new void Initialize()
		{
		}

		public new void Dispose()
		{
		}
	}
}
