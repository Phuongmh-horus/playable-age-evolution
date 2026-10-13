using System.Collections.Generic;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using GamePlay.CollisionSystems; // [FIX] Added missing namespace
using GamePlay.Effects;
using PlayerArmy;
using UnityEngine;

namespace GamePlay.CombatSystems
{
    public class EnemyProjectileSystem : MonoSingleton<EnemyProjectileSystem>
    {
        [Header("Projectile Budget")]
        [SerializeField, Min(1), Tooltip("Hard cap shared by player and enemy projectiles.")]
        private int maxActiveProjectiles = 15;
        public static int MaxActiveProjectiles => Instance != null
            ? Mathf.Max(1, Instance.maxActiveProjectiles)
            : 1;
        [Header("Player Binding (Optional)")]
        [SerializeField] private Crushers.WheelUnit playerWheelRef;
        private static IHitable s_pendingPlayer;

        public static void RegisterPlayer(IHitable player)
        {
            if (player == null) return;
            s_pendingPlayer = player;
            if (Instance == null) return;
            Instance.RegisterPlayerInternal(player);
        }

        public static void UnregisterPlayer()
        {
            s_pendingPlayer = null;
            if (Instance == null) return;
            Instance.UnregisterPlayerInternal();
        }

        public static void RegisterTarget(IHitable target)
        {
            // Explosion-shot AOE is disabled in this playable; shared CollisionSystem
            // already owns projectile targets, so maintaining a second registry is wasteful.
        }

        public static void UnregisterTarget(IHitable target)
        {
        }

        public static void ClearAllProjectiles()
        {
            if (Instance == null) return;
            Instance.ClearAllProjectilesInternal();
        }

        /// <summary>
        /// Ném vũ khí với khoảng cách & thời gian cụ thể (Luna-safe: dùng Vector3 thay float3).
        /// </summary>
        public enum ProjectileSpinAxis : byte
        {
            None,
            X,
            Y,
            Z
        }

        public enum ProjectileMotionMode : byte
        {
            Arc,
            Straight
        }

        public static bool RegisterProjectile(
            Transform projectileTransform,
            Vector3 startPoint,
            float groundY,
            Vector3 direction,
            float distance,
            float duration,
            float arcHeight,
            float rotationSpeed,
            IAttacker attacker,
            IMover mover,
            IAttacker thrower = null,
            ProjectileSpinAxis spinAxis = ProjectileSpinAxis.Z,
            ProjectileMotionMode motionMode = ProjectileMotionMode.Straight,
            bool alignRotationToDirection = true,
            PoolEntity poolEntity = null
        )
        {
            if (Instance == null) return false;
            return Instance.RegisterProjectileInternal(projectileTransform, startPoint, groundY, direction, distance,
                duration, arcHeight, rotationSpeed, attacker, mover, thrower, spinAxis, motionMode, alignRotationToDirection, poolEntity);
        }

        public static bool CanRegisterProjectile()
        {
            return Instance != null && Instance._projectiles.Count < MaxActiveProjectiles;
        }

        private IHitable _playerHitable;
#if false
        private readonly List<IHitable> _extraTargets = new List<IHitable>(32);
        private readonly HashSet<IHitable> _extraTargetSet = new HashSet<IHitable>();
#endif
        private readonly List<CollisionCandidate> _collisionCandidates = new List<CollisionCandidate>(128);
        private bool _isGameplayPaused;
        private float _pausedAtTime;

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
            public Vector3 PreviousPosition;

            public float StartTime;
            public float Duration;
            public float InvDuration;
            public float Distance;

            public float RotationSpeed;
            public ProjectileSpinAxis SpinAxis;
            public ProjectileMotionMode MotionMode;
            public Quaternion InitialRotation;
            public bool AlignRotationToDirection;

            public ProjectileState State;
            public float WaitEndTime;

            public IAttacker Attacker;
            public IAttacker Thrower;
            public IMover Mover;
            public uint TargetMask;

