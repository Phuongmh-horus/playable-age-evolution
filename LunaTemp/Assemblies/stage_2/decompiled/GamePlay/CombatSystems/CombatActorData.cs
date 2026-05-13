using UnityEngine;

namespace GamePlay.CombatSystems
{
	public struct CombatActorData
	{
		public CapabilityFlags Flags;

		public Vector3 StartPosition;

		public Vector3 Direction;

		public float Speed;

		public float StartTime;

		public float Duration;

		public Vector2 Size;

		public int Damage;

		public uint TargetMaskBits;
	}
}
