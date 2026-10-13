using System.Collections.Generic;
using UnityEngine;

namespace OptimizedFeature.Scripts
{
    /// <summary>
    /// Core System driving execution logic for all active VAT_RenderComponent instances.
    /// Completely decoupled from gameplay logic and operates without GC allocations.
    /// Manages pending lists for frame-safe registration and unregistration.
    /// </summary>
    public class VATSystem : MonoBehaviour
    {
        public static VATSystem Instance { get; private set; }

        // Runtime state must stay out of serialized scene data. VAT_RenderComponent
        // only communicates through the static queue APIs below, so its lifecycle
        // does not depend on script execution order or a scene-wide lookup.
        private readonly List<VAT_RenderComponent> _registeredAnimators = new List<VAT_RenderComponent>();
        private readonly Dictionary<VAT_RenderComponent, int> _registeredAnimatorIndices =
            new Dictionary<VAT_RenderComponent, int>();
        private static readonly List<VAT_RenderComponent> PendingRegisterAnimators = new List<VAT_RenderComponent>();
        private static readonly List<VAT_RenderComponent> PendingUnregisterAnimators = new List<VAT_RenderComponent>();
        private static readonly HashSet<VAT_RenderComponent> PendingRegisterSet = new HashSet<VAT_RenderComponent>();
        private static readonly HashSet<VAT_RenderComponent> PendingUnregisterSet = new HashSet<VAT_RenderComponent>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            ProcessPendingRequests();
        }

        /// <summary>
        /// Queues a VAT renderer for the active system. Safe to call from OnEnable
        /// even when VATSystem.Awake has not run yet.
        /// </summary>
        public static void RegisterAnimator(VAT_RenderComponent animator)
        {
            if (animator == null) return;

            PendingUnregisterSet.Remove(animator);

            if (Instance != null && Instance._registeredAnimatorIndices.ContainsKey(animator))
            {
                return;
            }

            if (PendingRegisterSet.Add(animator))
            {
                PendingRegisterAnimators.Add(animator);
            }
        }

        /// <summary>
        /// Cancels a pending registration or queues removal from the active system.
        /// </summary>
        public static void UnregisterAnimator(VAT_RenderComponent animator)
        {
            if (animator == null) return;

            PendingRegisterSet.Remove(animator);

            if (Instance != null && Instance._registeredAnimatorIndices.ContainsKey(animator) &&
                PendingUnregisterSet.Add(animator))
            {
                PendingUnregisterAnimators.Add(animator);
            }
        }

        private void OnDestroy()
        {
            if (Instance != this) return;

            // Preserve live components if a replacement manager is created after
            // a scene transition. Invalid Unity references are filtered and the
            // static queue is cleared by that manager's first processing pass.
            int count = _registeredAnimators.Count;
            for (int i = 0; i < count; i++)
            {
                VAT_RenderComponent animator = _registeredAnimators[i];
                if (animator != null && PendingRegisterSet.Add(animator))
                {
                    PendingRegisterAnimators.Add(animator);
                }
            }

            _registeredAnimators.Clear();
            _registeredAnimatorIndices.Clear();
            Instance = null;
        }

        private void ProcessPendingRequests()
        {
            // Process pending unregistrations first
            int unregCount = PendingUnregisterAnimators.Count;
            if (unregCount > 0)
            {
                for (int i = 0; i < unregCount; i++)
                {
                    VAT_RenderComponent animator = PendingUnregisterAnimators[i];
                    if (PendingUnregisterSet.Remove(animator))
                    {
                        RemoveRegisteredAnimator(animator);
                    }
                }
                PendingUnregisterAnimators.Clear();
            }

            // Process and immediately release registrations. The queues are only
            // an execution-order bridge; keeping entries after completion would
            // retain stale component references across scene changes.
            int regCount = PendingRegisterAnimators.Count;
            if (regCount > 0)
            {
                for (int i = 0; i < regCount; i++)
                {
                    VAT_RenderComponent anim = PendingRegisterAnimators[i];
                    if (!PendingRegisterSet.Remove(anim)) continue;

                    if (anim != null && anim.enabled && anim.gameObject.activeInHierarchy &&
                        !_registeredAnimatorIndices.ContainsKey(anim))
                    {
                        _registeredAnimatorIndices.Add(anim, _registeredAnimators.Count);
                        _registeredAnimators.Add(anim);
                    }
                }
                PendingRegisterAnimators.Clear();
            }
        }

