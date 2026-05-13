using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public struct ColliderData
	{
		public ShapeType Type;

		public Vector3 Size;

		public float Offset;

		public uint CategoryBits;
	}
}
