using UnityEngine;

namespace GamePlay.ComponentSystems
{
	[CreateAssetMenu(fileName = "AttackVariable", menuName = "GameVariables/Components/AttackVariable")]
	public class AttackVariable : ScriptableObject
	{
		public float ThrowDistance = 18f;

		public float AttackCooldown = 2f;

		public float ThrowDuration = 1.2f;

		public float ArcHeight = 3f;

		public float OffsetY = 0.5f;

		public float RotationSpeed = 5f;

		public float AnimDelaySeconds = 0.3f;

		public float WeaponReloadDelay = 1f;
	}
}
