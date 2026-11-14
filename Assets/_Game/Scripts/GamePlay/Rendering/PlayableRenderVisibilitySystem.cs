using System.Collections.Generic;
using GamePlay.Items;
using OptimizedFeature.Scripts;
using UnityEngine;

namespace GamePlay.Rendering
{
    [DisallowMultipleComponent]
    public sealed class PlayableRenderVisibilitySystem : MonoBehaviour
    {
        private const float RefreshInterval = 0.3f;
        private const float AheadDistance = 210f;
        private const float BehindDistance = 20f;

        private struct RendererState
        {
            public Renderer Renderer;
            public VAT_RenderComponent VatRenderer;
            public bool WasEnabled;
        }

        private struct ItemEntry
        {
            public Transform Anchor;
            public Vector3 LocalBoundsCenter;
            public float LocalBoundsRadius;
            public RendererState[] Renderers;
            public ParticleSystem[] Particles;
            public bool[] ParticlesWerePlaying;
            public Animator[] Animators;
            public bool[] AnimatorsWereEnabled;
            public AudioSource[] AudioSources;
            public bool[] AudioSourcesWerePlaying;
            public bool IsVisible;
        }

        private static readonly Animator[] EmptyAnimators = new Animator[0];
        private readonly List<ItemEntry> _itemEntries = new List<ItemEntry>(256);
        [SerializeField, Range(4, 64)] private int visibilityChecksPerFrame = 16;
        private Camera _camera;
        private Transform _focus;
        private float _nextRefreshTime;
        private int _refreshCursor;
        private bool _refreshPassActive;

        public void Configure(Camera camera, Transform focus, IList<ItemUnit> items)
        {
            SetAllVisible();
            ReleaseExternalCullingOwnership();
            _camera = camera;
            _focus = focus;
            _itemEntries.Clear();
            _nextRefreshTime = 0f;
            _refreshCursor = 0;
            _refreshPassActive = false;

            if (items == null)
            {
                return;
            }

            for (int itemIndex = 0; itemIndex < items.Count; itemIndex++)
            {
                ItemUnit item = items[itemIndex];
                if (item == null)
                {
                    continue;
                }

                Renderer[] renderers = item.GetComponentsInChildren<Renderer>(true);
                var states = new List<RendererState>(renderers.Length);
                Bounds worldBounds = default;
                bool hasBounds = false;
                for (int rendererIndex = 0; rendererIndex < renderers.Length; rendererIndex++)
                {
                    Renderer renderer = renderers[rendererIndex];
                    if (renderer == null)
                    {
                        continue;
                    }

                    var vatRenderer = renderer.GetComponent<VAT_RenderComponent>();
                    if (vatRenderer != null)
                    {
                        vatRenderer.SetExternalCullingOwner(true);
                    }

                    if (hasBounds)
                    {
                        worldBounds.Encapsulate(renderer.bounds);
                    }
                    else
                    {
                        worldBounds = renderer.bounds;
                        hasBounds = true;
                    }

                    states.Add(new RendererState
                    {
                        Renderer = renderer,
                        VatRenderer = vatRenderer,
                        WasEnabled = vatRenderer != null ? true : renderer.enabled
                    });
                }

                if (states.Count > 0)
                {
                    ParticleSystem[] particles = item.GetComponentsInChildren<ParticleSystem>(true);
                    bool[] particlesWerePlaying = new bool[particles.Length];
                    for (int particleIndex = 0; particleIndex < particles.Length; particleIndex++)
                    {
                        particlesWerePlaying[particleIndex] = particles[particleIndex] != null && particles[particleIndex].isPlaying;
                    }

                    bool isBossItem = item is GamePlay.Enemies.BossUnit || item.EntityType == GamePlay.Entities.EntityType.Boss;
                    Animator[] animators = isBossItem ? EmptyAnimators : item.GetComponentsInChildren<Animator>(true);
                    bool[] animatorsWereEnabled = new bool[animators.Length];
                    for (int animatorIndex = 0; animatorIndex < animators.Length; animatorIndex++)
                    {
                        animatorsWereEnabled[animatorIndex] = animators[animatorIndex] != null && animators[animatorIndex].enabled;
                    }

                    AudioSource[] audioSources = item.GetComponentsInChildren<AudioSource>(true);
                    bool[] audioSourcesWerePlaying = new bool[audioSources.Length];
                    for (int audioIndex = 0; audioIndex < audioSources.Length; audioIndex++)
                    {
                        audioSourcesWerePlaying[audioIndex] = audioSources[audioIndex] != null && audioSources[audioIndex].isPlaying;
                    }

                    _itemEntries.Add(new ItemEntry
                    {
                        Anchor = item.transform,
                        LocalBoundsCenter = hasBounds
                            ? item.transform.InverseTransformPoint(worldBounds.center)
                            : Vector3.zero,
                        LocalBoundsRadius = hasBounds
                            ? WorldRadiusToLocal(item.transform, worldBounds.extents.magnitude)
                            : 0.5f,
                        Renderers = states.ToArray(),
                        Particles = particles,
                        ParticlesWerePlaying = particlesWerePlaying,
                        Animators = animators,
                        AnimatorsWereEnabled = animatorsWereEnabled,
                        AudioSources = audioSources,
                        AudioSourcesWerePlaying = audioSourcesWerePlaying,
                        IsVisible = true // default
                    });
                }
            }

            RefreshVisibilityImmediate();
        }