            public float Radius;
            public PoolEntity PoolEntity;
        }

        private readonly List<ProjectileEntry> _projectiles = new List<ProjectileEntry>(64);
        private readonly int[] _targetMaskBitCounts = new int[32];
        private uint _activeTargetMask;

        protected override void Awake()
        {
            base.Awake();
            TryResolvePlayerReference();
        }

        private void Start()
        {
        }

        private void RegisterPlayerInternal(IHitable player)
        {
            _playerHitable = player;
            if (player is Crushers.WheelUnit wheelUnit)
            {
                playerWheelRef = wheelUnit;
            }
        }

        private void UnregisterPlayerInternal()
        {
            _playerHitable = null;
        }

#if false
        private void RegisterTargetInternal(IHitable target)
        {
            if (target == null) return;
            if (!_extraTargetSet.Add(target)) return;
            _extraTargets.Add(target);
        }

        private void UnregisterTargetInternal(IHitable target)
        {
            if (target == null) return;
            if (!_extraTargetSet.Remove(target)) return;

            for (int i = _extraTargets.Count - 1; i >= 0; i--)
            {
                if (!ReferenceEquals(_extraTargets[i], target)) continue;
                RemoveExtraTargetAtSwapBack(i);
                break;
            }
        }

        private void RemoveExtraTargetAtSwapBack(int index)
        {
            int last = _extraTargets.Count - 1;
            if (index < 0 || index > last) return;

            if (index != last)
            {
                _extraTargets[index] = _extraTargets[last];
            }

            _extraTargets.RemoveAt(last);
        }
#endif

        private void ClearAllProjectilesInternal()
        {
            if (_projectiles.Count == 0)
            {
                return;
            }

            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                var p = _projectiles[i];
                DisposeManaged(ref p);
                TryDespawnProjectile(p.Transform, p.PoolEntity);
            }

