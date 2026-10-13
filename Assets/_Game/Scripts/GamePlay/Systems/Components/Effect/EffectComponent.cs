using System;
using System.Collections;
using DG.Tweening;
using System.Collections.Generic;
using GamePlay.Effects;
using UnityEngine;
using Pools;

namespace GamePlay.ComponentSystems
{
    public class EffectComponent : BaseComponent, IEffector
    {
        [Serializable]
        private class EffectEntry
        {
            public EffectType Type = EffectType.None;

            [Header("VFX")]
            public GameObject VfxPrefab;
            public bool ParentToTarget = true;
            public Vector3 VfxScale = Vector3.one;

            [Header("SFX (Optional)")]
            public AudioClip SfxClip;
            public bool LoopSfx;
            [Range(0f, 1f)] public float SfxVolume = 1f;

            [Header("Timing")]
            [Tooltip("If > 0 then onComplete is invoked after this delay.")]
            public float WaitForAction = 0.5f;

            [Min(1)] public int MaxVfxPerFrame = 3;
        }

        [Header("Effects List (Serializable, Luna-safe)")]
        [SerializeField] private List<EffectEntry> effects = new List<EffectEntry>();

        private EffectEntry[] _runtime;
        private static readonly Dictionary<int, ParticleSystem[]> s_particleSystemsCache = new Dictionary<int, ParticleSystem[]>(128);
        private static readonly Dictionary<int, float> s_vfxLifetimeCache = new Dictionary<int, float>(64);
        private static readonly List<int> s_destroyedParticleCacheKeys = new List<int>(32);
        private static readonly Dictionary<int, bool> s_uiVfxPrefabCache = new Dictionary<int, bool>(64);
        private static readonly Dictionary<int, int> s_vfxSpawnCountsThisFrame = new Dictionary<int, int>(64);
        private static int s_vfxSpawnFrame = -1;
        private bool _cacheBuilt;
        private EffectType _activeLoopingEffectType = EffectType.None;
        private AudioClip _activeLoopingClip;
        private float[] _lastPlayTimes;

        [Header("Audio (Optional)")]
        [SerializeField] private AudioSource audioSource;
#if UNITY_EDITOR
        [SerializeField] private bool warnIfNoAudioRouteInEditor = false;
        private bool _warnedMissingAudioRoute;
#endif

        protected override void Awake()
        {
            base.Awake();
            ResolveAudioSource(logIfMissingInEditor: false);
            BuildCache();
        }

        private void OnDisable()
        {
            StopActiveLoopingSfx();
        }

        public override void Initialize()
        {
            base.Initialize();
            if (audioSource == null)
                ResolveAudioSource(logIfMissingInEditor: false);

            if (!_cacheBuilt)
                BuildCache();
        }

        public override void Dispose()
        {
            base.Dispose();

            DOTween.Kill(this);

            StopActiveLoopingSfx();
        }

        private void ResolveAudioSource(bool logIfMissingInEditor)
        {
            if (audioSource != null) return;

            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = GetComponentInChildren<AudioSource>(true);

#if UNITY_EDITOR
            if (!logIfMissingInEditor) return;
            if (Application.isPlaying) return;
            if (!warnIfNoAudioRouteInEditor) return;
            if (_warnedMissingAudioRoute) return;

            if (audioSource == null)
            {
                _warnedMissingAudioRoute = true;
                Debug.LogWarning($"[EffectComponent] {name} has no AudioSource for SFX playback.");
            }
#endif
        }

        private AudioSource ResolveOrCreateAudioSource()
        {
            if (audioSource != null)
            {
                return audioSource;
            }

            // Fallback: Thử tìm component AudioSource gắn trên object hoặc các child
            ResolveAudioSource(logIfMissingInEditor: false);
            if (audioSource != null)
            {
                return audioSource;
            }

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            return audioSource;
        }