        private void Update()
        {
            if (!GameplayManager.IsGameStarted || _focus == null)
            {
                return;
            }

            if (!_refreshPassActive)
            {
                if (Time.time < _nextRefreshTime)
                {
                    return;
                }

                _refreshPassActive = true;
                _refreshCursor = 0;
            }

            ProcessVisibilityBudget(Mathf.Max(4, visibilityChecksPerFrame));
        }

        private void OnDisable()
        {
            SetAllVisible();
            ReleaseExternalCullingOwnership();
        }

        private void RefreshVisibilityImmediate()
        {
            _nextRefreshTime = Time.time + RefreshInterval;
            if (_focus == null)
            {
                return;
            }

            Vector3 focusPosition = _focus.position;
            Vector3 forward = _focus.forward;

            for (int index = _itemEntries.Count - 1; index >= 0; index--)
            {
                ItemEntry entry = _itemEntries[index];
                if (entry.Anchor == null)
                {
                    RemoveAtSwapBack(index);
                    continue;
                }

                ApplyVisibility(ref entry, focusPosition, forward);
                _itemEntries[index] = entry;
            }

            _refreshCursor = 0;
            _refreshPassActive = false;
        }

        private void ProcessVisibilityBudget(int budget)
        {
            Vector3 focusPosition = _focus.position;
            Vector3 forward = _focus.forward;
            int processed = 0;

            while (_refreshCursor < _itemEntries.Count && processed < budget)
            {
                ItemEntry entry = _itemEntries[_refreshCursor];
                processed++;
                if (entry.Anchor == null)
                {
                    RemoveAtSwapBack(_refreshCursor);
                    continue;
                }

                ApplyVisibility(ref entry, focusPosition, forward);
                _itemEntries[_refreshCursor] = entry;
                _refreshCursor++;
            }

            if (_refreshCursor < _itemEntries.Count)
            {
                return;
            }

            _refreshCursor = 0;
            _refreshPassActive = false;
            _nextRefreshTime = Time.time + RefreshInterval;
        }

        private void ApplyVisibility(ref ItemEntry entry, Vector3 focusPosition, Vector3 forward)
        {
            float forwardDistance = Vector3.Dot(entry.Anchor.position - focusPosition, forward);
            bool shouldBeVisible = forwardDistance >= -BehindDistance && forwardDistance <= AheadDistance;

            if (shouldBeVisible && _camera != null)
            {
                Vector3 worldCenter = entry.Anchor.TransformPoint(entry.LocalBoundsCenter);
                Vector3 viewportCenter = _camera.WorldToViewportPoint(worldCenter);
                if (viewportCenter.z < 0f)
                {
                    shouldBeVisible = false;
                }
                else
                {
                    Vector3 scale = entry.Anchor.lossyScale;
                    float maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
                    float margin = entry.LocalBoundsRadius * maxScale / Mathf.Max(0.1f, viewportCenter.z);
                    shouldBeVisible = viewportCenter.x >= -margin && viewportCenter.x <= 1f + margin &&
                                      viewportCenter.y >= -margin && viewportCenter.y <= 1f + margin;
                }
            }

            if (entry.IsVisible == shouldBeVisible)
            {
                return;
            }

            entry.IsVisible = shouldBeVisible;
            for (int rIndex = 0; rIndex < entry.Renderers.Length; rIndex++)
            {
                RendererState rState = entry.Renderers[rIndex];
                if (rState.Renderer == null) continue;

                bool targetVisible = shouldBeVisible && rState.WasEnabled;
                if (rState.VatRenderer != null)
                {
                    rState.VatRenderer.SetExternalVisibility(targetVisible);
                }
                else
                {
                    rState.Renderer.enabled = targetVisible;
                }
            }

            SetParticleVisibility(ref entry, shouldBeVisible);
            SetAnimatorVisibility(ref entry, shouldBeVisible);
            SetAudioVisibility(ref entry, shouldBeVisible);
        }