            _projectiles.Clear();
            for (int bit = 0; bit < _targetMaskBitCounts.Length; bit++)
            {
                _targetMaskBitCounts[bit] = 0;
            }
            _activeTargetMask = 0;
        }

        private bool RegisterProjectileInternal(
            Transform projectileTransform,
            Vector3 startPoint,
            float groundY,
            Vector3 direction,
            float distance,
            float duration,
            float arcHeight,
            float rotationSpeed,
            IAttacker attacker,
            IMover mover,
            IAttacker thrower,
            ProjectileSpinAxis spinAxis,
            ProjectileMotionMode motionMode,
            bool alignRotationToDirection,
            PoolEntity poolEntity
        )
        {
            if (projectileTransform == null) return false;

            if (_projectiles.Count >= Mathf.Max(1, maxActiveProjectiles))
            {
                return false;
            }


            Vector3 dir = direction;
            if (motionMode == ProjectileMotionMode.Arc)
            {
                dir.y = 0f;
            }

            float directionSqrMagnitude = dir.sqrMagnitude;
            if (directionSqrMagnitude < 0.0001f)
            {
                dir = Vector3.forward;
            }
            else if (Mathf.Abs(directionSqrMagnitude - 1f) > 0.0001f)
            {
                dir *= 1f / Mathf.Sqrt(directionSqrMagnitude);
            }

            Vector3 p0 = startPoint;
            Vector3 p2 = new Vector3(p0.x, groundY, p0.z) + (dir * distance);

            Vector3 mid = (p0 + p2) * 0.5f;
            float peakY = Mathf.Max(p0.y, p2.y) + arcHeight;
            Vector3 p1 = new Vector3(mid.x, peakY, mid.z);

            // [FIX] Luna serialization issue: size may not deserialize correctly
            // Use a smaller fixed radius for consistent gameplay across Unity/Luna
            const float WEAPON_HIT_RADIUS = 0.25f; // Fixed small radius for fair dodging
            float radius = WEAPON_HIT_RADIUS;

            // Only use attacker.Size if it's reasonable (not default Vector2.one)
            if (attacker != null && attacker.Size.x < 0.9f && attacker.Size.x > 0.01f)
            {
                radius = Mathf.Max(0.05f, attacker.Size.x * 0.5f);
            }

            var entry = new ProjectileEntry
            {
                Transform = projectileTransform,
                P0 = p0,
                P1 = p1,
                P2 = p2,
                Direction = dir,
                PreviousPosition = p0,
                StartTime = Time.time,
                Duration = Mathf.Max(0.01f, duration),
                InvDuration = 1f / Mathf.Max(0.01f, duration),
                Distance = Mathf.Max(0.1f, distance),
                RotationSpeed = rotationSpeed,
                SpinAxis = spinAxis,
                MotionMode = motionMode,
                InitialRotation = projectileTransform.rotation,
                AlignRotationToDirection = alignRotationToDirection,
                State = ProjectileState.Active,
                WaitEndTime = 0f,
                Attacker = attacker,
                Thrower = thrower,
                Mover = mover,
                TargetMask = attacker != null ? attacker.TargetMask : 0,
                Radius = radius,
                PoolEntity = poolEntity
            };

            _projectiles.Add(entry);
            AddTargetMask(entry.TargetMask);
            return true;
        }

        private CollisionSystem _collisionSystem;
        private GameplayManager _gameplayManager;

        public void ManualUpdate()
        {
            if (_projectiles.Count == 0)
            {
                return;
            }

            if (_gameplayManager == null) _gameplayManager = GameplayManager.Instance;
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

            uint wheelBit = 1u << (int)EntityType.Wheel;
            bool needsPlayerCollision = (_activeTargetMask & wheelBit) != 0;
            if (needsPlayerCollision)
            {
                // Player projectiles target scene entities only. Avoid resolving and
                // reading the player collider while no active projectile targets Wheel.
                if (_playerHitable != null && (_playerHitable as Object) == null)
                    _playerHitable = null;

                TryResolvePlayerReference();
            }

            float now = Time.time;

            // Cache player data if available
            bool hasPlayer = needsPlayerCollision && _playerHitable != null && _playerHitable.IsActive;
            Vector3 playerPos = Vector3.zero;
            uint playerBit = 0;
            ColliderData playerCol = default;

            if (hasPlayer)
            {
                playerPos = _playerHitable.Position;
                playerBit = (uint)(1 << (int)_playerHitable.EntityType);
                playerCol = _playerHitable.GetColliderData();
            }

            if (_collisionSystem == null) _collisionSystem = CollisionSystem.Instance;
            var collisionSystem = _collisionSystem;
            int collisionCount = collisionSystem != null ? collisionSystem.Count : 0;

            // Iterate backwards for safe remove
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                var p = _projectiles[i];
                uint projectileTargetMask = p.TargetMask;

                // If projectile transform got destroyed -> cleanup
                if (p.Transform == null)
                {
                    DisposeManaged(ref p);
                    RemoveProjectileAtSwapBack(i);
                    continue;
                }

                if (p.State == ProjectileState.Waiting)
                {
                    if (now >= p.WaitEndTime)
                    {
                        // Delay done -> notify movement finished then remove
                        p.Mover?.OnMovementFinished();
                        DisposeManaged(ref p);
                        TryDespawnProjectile(p.Transform, p.PoolEntity);
                        RemoveProjectileAtSwapBack(i);
                    }
                    continue;
                }

                // Active movement
                float elapsed = now - p.StartTime;
                float t = Mathf.Clamp01(elapsed * p.InvDuration);
                Vector3 previousPos = p.PreviousPosition;
                Vector3 pos = EvaluateProjectilePosition(p, t);
                p.Transform.position = pos;
                p.PreviousPosition = pos;

                Quaternion baseRotation = p.InitialRotation;
                if (p.AlignRotationToDirection && p.MotionMode != ProjectileMotionMode.Straight)
                {
                    Vector3 dir = pos - previousPos;
                    if (dir.sqrMagnitude > 1e-5f)
                    {
                        baseRotation = Quaternion.LookRotation(dir.normalized);
                    }
                }

                if (Mathf.Abs(p.RotationSpeed) > 0.001f)
                {
                    float spinAngle = elapsed * p.RotationSpeed * 57.29578f; // Mathf.Rad2Deg
                    p.Transform.rotation = baseRotation * Quaternion.AngleAxis(spinAngle, ResolveSpinAxis(p.SpinAxis));
                }
                else
                {
                    if (p.MotionMode != ProjectileMotionMode.Straight)
                    {
                        p.Transform.rotation = baseRotation;
                    }
                }

                // Collision check with player
                if (hasPlayer && p.Attacker != null)
                {
                    // Mask check: attacker target mask must include player entity bit
                    if ((projectileTargetMask & playerBit) != 0)
                    {
                        if (CheckHitAlongSegment(previousPos, pos, p.Radius, playerPos, playerCol))
                        {
                            // Hit -> process immediately & remove immediately
                            p.Attacker.OnAttackSucceed(_playerHitable);
                            _playerHitable.OnHit(p.Attacker);

                            DisposeManaged(ref p);
                            TryDespawnProjectile(p.Transform, p.PoolEntity);
                            RemoveProjectileAtSwapBack(i);
                            continue;
                        }
                    }
                }
                // Hit any registered collision target that matches the attacker mask.
                // This includes character, enemy, and item targets in the shared spatial index.
                bool hasRegistryTargets = !hasPlayer || (projectileTargetMask & ~playerBit) != 0;
                if (hasRegistryTargets && collisionSystem != null && collisionCount > 0 && p.Attacker != null)
                {
                    float queryPadding = p.Radius + collisionSystem.GetMaxHorizontalColliderExtent(projectileTargetMask);
                    collisionSystem.QueryCandidatesNearSegment(previousPos, pos, queryPadding, _collisionCandidates, projectileTargetMask);
                    for (int candidateIndex = 0; candidateIndex < _collisionCandidates.Count; candidateIndex++)
                    {
                        CollisionCandidate candidate = _collisionCandidates[candidateIndex];
                        var target = candidate.Target;
                        if (target == null || !target.IsActive) continue;
                        if (ReferenceEquals(target, _playerHitable)) continue;

                        if (CheckHitAlongSegment(previousPos, pos, p.Radius, candidate.Position, candidate.Collider))
                        {
                            p.Attacker.OnAttackSucceed(target);
                            target.OnHit(p.Thrower != null ? p.Thrower : p.Attacker);

                            DisposeManaged(ref p);
                            TryDespawnProjectile(p.Transform, p.PoolEntity);
                            RemoveProjectileAtSwapBack(i);
                            goto NextProjectile;
                        }
                    }
                }


                // Movement finished -> despawn immediately at the end point.
                if (t >= 1f)
                {
                    p.Mover?.OnMovementFinished();
                    DisposeManaged(ref p);
                    TryDespawnProjectile(p.Transform, p.PoolEntity);
                    RemoveProjectileAtSwapBack(i);
                    continue;
                }

                // write-back
                _projectiles[i] = p;
            NextProjectile:
                ;
            }
        }

        private void RemoveProjectileAtSwapBack(int index)
        {
            int lastIndex = _projectiles.Count - 1;
            if (index < 0 || index > lastIndex) return;

            RemoveTargetMask(_projectiles[index].TargetMask);

            if (index != lastIndex)
            {
                _projectiles[index] = _projectiles[lastIndex];
            }

            _projectiles.RemoveAt(lastIndex);
        }

        private void AddTargetMask(uint mask)
        {
            _activeTargetMask |= mask;
            for (int bit = 0; bit < _targetMaskBitCounts.Length; bit++)
            {
                uint bitMask = 1u << bit;
                if ((mask & bitMask) != 0)
                {
                    _targetMaskBitCounts[bit]++;
                }
            }
        }

        private void RemoveTargetMask(uint mask)
        {
            for (int bit = 0; bit < _targetMaskBitCounts.Length; bit++)
            {
                uint bitMask = 1u << bit;
                if ((mask & bitMask) == 0) continue;

                int nextCount = Mathf.Max(0, _targetMaskBitCounts[bit] - 1);
                _targetMaskBitCounts[bit] = nextCount;
                if (nextCount == 0)
                {
                    _activeTargetMask &= ~bitMask;
                }
            }
        }

        private static Vector3 EvaluateProjectilePosition(in ProjectileEntry projectile, float t)
        {
            return projectile.MotionMode == ProjectileMotionMode.Straight
                ? projectile.P0 + projectile.Direction * projectile.Distance * t
                : EvaluateQuadraticBezier(projectile.P0, projectile.P1, projectile.P2, t);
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
                var p = _projectiles[i];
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
            if (_playerHitable != null && (_playerHitable as Object) != null)
                return;

            if (playerWheelRef != null && playerWheelRef.gameObject.activeInHierarchy)
            {
                _playerHitable = playerWheelRef;
                return;
            }

            if (_gameplayManager == null) _gameplayManager = GameplayManager.Instance;
            if (_gameplayManager != null && _gameplayManager.Turnable != null)
            {
                playerWheelRef = _gameplayManager.Turnable;
                _playerHitable = playerWheelRef;
                return;
            }

            if (s_pendingPlayer != null && (s_pendingPlayer as Object) != null)
            {
                _playerHitable = s_pendingPlayer;
            }
        }

        private static Vector3 EvaluateQuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
        {
            // (1-t)^2 p0 + 2(1-t)t p1 + t^2 p2
            float u = 1f - t;
            return (u * u) * p0 + (2f * u * t) * p1 + (t * t) * p2;
        }

        private static bool CheckHit(Vector3 projPos, float projRadius, Vector3 playerFeetPos, ColliderData col)
        {
            switch (col.Type)
            {
                case ShapeType.Sphere:
                    {
                        float playerRadius = Mathf.Max(0.01f, col.Size.x);
                        float centerOffsetY = col.Size.y;
                        Vector3 center = playerFeetPos + new Vector3(0f, centerOffsetY, 0f);

                        float r = playerRadius + projRadius;
                        return (projPos - center).sqrMagnitude <= r * r;
                    }

                case ShapeType.Box:
                    {
                        Vector3 half = col.Size;
                        Vector3 center = playerFeetPos + new Vector3(0f, half.y, 0f);

                        // Closest point on AABB
                        Vector3 min = center - half;
                        Vector3 max = center + half;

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

                        // cylinder aligned to world up
                        Vector3 center = playerFeetPos + new Vector3(0f, halfH, 0f);

                        // vertical overlap
                        float yMin = center.y - halfH;
                        float yMax = center.y + halfH;
                        if (projPos.y < yMin - projRadius || projPos.y > yMax + projRadius) return false;

                        Vector2 dxz = new Vector2(projPos.x - center.x, projPos.z - center.z);
                        float r = playerRadius + projRadius;
                        return dxz.sqrMagnitude <= r * r;
                    }

                default:
                    return false;
            }
        }

        private static bool CheckHitAlongSegment(Vector3 fromPos, Vector3 toPos, float projRadius, Vector3 targetFeetPos, ColliderData col)
        {
            Vector3 delta = toPos - fromPos;
            if (delta.sqrMagnitude <= 0.00000001f)
                return CheckHit(fromPos, projRadius, targetFeetPos, col);

            switch (col.Type)
            {
                case ShapeType.Sphere:
                    {
                        float radius = Mathf.Max(0.01f, col.Size.x) + projRadius;
                        Vector3 center = targetFeetPos + new Vector3(0f, col.Size.y, 0f);
                        return SegmentIntersectsSphere(fromPos, delta, center, radius);
                    }

                case ShapeType.Box:
                    {
                        Vector3 half = col.Size + Vector3.one * projRadius;
                        Vector3 center = targetFeetPos + new Vector3(0f, col.Size.y, 0f);
                        return SegmentIntersectsAabb(fromPos, delta, center - half, center + half);
                    }

                case ShapeType.Cylinder:
                    {
                        float radius = Mathf.Max(0.01f, col.Size.x) + projRadius;
                        float halfHeight = Mathf.Max(0.01f, col.Size.y);
                        Vector3 center = targetFeetPos + new Vector3(0f, halfHeight, 0f);
                        return SegmentIntersectsCylinder(fromPos, delta, center, radius, halfHeight + projRadius);
                    }

                default:
                    return false;
            }
        }

        private static bool SegmentIntersectsSphere(Vector3 origin, Vector3 delta, Vector3 center, float radius)
        {
            float lengthSqr = delta.sqrMagnitude;
            float t = Mathf.Clamp01(Vector3.Dot(center - origin, delta) / lengthSqr);
            return (origin + delta * t - center).sqrMagnitude <= radius * radius;
        }

        private static bool SegmentIntersectsAabb(Vector3 origin, Vector3 delta, Vector3 min, Vector3 max)
        {
            float entry = 0f;
            float exit = 1f;
            return UpdateSlab(origin.x, delta.x, min.x, max.x, ref entry, ref exit) &&
                   UpdateSlab(origin.y, delta.y, min.y, max.y, ref entry, ref exit) &&
                   UpdateSlab(origin.z, delta.z, min.z, max.z, ref entry, ref exit);
        }

        private static bool UpdateSlab(float origin, float delta, float min, float max, ref float entry, ref float exit)
        {
            if (Mathf.Abs(delta) <= 0.000001f)
                return origin >= min && origin <= max;

            float inverseDelta = 1f / delta;
            float t0 = (min - origin) * inverseDelta;
            float t1 = (max - origin) * inverseDelta;
            if (t0 > t1)
            {
                float swap = t0;
                t0 = t1;
                t1 = swap;
            }

            entry = Mathf.Max(entry, t0);
            exit = Mathf.Min(exit, t1);
            return entry <= exit;
        }

        private static bool SegmentIntersectsCylinder(Vector3 origin, Vector3 delta, Vector3 center, float radius, float halfHeight)
        {
            float entry = 0f;
            float exit = 1f;
            if (!UpdateSlab(origin.y, delta.y, center.y - halfHeight, center.y + halfHeight, ref entry, ref exit))
                return false;

            Vector2 radialOrigin = new Vector2(origin.x - center.x, origin.z - center.z);
            Vector2 radialDelta = new Vector2(delta.x, delta.z);
            float radialLengthSqr = radialDelta.sqrMagnitude;
            float t = radialLengthSqr <= 0.00000001f
                ? entry
                : Mathf.Clamp(Vector2.Dot(-radialOrigin, radialDelta) / radialLengthSqr, entry, exit);
            return (radialOrigin + radialDelta * t).sqrMagnitude <= radius * radius;
        }

        private static void DisposeManaged(ref ProjectileEntry p)
        {
            // Giữ đúng logic cũ: dispose mover + attacker khi remove
            p.Mover?.Dispose();
            p.Attacker?.Dispose();
            p.Mover = null;
            p.Attacker = null;
        }

        private static void TryDespawnProjectile(Transform projectileTransform, PoolEntity poolEntity)
        {
            if (projectileTransform == null) return;
            if (!projectileTransform.gameObject.activeInHierarchy) return;

            if (poolEntity != null)
            {
                poolEntity.Despawn();
            }
        }

        // Explosion Shot AOE is intentionally disabled for this playable scenario.