        private void RemoveRegisteredAnimator(VAT_RenderComponent animator)
        {
            if (!_registeredAnimatorIndices.TryGetValue(animator, out int index)) return;

            int last = _registeredAnimators.Count - 1;
            VAT_RenderComponent moved = _registeredAnimators[last];
            _registeredAnimatorIndices.Remove(animator);
            if (index != last)
            {
                _registeredAnimators[index] = moved;
                _registeredAnimatorIndices[moved] = index;
            }
            _registeredAnimators.RemoveAt(last);
        }

        [Header("Frustum Culling Settings")]
        [SerializeField] private bool _enableCulling = true;
        [SerializeField] private float _cullInterval = 0.1f; // 10Hz check to save CPU cycles
        [SerializeField, Min(0.1f)] private float _minimumRuntimeCullInterval = 0.2f;
        [SerializeField, Range(4, 64)] private int _maxCullChecksPerFrame = 16;
        [Tooltip("Camera used for VAT frustum culling. If empty or destroyed, VATSystem falls back to Camera.main.")]
        [SerializeField] private Camera _mainCamera;
        private float _cullTimer = 0f;
        private int _cullCursor;
        private bool _cullPassActive;

        private void Update()
        {
            ProcessPendingRequests();

            float deltaTime = Time.deltaTime;
            int count = _registeredAnimators.Count;

            // Trigger culling check at the specified interval
            int cullStart = -1;
            int cullEnd = -1;
            if (_enableCulling)
            {
                _cullTimer += deltaTime;
                float effectiveCullInterval = Mathf.Max(_minimumRuntimeCullInterval, _cullInterval);
                if (!_cullPassActive && _cullTimer >= effectiveCullInterval)
                {
                    _cullTimer = 0f;
                    _cullCursor = 0;
                    _cullPassActive = count > 0;
                    // A manually assigned camera has priority. Camera.main is
                    // only a fallback when no valid explicit reference exists.
                    if (_mainCamera == null)
                    {
                        _mainCamera = Camera.main;
                    }
                }

                if (_cullPassActive)
                {
                    cullStart = Mathf.Clamp(_cullCursor, 0, count);
                    cullEnd = Mathf.Min(count, cullStart + Mathf.Max(4, _maxCullChecksPerFrame));
                }
            }
            else
            {
                _cullCursor = 0;
                _cullPassActive = false;
            }

            // Direct index loop avoiding enumerator GC allocations
            for (int i = 0; i < count; i++)
            {
                VAT_RenderComponent anim = _registeredAnimators[i];
                if (anim != null && anim.enabled && anim.gameObject.activeInHierarchy)
                {
                    if (_enableCulling)
                    {
                        if (!anim.HasExternalCullingOwner && i >= cullStart && i < cullEnd && anim.IsExternallyVisible)
                        {
                            bool isVisible = true;
                            if (_mainCamera != null)
                            {
                                Bounds worldBounds = anim.GetWorldBounds();
                                Vector3 center = worldBounds.center;
                                float radius = worldBounds.extents.magnitude;

                                // Project world center to camera viewport coordinates
                                Vector3 viewportCenter = _mainCamera.WorldToViewportPoint(center);
                                if (viewportCenter.z >= 0f)
                                {
                                    // Scale padding margins based on distance to camera (nearer needs larger margin)
                                    float marginX = radius / Mathf.Max(0.1f, viewportCenter.z);
                                    float marginY = radius / Mathf.Max(0.1f, viewportCenter.z);

                                    isVisible = viewportCenter.x >= -marginX && viewportCenter.x <= 1.0f + marginX &&
                                                 viewportCenter.y >= -marginY && viewportCenter.y <= 1.0f + marginY;
                                }
                                else
                                {
                                    // Completely behind camera
                                    isVisible = false;
                                }
                            }
                            anim.SetVisibility(isVisible);
                        }
                        anim.ManualUpdate(deltaTime, anim.IsVisible);
                    }
                    else
                    {
                        anim.SetVisibility(true);
                        anim.ManualUpdate(deltaTime, true);
                    }
                }
            }

            if (_cullPassActive)
            {
                _cullCursor = cullEnd;
                if (_cullCursor >= count)
                {
                    _cullCursor = 0;
                    _cullPassActive = false;
                }
            }

        }
    }
}
