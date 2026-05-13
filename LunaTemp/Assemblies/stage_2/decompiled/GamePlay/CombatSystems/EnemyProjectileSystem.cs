using System.Collections.Generic;
using GamePlay.CollisionSystems;
using GamePlay.ComponentSystems;
using GamePlay.Crushers;
using GamePlay.Entities;
using UnityEngine;

namespace GamePlay.CombatSystems
{
	public class EnemyProjectileSystem : MonoSingleton<EnemyProjectileSystem>
	{
		public enum ProjectileSpinAxis : byte
		{
			X,
			Y,
			Z
		}

		public enum ProjectileMotionMode : byte
		{
			Arc,
			Straight
		}

		private enum ProjectileState : byte
		{
			Active,
			Waiting
		}

		private struct ProjectileEntry
		{
			public Transform Transform;

			public Vector3 P0;

			public Vector3 P1;

			public Vector3 P2;

			public Vector3 Direction;

			public float StartTime;

			public float Duration;

			public float Distance;

			public float RotationSpeed;

			public ProjectileSpinAxis SpinAxis;

			public ProjectileMotionMode MotionMode;

			public ProjectileState State;

			public float WaitEndTime;

			public IAttacker Attacker;

			public IMover Mover;

			public float Radius;
		}

		[Header("Player Binding (Optional)")]
		[SerializeField]
		private WheelUnit playerWheelRef;

		private static IHitable s_pendingPlayer;

		private const float DESPAWN_DELAY = 0.25f;

		private IHitable _playerHitable;

		private readonly List<IHitable> _extraTargets = new List<IHitable>(32);

		private bool _isGameplayPaused;

		private float _pausedAtTime;

		private readonly List<ProjectileEntry> _projectiles = new List<ProjectileEntry>(64);

		public static void RegisterPlayer(IHitable player)
		{
			if (player != null)
			{
				s_pendingPlayer = player;
				if (!(MonoSingleton<EnemyProjectileSystem>.Instance == null))
				{
					MonoSingleton<EnemyProjectileSystem>.Instance.RegisterPlayerInternal(player);
				}
			}
		}

		public static void UnregisterPlayer()
		{
			s_pendingPlayer = null;
			if (!(MonoSingleton<EnemyProjectileSystem>.Instance == null))
			{
				MonoSingleton<EnemyProjectileSystem>.Instance.UnregisterPlayerInternal();
			}
		}

		public static void RegisterTarget(IHitable target)
		{
			if (!(MonoSingleton<EnemyProjectileSystem>.Instance == null))
			{
				MonoSingleton<EnemyProjectileSystem>.Instance.RegisterTargetInternal(target);
			}
		}

		public static void UnregisterTarget(IHitable target)
		{
			if (!(MonoSingleton<EnemyProjectileSystem>.Instance == null))
			{
				MonoSingleton<EnemyProjectileSystem>.Instance.UnregisterTargetInternal(target);
			}
		}

		public static void ClearAllProjectiles()
		{
			if (!(MonoSingleton<EnemyProjectileSystem>.Instance == null))
			{
				MonoSingleton<EnemyProjectileSystem>.Instance.ClearAllProjectilesInternal();
			}
		}