        private void BuildCache()
        {
            if (_cacheBuilt)
                return;

            _cacheBuilt = true;
            if (effects == null) return;

            int maxTypeIndex = -1;
            for (int i = 0; i < effects.Count; i++)
            {
                var effect = effects[i];
                if (effect == null || effect.Type == EffectType.None) continue;
                maxTypeIndex = Mathf.Max(maxTypeIndex, (int)effect.Type);
            }

            // Empty EffectComponents are common on legacy prefabs. Keep them inert instead
            // of allocating two fixed-size arrays for every pooled instance.
            if (maxTypeIndex < 0) return;

            _runtime = new EffectEntry[maxTypeIndex + 1];
            _lastPlayTimes = new float[maxTypeIndex + 1];
            for (int i = 0; i < effects.Count; i++)
            {
                var effect = effects[i];
                if (effect == null) continue;
                if (effect.Type == EffectType.None) continue;

                int index = (int)effect.Type;
                if (index >= 0 && index < _runtime.Length)
                {
                    _runtime[index] = effect;
                }
            }
        }

        public void PlayEffect(
            EffectType effectType,
            Vector3 position = default,
            Quaternion rotation = default,
            Transform parent = null,
            float waitForAction = 0.5f,
            Action onComplete = null)
        {
            try
            {
                if (!_cacheBuilt)
                    BuildCache();

                int typeIndex = (int)effectType;
                bool hasEntry = _runtime != null && typeIndex >= 0 && typeIndex < _runtime.Length && _runtime[typeIndex] != null;
                if (!hasEntry && onComplete == null)
                {
                    return;
                }

                EnsureLastPlayTimeCapacity(typeIndex);
                if (typeIndex >= 0 && typeIndex < _lastPlayTimes.Length)
                {
                    float lastTime = _lastPlayTimes[typeIndex];
                    if (Time.time - lastTime < 0.05f)
                    {
                        // Rapid fire block
                        if (onComplete != null)
                        {
                            if (waitForAction <= 0f) onComplete.Invoke();

                        }
                        return;
                    }
                    _lastPlayTimes[typeIndex] = Time.time;
                }

                EffectEntry entry = hasEntry ? _runtime[typeIndex] : null;
                if (hasEntry)
                {
                    ExecuteEffect(effectType, entry, position, rotation, parent);

                    if (waitForAction <= 0f)
                        waitForAction = entry.WaitForAction;
                }

                if (!hasEntry && onComplete == null)
                {
                    return;
                }

                if (onComplete == null)
                {
                    return;
                }

                if (waitForAction <= 0f)
                {
                    onComplete?.Invoke();
                    return;
                }

                DOVirtual.DelayedCall(waitForAction, () => { onComplete?.Invoke(); }, false).SetId(this);
            }
            catch
            {
                // Keep playable flow safe.
            }
        }

        private void EnsureLastPlayTimeCapacity(int typeIndex)
        {
            if (typeIndex < 0) return;
            if (_lastPlayTimes != null && typeIndex < _lastPlayTimes.Length) return;

            int currentLength = _lastPlayTimes != null ? _lastPlayTimes.Length : 0;
            Array.Resize(ref _lastPlayTimes, Mathf.Max(currentLength, typeIndex + 1));
        }


        public System.Collections.Generic.List<GameObject> GetVfxPrefabs()
        {
            var list = new System.Collections.Generic.List<GameObject>();
            CollectVfxPrefabs(list);
            return list;
        }

        public void CollectVfxPrefabs(List<GameObject> results)
        {
            if (results == null || effects == null) return;

            for (int i = 0; i < effects.Count; i++)
            {
                var effect = effects[i];
                if (effect != null && effect.VfxPrefab != null)
                {
                    results.Add(effect.VfxPrefab);
                }
            }
        }