#if false
        private void ApplyExplosionShotIfAvailable(ProjectileEntry projectile, IHitable primaryTarget, Vector3 hitPosition, CollisionSystem collisionSystem)
        {
            if (projectile.Attacker == null || primaryTarget == null) return;

            if (_gameplayManager == null) _gameplayManager = GameplayManager.Instance;
            var gameplayManager = _gameplayManager;
            if (gameplayManager == null || !gameplayManager.IsExplosionShotUnlocked) return;

            int percent = gameplayManager.ExplosionShotDamagePercent;
            float radius = gameplayManager.ExplosionShotRadius;
            if (percent <= 0 || radius <= 0f) return;

            int splashDamage = Mathf.Max(1, Mathf.CeilToInt(projectile.Attacker.Damage * (percent / 100f)));
            var splashAttacker = GetExplosionShotAttacker();
            splashAttacker.Setup(splashDamage, projectile.Attacker.TargetMask, projectile.Attacker.EntityType, hitPosition);
            // Bỏ vfx explosion shot theo yêu cầu tối ưu playable ad
            // if (ShouldSpawnExplosionShotVfx(primaryTarget, hitPosition))
            // {
            //     SpawnExplosionShotVfx(hitPosition);
            // }

            _aoeAppliedTargets.Clear();
            _aoeAppliedTargets.Add(primaryTarget);
            float radiusSqr = radius * radius;

            for (int i = _extraTargets.Count - 1; i >= 0; i--)
            {
                var target = _extraTargets[i];
                if (!ShouldApplyAoeToTarget(target, primaryTarget, splashAttacker.TargetMask)) continue;
                if (!IsInsideRadius(hitPosition, target, radiusSqr, radius)) continue;

                target.OnHit(splashAttacker);
                _aoeAppliedTargets.Add(target);
            }

            if (collisionSystem == null) return;

            // Include target pivots outside the splash radius when their collider overlaps it.
            // The exact radius test below remains authoritative.
            uint splashTargetMask = splashAttacker.TargetMask;
            float queryPadding = radius + collisionSystem.GetMaxHorizontalColliderExtent(splashTargetMask);
            collisionSystem.QueryIndicesNearSegment(hitPosition, hitPosition, queryPadding, _aoeCollisionQueryIndices, splashTargetMask);
            for (int candidateIndex = 0; candidateIndex < _aoeCollisionQueryIndices.Count; candidateIndex++)
            {
                int i = _aoeCollisionQueryIndices[candidateIndex];
                var target = collisionSystem.GetTargetBySortedIndex(i);
                if (!ShouldApplyAoeToTarget(target, primaryTarget, splashAttacker.TargetMask)) continue;
                if (_aoeAppliedTargets.Contains(target)) continue;

                var targetTr = collisionSystem.GetTransform(i);
                if (targetTr == null) continue;
                if (!IsInsideRadius(hitPosition, target, radiusSqr, radius, targetTr.position)) continue;

                target.OnHit(splashAttacker);
                _aoeAppliedTargets.Add(target);
            }
            splashAttacker.Dispose();
        }
#endif

        private bool ShouldApplyAoeToTarget(IHitable target, IHitable primaryTarget, uint targetMask)
        {
            if (target == null || !target.IsActive) return false;
            if (ReferenceEquals(target, primaryTarget)) return false;
            if (ReferenceEquals(target, _playerHitable)) return false;
            uint bit = 1u << (int)target.EntityType;
            return (targetMask & bit) != 0;
        }

        private static bool IsInsideRadius(Vector3 center, IHitable target, float radiusSqr, float radius, Vector3? overridePosition = null)
        {
            Vector3 targetPos = overridePosition ?? target.Position;
            Vector3 delta = targetPos - center;
            delta.y = 0f;
            float colliderPadding = Mathf.Max(0f, target.GetColliderData().Size.x);
            float effectiveRadius = radius + colliderPadding;
            return delta.sqrMagnitude <= Mathf.Max(radiusSqr, effectiveRadius * effectiveRadius);
        }

    }
}