		public static void RegisterProjectile(Transform projectileTransform, Vector3 startPoint, float groundY, Vector3 direction, float distance, float duration, float arcHeight, float rotationSpeed, IAttacker attacker, IMover mover, ProjectileSpinAxis spinAxis = ProjectileSpinAxis.X, ProjectileMotionMode motionMode = ProjectileMotionMode.Arc)
		{
			if (!(MonoSingleton<EnemyProjectileSystem>.Instance == null))
			{
				MonoSingleton<EnemyProjectileSystem>.Instance.RegisterProjectileInternal(projectileTransform, startPoint, groundY, direction, distance, duration, arcHeight, rotationSpeed, attacker, mover, spinAxis, motionMode);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			TryResolvePlayerReference();
		}

		private void RegisterPlayerInternal(IHitable player)
		{
			_playerHitable = player;
			if (player is WheelUnit wheelUnit)
			{
				playerWheelRef = wheelUnit;
			}
		}

		private void UnregisterPlayerInternal()
		{
			_playerHitable = null;
		}

		private void RegisterTargetInternal(IHitable target)
		{
			if (target != null && !_extraTargets.Contains(target))
			{
				_extraTargets.Add(target);
			}
		}

		private void UnregisterTargetInternal(IHitable target)
		{
			if (target != null)
			{
				_extraTargets.Remove(target);
			}
		}

		private void ClearAllProjectilesInternal()
		{
			if (_projectiles.Count != 0)
			{
				for (int i = _projectiles.Count - 1; i >= 0; i--)
				{
					ProjectileEntry p = _projectiles[i];
					DisposeManaged(ref p);
					TryDespawnProjectile(p.Transform);
				}
				_projectiles.Clear();
			}
		}

		private void RegisterProjectileInternal(Transform projectileTransform, Vector3 startPoint, float groundY, Vector3 direction, float distance, float duration, float arcHeight, float rotationSpeed, IAttacker attacker, IMover mover, ProjectileSpinAxis spinAxis, ProjectileMotionMode motionMode)
		{
			if (!(projectileTransform == null))
			{
				projectileTransform.parent = null;
				Vector3 dir = direction;
				if (motionMode == ProjectileMotionMode.Arc)
				{
					dir.y = 0f;
				}
				if (dir.sqrMagnitude < 0.0001f)
				{
					dir = Vector3.forward;
				}
				dir.Normalize();
				Vector3 p0 = startPoint;
				Vector3 p2 = new Vector3(p0.x, groundY, p0.z) + dir * distance;
				Vector3 mid = (p0 + p2) * 0.5f;
				float peakY = Mathf.Max(p0.y, p2.y) + arcHeight;
				Vector3 p1 = new Vector3(mid.x, peakY, mid.z);
				float radius = 0.25f;
				if (attacker != null && attacker.Size.x < 0.9f && attacker.Size.x > 0.01f)
				{
					radius = Mathf.Max(0.05f, attacker.Size.x * 0.5f);
				}
				ProjectileEntry projectileEntry = default(ProjectileEntry);
				projectileEntry.Transform = projectileTransform;
				projectileEntry.P0 = p0;
				projectileEntry.P1 = p1;
				projectileEntry.P2 = p2;
				projectileEntry.Direction = dir;
				projectileEntry.StartTime = Time.time;
				projectileEntry.Duration = Mathf.Max(0.01f, duration);
				projectileEntry.Distance = Mathf.Max(0.1f, distance);
				projectileEntry.RotationSpeed = rotationSpeed;
				projectileEntry.SpinAxis = spinAxis;
				projectileEntry.MotionMode = motionMode;
				projectileEntry.State = ProjectileState.Active;
				projectileEntry.WaitEndTime = 0f;
				projectileEntry.Attacker = attacker;
				projectileEntry.Mover = mover;
				projectileEntry.Radius = radius;
				ProjectileEntry entry = projectileEntry;
				_projectiles.Add(entry);
			}
		}

		private void Update()
		{
			if (_projectiles.Count == 0)
			{
				return;
			}
			if (!GameplayManager.IsGameStarted)
			{
				if (!_isGameplayPaused)
				{
					_isGameplayPaused = true;
					_pausedAtTime = Time.time;
				}
				return;
			}
			if (_isGameplayPaused)
			{
				float pausedDuration = Mathf.Max(0f, Time.time - _pausedAtTime);
				if (pausedDuration > 0f)
				{
					ShiftProjectileTimes(pausedDuration);
				}
				_isGameplayPaused = false;
			}
			if (_playerHitable != null && _playerHitable as Object == null)
			{
				_playerHitable = null;
			}
			TryResolvePlayerReference();
			float now = Time.time;
			bool hasPlayer = _playerHitable != null && _playerHitable.IsActive;
			Vector3 playerPos = Vector3.zero;
			uint playerBit = 0u;
			ColliderData playerCol = default(ColliderData);
			if (hasPlayer)
			{
				playerPos = _playerHitable.Position;
				playerBit = (uint)(1 << (int)_playerHitable.EntityType);
				playerCol = _playerHitable.GetColliderData();
			}
			CollisionSystem collisionSystem = CollisionSystem.Instance;
			int collisionCount = ((collisionSystem != null) ? collisionSystem.Count : 0);
			for (int i = _projectiles.Count - 1; i >= 0; i--)
			{
				ProjectileEntry p = _projectiles[i];
				if (p.Transform == null)
				{
					DisposeManaged(ref p);
					_projectiles.RemoveAt(i);
					continue;
				}
				if (p.State == ProjectileState.Waiting)
				{
					if (now >= p.WaitEndTime)
					{
						p.Mover?.OnMovementFinished();
						DisposeManaged(ref p);
						TryDespawnProjectile(p.Transform);
						_projectiles.RemoveAt(i);
					}
					continue;
				}
				float t = Mathf.Clamp01((now - p.StartTime) / p.Duration);
				Vector3 pos = EvaluateProjectilePosition(p, t);
				p.Transform.position = pos;
				if (Mathf.Abs(p.RotationSpeed) > 0.001f)
				{
					float previousT = Mathf.Clamp01((now - Time.deltaTime - p.StartTime) / p.Duration);
					Vector3 oldPos = EvaluateProjectilePosition(p, previousT);
					Vector3 direction = (pos - oldPos).normalized;
					if (direction.sqrMagnitude > 0.001f)
					{
						Quaternion lookRot = Quaternion.LookRotation(direction);
						float spinAngle = (now - p.StartTime) * p.RotationSpeed * 57.29578f;
						Quaternion spinRot = Quaternion.AngleAxis(spinAngle, ResolveSpinAxis(p.SpinAxis));
						p.Transform.rotation = lookRot * spinRot;
					}
				}
				if (hasPlayer && p.Attacker != null && (p.Attacker.TargetMask & playerBit) != 0 && CheckHit(pos, p.Radius, playerPos, playerCol))
				{
					p.Attacker.OnAttackSucceed(_playerHitable);
					_playerHitable.OnHit(p.Attacker);
					DisposeManaged(ref p);
					TryDespawnProjectile(p.Transform);
					_projectiles.RemoveAt(i);
					continue;
				}
				IHitable target2;
				if (p.Attacker != null && _extraTargets.Count > 0)
				{
					for (int targetIndex = _extraTargets.Count - 1; targetIndex >= 0; targetIndex--)
					{
						target2 = _extraTargets[targetIndex];
						if (target2 == null)
						{
							_extraTargets.RemoveAt(targetIndex);
							continue;
						}
						if (!target2.IsActive || target2 == _playerHitable)
						{
							continue;
						}
						uint targetBit2 = (uint)(1 << (int)target2.EntityType);
						if ((p.Attacker.TargetMask & targetBit2) == 0 || !CheckHit(pos, p.Radius, target2.Position, target2.GetColliderData()))
						{
							continue;
						}
						goto IL_045e;
					}
				}
				IHitable target;
				if (collisionSystem != null && collisionCount > 0 && p.Attacker != null)
				{
					for (int j = 0; j < collisionCount; j++)
					{
						target = collisionSystem.GetTargetBySortedIndex(j);
						if (target == null || !target.IsActive || target == _playerHitable)
						{
							continue;
						}
						bool isExtraTarget = false;
						for (int extraIndex = 0; extraIndex < _extraTargets.Count; extraIndex++)
						{
							if (_extraTargets[extraIndex] == target)
							{
								isExtraTarget = true;
								break;
							}
						}
						if (isExtraTarget)
						{
							continue;
						}
						uint targetBit = collisionSystem.GetMask(j);
						if ((p.Attacker.TargetMask & targetBit) == 0)
						{
							continue;
						}
						Transform targetTr = collisionSystem.GetTransform(j);
						if (targetTr == null)
						{
							continue;
						}
						Vector3 targetPos = targetTr.position;
						if (Mathf.Abs(targetPos.x - pos.x) > 6f || Mathf.Abs(targetPos.z - pos.z) > 6f)
						{
							continue;
						}
						ColliderData colData = collisionSystem.GetColliderData(j);
						if (!CheckHit(pos, p.Radius, targetPos, colData))
						{
							continue;
						}
						goto IL_062b;
					}
				}
				if (t >= 1f)
				{
					p.Mover?.OnMovementFinished();
					DisposeManaged(ref p);
					TryDespawnProjectile(p.Transform);
					_projectiles.RemoveAt(i);
				}
				else
				{
					_projectiles[i] = p;
				}
				continue;
				IL_045e:
				p.Attacker.OnAttackSucceed(target2);
				target2.OnHit(p.Attacker);
				DisposeManaged(ref p);
				TryDespawnProjectile(p.Transform);
				_projectiles.RemoveAt(i);
				continue;
				IL_062b:
				p.Attacker.OnAttackSucceed(target);
				target.OnHit(p.Attacker);
				DisposeManaged(ref p);
				TryDespawnProjectile(p.Transform);
				_projectiles.RemoveAt(i);
			}
		}

		private static Vector3 EvaluateProjectilePosition(ProjectileEntry projectile, float t)
		{
			return (projectile.MotionMode == ProjectileMotionMode.Straight) ? (projectile.P0 + projectile.Direction * projectile.Distance * t) : EvaluateQuadraticBezier(projectile.P0, projectile.P1, projectile.P2, t);
		}

		private static Vector3 ResolveSpinAxis(ProjectileSpinAxis axis)
		{
			switch (axis)
			{
			case ProjectileSpinAxis.Y:
				return Vector3.up;
			case ProjectileSpinAxis.Z:
				return Vector3.forward;
			default:
				return Vector3.right;
			}
		}

		private void ShiftProjectileTimes(float pausedDuration)
		{
			for (int i = 0; i < _projectiles.Count; i++)
			{
				ProjectileEntry p = _projectiles[i];
				p.StartTime += pausedDuration;
				if (p.State == ProjectileState.Waiting)
				{
					p.WaitEndTime += pausedDuration;
				}
				_projectiles[i] = p;
			}
		}

		private void TryResolvePlayerReference()
		{
			if (_playerHitable == null || !(_playerHitable as Object != null))
			{
				if (playerWheelRef != null && playerWheelRef.gameObject.activeInHierarchy)
				{
					_playerHitable = playerWheelRef;
				}
				else if (MonoSingleton<GameplayManager>.Instance != null && MonoSingleton<GameplayManager>.Instance.Turnable != null)
				{
					playerWheelRef = MonoSingleton<GameplayManager>.Instance.Turnable;
					_playerHitable = playerWheelRef;
				}
				else if (s_pendingPlayer != null && s_pendingPlayer as Object != null)
				{
					_playerHitable = s_pendingPlayer;
				}
			}
		}

		private static Vector3 EvaluateQuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			float u = 1f - t;
			return u * u * p0 + 2f * u * t * p1 + t * t * p2;
		}

