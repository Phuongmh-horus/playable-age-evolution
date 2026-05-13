using System;
using UnityEngine;

namespace GamePlay.ComponentSystems
{
	public interface IEffector : IComponent
	{
		void PlayEffect(EffectType effectType, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), Transform parent = null, float waitForAction = 0.5f, Action onComplete = null);
	}
}
