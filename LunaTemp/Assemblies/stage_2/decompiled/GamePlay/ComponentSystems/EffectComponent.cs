using System;
using System.Collections;
using System.Collections.Generic;
using GamePlay.Effects;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public class EffectComponent : BaseComponent, IEffector, IComponent
	{
		[Serializable]
		private class EffectEntry
		{
			public EffectType Type = EffectType.None;

			[Header("VFX")]
			public GameObject VfxPrefab;

			public bool ParentToTarget = true;

			[Header("SFX (Optional)")]
			public AudioClip SfxClip;

			[Header("Timing")]
			[Tooltip("If > 0 then onComplete is invoked after this delay.")]
			public float WaitForAction = 0.5f;
		}

		[Header("Effects List (Serializable, Luna-safe)")]
		[SerializeField]
		private List<EffectEntry> effects = new List<EffectEntry>();

		private readonly Dictionary<EffectType, EffectEntry> _runtime = new Dictionary<EffectType, EffectEntry>();

		private static readonly Dictionary<int, TimedAutoDisable> s_timedAutoDisableCache = new Dictionary<int, TimedAutoDisable>(128);

		private static readonly Dictionary<int, ParticleSystem[]> s_particleSystemsCache = new Dictionary<int, ParticleSystem[]>(128);

		private Coroutine _waitRoutine;

		private bool _cacheBuilt;

		[Header("Audio (Optional)")]
		[SerializeField]
		private AudioSource audioSource;

		[SerializeField]
		private bool useGlobalSoundManagerFallback = true;

		protected override void Awake()
		{
			base.Awake();
			ResolveAudioSource(false);
			BuildCache();
		}

		public override void Initialize()
		{
			base.Initialize();
			ResolveAudioSource(false);
			BuildCache();
		}

		public override void Dispose()
		{
			base.Dispose();
			if (_waitRoutine != null)
			{
				StopCoroutine(_waitRoutine);
				_waitRoutine = null;
			}
			_runtime.Clear();
			_cacheBuilt = false;
		}

		private void ResolveAudioSource(bool logIfMissingInEditor)
		{
			if (!(audioSource != null))
			{
				audioSource = GetComponent<AudioSource>();
				if (audioSource == null)
				{
					audioSource = GetComponentInChildren<AudioSource>(true);
				}
			}
		}

		private void BuildCache()
		{
			_runtime.Clear();
			_cacheBuilt = true;
			if (effects == null)
			{
				return;
			}
			for (int i = 0; i < effects.Count; i++)
			{
				EffectEntry effect = effects[i];
				if (effect != null && effect.Type != 0)
				{
					_runtime[effect.Type] = effect;
				}
			}
		}

		public void PlayEffect(EffectType effectType, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), Transform parent = null, float waitForAction = 0.5f, Action onComplete = null)
		{
			try
			{
				if (!_cacheBuilt)
				{
					BuildCache();
				}
				if (_runtime.TryGetValue(effectType, out var entry) && entry != null)
				{
					ExecuteEffect(entry, position, rotation, parent);
					if (waitForAction <= 0f)
					{
						waitForAction = entry.WaitForAction;
					}
				}
				else if (onComplete == null)
				{
					return;
				}
				if (onComplete != null)
				{
					if (_waitRoutine != null)
					{
						StopCoroutine(_waitRoutine);
						_waitRoutine = null;
					}
					if (waitForAction <= 0f)
					{
						onComplete?.Invoke();
					}
					else
					{
						_waitRoutine = StartCoroutine(WaitThenCallback(waitForAction, onComplete));
					}
				}
			}
			catch
			{
			}
		}

		private IEnumerator WaitThenCallback(float seconds, Action onComplete)
		{
			yield return new WaitForSeconds(seconds);
			_waitRoutine = null;
			onComplete?.Invoke();
		}

		private void ExecuteEffect(EffectEntry entry, Vector3 position, Quaternion rotation, Transform parent)
		{
			if (entry.VfxPrefab != null)
			{
				Transform targetParent = null;
				if (entry.ParentToTarget)
				{
					targetParent = ((parent != null) ? parent : CacheTransform);
				}
				bool canPool = PoolManager.Instance != null && HasParticleSystems(entry.VfxPrefab);
				GameObject vfx = (canPool ? PoolManager.Instance.Get(entry.VfxPrefab) : UnityEngine.Object.Instantiate(entry.VfxPrefab));
				if (vfx != null)
				{
					vfx.transform.SetParent(targetParent, false);
					vfx.transform.position = position;
					vfx.transform.rotation = rotation;
					vfx.SetActive(true);
					if (canPool)
					{
						float lifeTime = GetParticleLifetime(vfx);
						if (lifeTime > 0f)
						{
							GetOrAddTimedAutoDisable(vfx)?.Play(lifeTime);
						}
					}
				}
			}
			if (!(entry.SfxClip == null))
			{
				if (audioSource != null)
				{
					audioSource.PlayOneShot(entry.SfxClip);
				}
				else if (useGlobalSoundManagerFallback && MonoSingleton<SoundManager>.Instance != null)
				{
					MonoSingleton<SoundManager>.Instance.PlayOneShot(entry.SfxClip);
				}
			}
		}

		private static TimedAutoDisable GetOrAddTimedAutoDisable(GameObject vfxObject)
		{
			if (vfxObject == null)
			{
				return null;
			}
			int key = vfxObject.GetInstanceID();
			if (s_timedAutoDisableCache.TryGetValue(key, out var cached) && cached != null)
			{
				return cached;
			}
			if (!vfxObject.TryGetComponent<TimedAutoDisable>(out cached))
			{
				cached = vfxObject.AddComponent<TimedAutoDisable>();
			}
			s_timedAutoDisableCache[key] = cached;
			return cached;
		}

		private static bool HasParticleSystems(GameObject vfxObject)
		{
			ParticleSystem[] particleSystems = GetCachedParticleSystems(vfxObject);
			return particleSystems != null && particleSystems.Length != 0;
		}

		private static ParticleSystem[] GetCachedParticleSystems(GameObject vfxObject)
		{
			if (vfxObject == null)
			{
				return null;
			}
			int key = vfxObject.GetInstanceID();
			if (s_particleSystemsCache.TryGetValue(key, out var cached) && cached != null)
			{
				return cached;
			}
			cached = vfxObject.GetComponentsInChildren<ParticleSystem>(true);
			s_particleSystemsCache[key] = cached;
			return cached;
		}

		private static float GetParticleLifetime(GameObject vfxObject)
		{
			ParticleSystem[] particleSystems = GetCachedParticleSystems(vfxObject);
			if (particleSystems == null || particleSystems.Length == 0)
			{
				return 0f;
			}
			float maxLifetime = 0f;
			foreach (ParticleSystem ps in particleSystems)
			{
				if (!(ps == null))
				{
					ParticleSystem.MainModule main = ps.main;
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
					{
						maxLifetime = lifeTime;
					}
				}
			}
			return maxLifetime;
		}
	}
}