        private static GameObject SafePoolGet(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
        {
            if (prefab == null) return null;

            try
            {
                // Use Spawn to ensure it instantiates if pool is empty
                return PoolSystem.Spawn(prefab.transform, position, rotation, parent)?.gameObject;
            }
            catch
            {
                return null;
            }
        }

        public void StopEffect(EffectType effectType)
        {
            if (effectType == EffectType.None)
            {
                return;
            }

            if (_activeLoopingEffectType != effectType)
            {
                return;
            }

            StopActiveLoopingSfx();
        }

        private void ExecuteEffect(EffectType effectType, EffectEntry entry, Vector3 position, Quaternion rotation, Transform parent)
        {
            PlayVfx(effectType, entry, position, rotation, parent);

            if (entry.SfxClip == null) return;

            if (entry.LoopSfx)
            {
                var loopAudioSource = ResolveOrCreateAudioSource();
                if (loopAudioSource == null)
                {
                    return;
                }

                if (_activeLoopingEffectType == effectType &&
                    _activeLoopingClip == entry.SfxClip &&
                    loopAudioSource.isPlaying &&
                    loopAudioSource.loop)
                {
                    return;
                }

                StopActiveLoopingSfx();
                loopAudioSource.clip = entry.SfxClip;
                loopAudioSource.loop = true;
                loopAudioSource.volume = Mathf.Clamp01(entry.SfxVolume);
                loopAudioSource.Play();
                _activeLoopingEffectType = effectType;
                _activeLoopingClip = entry.SfxClip;
                return;
            }

            float sfxVolume = Mathf.Clamp01(entry.SfxVolume);
            SoundManager.Instance?.PlayOneShot(entry.SfxClip, sfxVolume);
        }

        private void PlayVfx(EffectType effectType, EffectEntry entry, Vector3 position, Quaternion rotation, Transform parent)
        {
            if (entry == null || entry.VfxPrefab == null)
            {
                return;
            }

            if (!CanSpawnVfxThisFrame(entry.VfxPrefab, entry.MaxVfxPerFrame))
            {
                return;
            }

            if (!PooledVfxLifetimeScheduler.CanSchedule())
            {
                return;
            }

            GameObject vfx = null;
            try
            {
                bool isUiVfx = IsUiVfxPrefab(entry.VfxPrefab);
                Transform targetParent = ResolveVfxParent(effectType, entry, parent, isUiVfx);
                vfx = SafePoolGet(entry.VfxPrefab, position, rotation, targetParent);
                if (vfx == null)
                {
                    return;
                }

                vfx.transform.localScale = entry.VfxScale;

                var particles = GetCachedParticleSystems(vfx);
                if (particles == null || particles.Length == 0)
                {
                    vfx.transform.Despawn();
                    return;
                }

                float lifeTime = GetParticleLifetime(entry.VfxPrefab, vfx);
                PlayParticles(particles);

                PooledVfxLifetimeScheduler.Schedule(vfx, Mathf.Max(0.1f, lifeTime));
            }
            catch
            {
                if (vfx != null && vfx.activeSelf)
                {
                    vfx.transform.Despawn();
                }

                // VFX setup is non-critical; keep SFX/gameplay flow alive.
            }
        }

        private static bool CanSpawnVfxThisFrame(GameObject prefab, int frameCap)
        {
            if (prefab == null)
            {
                return true;
            }

            // Keep a hard safety ceiling for legacy scene overrides while respecting
            // lower Inspector limits used by expensive hit/upgrade effects.
            frameCap = frameCap > 0 ? Mathf.Min(frameCap, 3) : 3;

            int frame = Time.frameCount;
            if (s_vfxSpawnFrame != frame)
            {
                s_vfxSpawnFrame = frame;
                s_vfxSpawnCountsThisFrame.Clear();
            }

            int prefabId = prefab.GetInstanceID();
            s_vfxSpawnCountsThisFrame.TryGetValue(prefabId, out int count);
            if (count >= frameCap)
            {
                return false;
            }

            s_vfxSpawnCountsThisFrame[prefabId] = count + 1;
            return true;
        }

        private Transform ResolveVfxParent(EffectType effectType, EffectEntry entry, Transform parent, bool isUiVfx)
        {
            if (entry.ParentToTarget)
            {
                // [FIX] Force Hit, Break, and Die VFX to world space so they don't disappear if target dies.
                if (effectType == EffectType.Hit || effectType == EffectType.Break || effectType == EffectType.Die)
                {
                    if (!isUiVfx)
                    {
                        return null; // Force world space
                    }
                }

                return parent != null ? parent : CacheTransform;
            }

            if (!isUiVfx)
            {
                return null;
            }

            return ResolveCanvasTransform(parent) ?? ResolveCanvasTransform(CacheTransform);
        }

        private static Transform ResolveCanvasTransform(Transform source)
        {
            if (source == null)
            {
                return null;
            }

            var canvas = source.GetComponentInParent<Canvas>();
            return canvas != null ? canvas.transform : null;
        }

        private static bool IsUiVfxPrefab(GameObject prefab)
        {
            if (prefab == null)
            {
                return false;
            }

            int key = prefab.GetInstanceID();
            if (s_uiVfxPrefabCache.TryGetValue(key, out bool cached))
            {
                return cached;
            }

            cached = prefab.transform is RectTransform ||
                     prefab.GetComponentInChildren<CanvasRenderer>(true) != null;
            s_uiVfxPrefabCache[key] = cached;
            return cached;
        }

        private static void PlayParticles(ParticleSystem[] particles)
        {
            for (int i = 0; i < particles.Length; i++)
            {
                var ps = particles[i];
                if (ps == null) continue;
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ps.Play(true);
            }
        }

        private void StopActiveLoopingSfx()
        {
            if (audioSource != null)
            {
                if (_activeLoopingEffectType != EffectType.None &&
                    audioSource.isPlaying &&
                    audioSource.loop)
                {
                    audioSource.Stop();
                }

                if (audioSource.loop)
                {
                    audioSource.loop = false;
                }

                if (_activeLoopingClip != null && audioSource.clip == _activeLoopingClip)
                {
                    audioSource.clip = null;
                }
            }

            _activeLoopingEffectType = EffectType.None;
            _activeLoopingClip = null;
        }

        private static ParticleSystem[] GetCachedParticleSystems(GameObject vfxObject)
        {
            if (vfxObject == null) return null;

            int key = vfxObject.GetInstanceID();
            if (s_particleSystemsCache.TryGetValue(key, out var cached) && cached != null)
                return cached;

            cached = vfxObject.GetComponentsInChildren<ParticleSystem>(true);
            s_particleSystemsCache[key] = cached;
            return cached;
        }

        public static void CleanupDestroyedRuntimeCaches()
        {
            s_destroyedParticleCacheKeys.Clear();
            foreach (var pair in s_particleSystemsCache)
            {
                ParticleSystem[] particles = pair.Value;
                bool hasLiveParticle = false;
                if (particles != null)
                {
                    for (int index = 0; index < particles.Length; index++)
                    {
                        if (particles[index] != null)
                        {
                            hasLiveParticle = true;
                            break;
                        }
                    }
                }

                if (!hasLiveParticle)
                {
                    s_destroyedParticleCacheKeys.Add(pair.Key);
                }
            }

            for (int index = 0; index < s_destroyedParticleCacheKeys.Count; index++)
            {
                s_particleSystemsCache.Remove(s_destroyedParticleCacheKeys[index]);
            }
        }

        private static float GetParticleLifetime(GameObject prefab, GameObject vfxObject)
        {
            int prefabId = prefab != null ? prefab.GetInstanceID() : 0;
            if (prefabId != 0 && s_vfxLifetimeCache.TryGetValue(prefabId, out float cachedLifetime))
            {
                return cachedLifetime;
            }

            var particleSystems = GetCachedParticleSystems(vfxObject);
            if (particleSystems == null || particleSystems.Length == 0) return 0f;

            float maxLifetime = 0f;
            for (int i = 0; i < particleSystems.Length; i++)
            {
                var ps = particleSystems[i];
                if (ps == null) continue;

                var main = ps.main;
                float duration = main.duration;
                float startLifetime = 0f;

                switch (main.startLifetime.mode)
                {
                    case ParticleSystemCurveMode.Constant:
                        startLifetime = main.startLifetime.constant;
                        break;
                    case ParticleSystemCurveMode.TwoConstants:
                        startLifetime = main.startLifetime.constantMax;
                        break;
                    case ParticleSystemCurveMode.Curve:
                    case ParticleSystemCurveMode.TwoCurves:
                        startLifetime = main.startLifetime.curveMultiplier;
                        break;
                }

                float lifeTime = duration + startLifetime;
                if (lifeTime > maxLifetime)
                    maxLifetime = lifeTime;
            }

            if (prefabId != 0)
            {
                s_vfxLifetimeCache[prefabId] = maxLifetime;
            }

            return maxLifetime;
        }
    }
}