		private static bool CheckHit(Vector3 projPos, float projRadius, Vector3 playerFeetPos, ColliderData col)
		{
			switch (col.Type)
			{
			case ShapeType.Sphere:
			{
				float playerRadius2 = Mathf.Max(0.01f, col.Size.x);
				float centerOffsetY = col.Size.y;
				Vector3 center2 = playerFeetPos + new Vector3(0f, centerOffsetY, 0f);
				float r = playerRadius2 + projRadius;
				return (projPos - center2).sqrMagnitude <= r * r;
			}
			case ShapeType.Box:
			{
				Vector3 half = col.Size;
				Vector3 center3 = playerFeetPos + new Vector3(0f, half.y, 0f);
				Vector3 min = center3 - half;
				Vector3 max = center3 + half;
				float x = Mathf.Clamp(projPos.x, min.x, max.x);
				float y = Mathf.Clamp(projPos.y, min.y, max.y);
				float z = Mathf.Clamp(projPos.z, min.z, max.z);
				Vector3 closest = new Vector3(x, y, z);
				return (projPos - closest).sqrMagnitude <= projRadius * projRadius;
			}
			case ShapeType.Cylinder:
			{
				float playerRadius = Mathf.Max(0.01f, col.Size.x);
				float halfH = Mathf.Max(0.01f, col.Size.y);
				Vector3 center = playerFeetPos + new Vector3(0f, halfH, 0f);
				float yMin = center.y - halfH;
				float yMax = center.y + halfH;
				if (projPos.y < yMin - projRadius || projPos.y > yMax + projRadius)
				{
					return false;
				}
				Vector2 dxz = new Vector2(projPos.x - center.x, projPos.z - center.z);
				float r2 = playerRadius + projRadius;
				return dxz.sqrMagnitude <= r2 * r2;
			}
			default:
				return false;
			}
		}

		private static void DisposeManaged(ref ProjectileEntry p)
		{
			p.Mover?.Dispose();
			p.Attacker?.Dispose();
			p.Mover = null;
			p.Attacker = null;
		}

		private static void TryDespawnProjectile(Transform projectileTransform)
		{
			if (!(projectileTransform == null) && projectileTransform.gameObject.activeInHierarchy)
			{
				PoolEntity poolEntity = projectileTransform.GetComponent<PoolEntity>();
				if (poolEntity != null)
				{
					poolEntity.Despawn();
				}
			}
		}
	}
}
