using System;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace PlayerArmy
{
	[DisallowMultipleComponent]
	public class PlayerArmyEffectSystem : MonoBehaviour
	{
		[SerializeField]
		private EffectComponent effectComponent;

		private void Awake()
		{
			ResolveEffectComponent();
		}

		public void Initialize()
		{
			ResolveEffectComponent();
			effectComponent?.Initialize();
		}

		public void PlayEffect(EffectType effectType, Transform anchor = null, Action onComplete = null, float waitForAction = 0f)
		{
			EffectComponent component = ResolveEffectComponent();
			if (component == null || effectType == EffectType.None)
			{
				onComplete?.Invoke();
				return;
			}
			Transform target = ((anchor != null) ? anchor : base.transform);
			component.PlayEffect(effectType, target.position, target.rotation, target, waitForAction, onComplete);
		}

		public void PlayEffectAt(EffectType effectType, Vector3 position, Quaternion rotation, Transform parent = null, Action onComplete = null, float waitForAction = 0f)
		{
			EffectComponent component = ResolveEffectComponent();
			if (component == null || effectType == EffectType.None)
			{
				onComplete?.Invoke();
			}
			else
			{
				component.PlayEffect(effectType, position, rotation, (parent != null) ? parent : base.transform, waitForAction, onComplete);
			}
		}

		public void PlayOnUnit(ArmyUnit unit, EffectType effectType, Action onComplete = null, float waitForAction = 0f)
		{
			if (unit == null)
			{
				onComplete?.Invoke();
			}
			else
			{
				PlayEffect(effectType, unit.transform, onComplete, waitForAction);
			}
		}

		private EffectComponent ResolveEffectComponent()
		{
			if (effectComponent != null)
			{
				return effectComponent;
			}
			effectComponent = GetComponentInChildren<EffectComponent>(true);
			return effectComponent;
		}
	}
}
