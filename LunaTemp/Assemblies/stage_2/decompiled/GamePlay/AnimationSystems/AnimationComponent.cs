using System;
using System.Collections;
using System.Collections.Generic;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace GamePlay.AnimationSystems
{
	public class AnimationComponent : BaseComponent, IAnimator, IComponent
	{
		[Serializable]
		private struct AnimationMapping
		{
			public AnimationType Type;

			[Tooltip("Tên state trong Animator (vd: Idle, Run, Attack, Jump...)")]
			public string StateName;

			[Tooltip("CrossFade time (0 = dùng Play ngay)")]
			public float CrossFadeTime;
		}

		[Header("Animator")]
		[SerializeField]
		private Animator animator;

		[Header("Mappings")]
		[SerializeField]
		private List<AnimationMapping> mappings = new List<AnimationMapping>();

		[SerializeField]
		[Min(0f)]
		private float defaultCrossFadeTime = 0.08f;

		private readonly Dictionary<AnimationType, AnimationMapping> _cache = new Dictionary<AnimationType, AnimationMapping>();

		private readonly Dictionary<AnimationType, string> _fallbackStateCache = new Dictionary<AnimationType, string>();

		private readonly Dictionary<AnimationType, int> _stateHashCache = new Dictionary<AnimationType, int>();

		private readonly Dictionary<AnimationType, float> _clipLengthCache = new Dictionary<AnimationType, float>();

		private Coroutine _waitRoutine;

		private static readonly AnimationType[] s_animationTypes = (AnimationType[])Enum.GetValues(typeof(AnimationType));

		private static readonly Dictionary<int, Dictionary<AnimationType, string>> s_controllerFallbackCache = new Dictionary<int, Dictionary<AnimationType, string>>(16);

		private static readonly int HASH_MultiplierSpeed = Animator.StringToHash("AnimMultiplierSpeed");

		protected override void Awake()
		{
			base.Awake();
			ValidateAnimator();
			BuildCache();
		}

		private void ValidateAnimator()
		{
			if (!(animator == null))
			{
			}
		}

		private void BuildCache()
		{
			_cache.Clear();
			_fallbackStateCache.Clear();
			_stateHashCache.Clear();
			_clipLengthCache.Clear();
			if (mappings == null)
			{
				return;
			}
			for (int i = 0; i < mappings.Count; i++)
			{
				AnimationMapping j = mappings[i];
				if (!string.IsNullOrEmpty(j.StateName))
				{
					_cache[j.Type] = j;
				}
			}
		}

		public override void Initialize()
		{
			base.Initialize();
			if (animator == null)
			{
				ValidateAnimator();
			}
			WarmupControllerFallbackCache();
			WarmupStateHashCache();
			UpdateMultiplierSpeed(1f);
		}

		public void PlayAnimation(AnimationType animationType, float waitForAction = 0.5f, Action onComplete = null)
		{
			if (animator != null)
			{
				if (_cache.TryGetValue(animationType, out var i))
				{
					int stateHash2 = GetOrCreateStateHash(animationType, i.StateName);
					animator.Play(stateHash2, 0, 0f);
				}
				else
				{
					string targetState = ResolveFallbackStateName(animationType);
					int stateHash = GetOrCreateStateHash(animationType, targetState);
					animator.Play(stateHash, 0, 0f);
				}
			}
			if (onComplete != null)
			{
				if (_waitRoutine != null)
				{
					StopCoroutine(_waitRoutine);
				}
				if (waitForAction <= 0f)
				{
					onComplete();
					_waitRoutine = null;
				}
				else
				{
					_waitRoutine = StartCoroutine(WaitThen(waitForAction, onComplete));
				}
			}
		}

		public void UpdateMultiplierSpeed(float amount)
		{
			if (!(animator == null))
			{
				animator.SetFloat(HASH_MultiplierSpeed, amount);
			}
		}

		public float GetAnimationClipLength(AnimationType animationType)
		{
			if (_clipLengthCache.TryGetValue(animationType, out var cached))
			{
				return cached;
			}
			float length = ComputeAnimationClipLength(animationType);
			_clipLengthCache[animationType] = length;
			return length;
		}

		private IEnumerator WaitThen(float t, Action onComplete)
		{
			if (t > 0f)
			{
				yield return new WaitForSeconds(t);
			}
			onComplete?.Invoke();
			_waitRoutine = null;
		}

		private string ResolveFallbackStateName(AnimationType animationType)
		{
			if (_fallbackStateCache.TryGetValue(animationType, out var cachedState) && !string.IsNullOrEmpty(cachedState))
			{
				return cachedState;
			}
			string enumName = animationType.ToString();
			string targetState = enumName;
			RuntimeAnimatorController controller = ((animator != null) ? animator.runtimeAnimatorController : null);
			if (TryResolveFromControllerCache(controller, animationType, out var cachedControllerState) && !string.IsNullOrEmpty(cachedControllerState))
			{
				targetState = cachedControllerState;
			}
			else if (controller != null)
			{
				AnimationClip[] clips = controller.animationClips;
				foreach (AnimationClip clip in clips)
				{
					if (!(clip == null) && !string.IsNullOrEmpty(clip.name) && clip.name.IndexOf(enumName, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						targetState = clip.name;
						break;
					}
				}
			}
			_fallbackStateCache[animationType] = targetState;
			return targetState;
		}

		private void WarmupStateHashCache()
		{
			for (int i = 0; i < s_animationTypes.Length; i++)
			{
				AnimationType type = s_animationTypes[i];
				if (_cache.TryGetValue(type, out var mapped) && !string.IsNullOrEmpty(mapped.StateName))
				{
					GetOrCreateStateHash(type, mapped.StateName);
					continue;
				}
				string fallback = ResolveFallbackStateName(type);
				if (!string.IsNullOrEmpty(fallback))
				{
					GetOrCreateStateHash(type, fallback);
				}
			}
		}

		private int GetOrCreateStateHash(AnimationType animationType, string stateName)
		{
			if (_stateHashCache.TryGetValue(animationType, out var cached))
			{
				return cached;
			}
			int hash = Animator.StringToHash(stateName);
			_stateHashCache[animationType] = hash;
			return hash;
		}

		private void WarmupControllerFallbackCache()
		{
			RuntimeAnimatorController controller = ((animator != null) ? animator.runtimeAnimatorController : null);
			if (controller == null)
			{
				return;
			}
			int controllerId = controller.GetInstanceID();
			if (s_controllerFallbackCache.ContainsKey(controllerId))
			{
				return;
			}
			Dictionary<AnimationType, string> map = new Dictionary<AnimationType, string>(s_animationTypes.Length);
			AnimationClip[] clips = controller.animationClips;
			for (int t = 0; t < s_animationTypes.Length; t++)
			{
				AnimationType animType = s_animationTypes[t];
				string enumName = animType.ToString();
				string resolved = enumName;
				if (clips != null)
				{
					foreach (AnimationClip clip in clips)
					{
						if (!(clip == null) && !string.IsNullOrEmpty(clip.name) && clip.name.IndexOf(enumName, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							resolved = clip.name;
							break;
						}
					}
				}
				map[animType] = resolved;
			}
			s_controllerFallbackCache[controllerId] = map;
		}

		private static bool TryResolveFromControllerCache(RuntimeAnimatorController controller, AnimationType animationType, out string stateName)
		{
			stateName = null;
			if (controller == null)
			{
				return false;
			}
			int controllerId = controller.GetInstanceID();
			if (!s_controllerFallbackCache.TryGetValue(controllerId, out var map) || map == null)
			{
				return false;
			}
			return map.TryGetValue(animationType, out stateName);
		}

		private float ComputeAnimationClipLength(AnimationType animationType)
		{
			RuntimeAnimatorController controller = ((animator != null) ? animator.runtimeAnimatorController : null);
			if (controller == null)
			{
				return 0f;
			}
			string targetState = null;
			targetState = ((!_cache.TryGetValue(animationType, out var mapped) || string.IsNullOrEmpty(mapped.StateName)) ? ResolveFallbackStateName(animationType) : mapped.StateName);
			string enumName = animationType.ToString();
			float fallbackLength = 0f;
			AnimationClip[] clips = controller.animationClips;
			if (clips == null || clips.Length == 0)
			{
				return 0f;
			}
			foreach (AnimationClip clip in clips)
			{
				if (!(clip == null) && !string.IsNullOrEmpty(clip.name))
				{
					if (!string.IsNullOrEmpty(targetState) && string.Equals(clip.name, targetState, StringComparison.OrdinalIgnoreCase))
					{
						return Mathf.Max(0f, clip.length);
					}
					if (fallbackLength <= 0f && clip.name.IndexOf(enumName, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						fallbackLength = Mathf.Max(0f, clip.length);
					}
				}
			}
			return fallbackLength;
		}
	}
}