        private static void SetParticleVisibility(ref ItemEntry entry, bool visible)
        {
            for (int i = 0; i < entry.Particles.Length; i++)
            {
                ParticleSystem particle = entry.Particles[i];
                if (particle == null) continue;

                if (!visible)
                {
                    entry.ParticlesWerePlaying[i] = particle.isPlaying;
                    if (entry.ParticlesWerePlaying[i]) particle.Pause(false);
                }
                else if (entry.ParticlesWerePlaying[i] && !particle.isPlaying)
                {
                    particle.Play(false);
                }
            }
        }

        private static void SetAnimatorVisibility(ref ItemEntry entry, bool visible)
        {
            for (int i = 0; i < entry.Animators.Length; i++)
            {
                Animator animator = entry.Animators[i];
                if (animator == null) continue;

                if (animator.cullingMode == AnimatorCullingMode.AlwaysAnimate)
                {
                    continue;
                }

                if (!visible)
                {
                    entry.AnimatorsWereEnabled[i] = animator.enabled;
                    animator.enabled = false;
                }
                else
                {
                    bool wasEnabled = entry.AnimatorsWereEnabled[i];
                    if (!animator.enabled && wasEnabled)
                    {
                        animator.enabled = true;
                        var animComp = animator.GetComponentInParent<GamePlay.AnimationSystems.AnimationComponent>();
                        if (animComp != null)
                        {
                            animComp.ReplayCurrentAnimation();
                        }
                    }
                }
            }
        }

        private static void SetAudioVisibility(ref ItemEntry entry, bool visible)
        {
            for (int i = 0; i < entry.AudioSources.Length; i++)
            {
                AudioSource source = entry.AudioSources[i];
                if (source == null) continue;

                if (!visible)
                {
                    entry.AudioSourcesWerePlaying[i] = source.isPlaying;
                    if (entry.AudioSourcesWerePlaying[i]) source.Pause();
                }
                else if (entry.AudioSourcesWerePlaying[i] && !source.isPlaying)
                {
                    source.UnPause();
                }
            }
        }

        private void SetAllVisible()
        {
            for (int index = 0; index < _itemEntries.Count; index++)
            {
                ItemEntry entry = _itemEntries[index];
                if (entry.IsVisible) continue;

                for (int rIndex = 0; rIndex < entry.Renderers.Length; rIndex++)
                {
                    RendererState rState = entry.Renderers[rIndex];
                    if (rState.Renderer != null)
                    {
                        if (rState.VatRenderer != null)
                        {
                            rState.VatRenderer.SetExternalVisibility(true);
                        }
                        else
                        {
                            rState.Renderer.enabled = rState.WasEnabled;
                        }
                    }
                }

                SetParticleVisibility(ref entry, true);
                SetAnimatorVisibility(ref entry, true);
                SetAudioVisibility(ref entry, true);
                entry.IsVisible = true;
                _itemEntries[index] = entry;
            }
        }

        private void ReleaseExternalCullingOwnership()
        {
            for (int entryIndex = 0; entryIndex < _itemEntries.Count; entryIndex++)
            {
                RendererState[] renderers = _itemEntries[entryIndex].Renderers;
                if (renderers == null) continue;

                for (int rendererIndex = 0; rendererIndex < renderers.Length; rendererIndex++)
                {
                    VAT_RenderComponent vatRenderer = renderers[rendererIndex].VatRenderer;
                    if (vatRenderer != null)
                    {
                        vatRenderer.SetExternalCullingOwner(false);
                    }
                }
            }
        }

        private static float WorldRadiusToLocal(Transform anchor, float worldRadius)
        {
            Vector3 scale = anchor.lossyScale;
            float maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            return worldRadius / Mathf.Max(0.0001f, maxScale);
        }

        private void RemoveAtSwapBack(int index)
        {
            int lastIndex = _itemEntries.Count - 1;
            if (index != lastIndex)
            {
                _itemEntries[index] = _itemEntries[lastIndex];
            }

            _itemEntries.RemoveAt(lastIndex);
        }
    }
}
