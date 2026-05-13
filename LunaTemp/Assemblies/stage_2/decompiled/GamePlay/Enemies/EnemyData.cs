using GamePlay.Weapons;

namespace GamePlay.Enemies
{
	public class EnemyData
	{
		public EnemyUnit Causer;

		public bool IsActive;

		public float Cooldown;

		public float NextAttackTime;

		public bool IsPreAttacking;

		public float FireActualTime;

		public WeaponUnit CurrentWeapon;

		public float ReloadDuration;

		public float WeaponRespawnTime;

		public bool HasWeapon => CurrentWeapon != null;
	}
}
