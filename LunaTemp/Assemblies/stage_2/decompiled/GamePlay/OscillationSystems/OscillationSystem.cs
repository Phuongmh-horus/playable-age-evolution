using System.Collections.Generic;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using UnityEngine;

namespace GamePlay.OscillationSystems
{
	public class OscillationSystem : MonoSingleton<OscillationSystem>
	{
		private struct OscEntry
		{
			public Transform Transform;

			public IOscillator Oscillator;

			public Vector3 BaseLocalPos;

			public float MidPoint;

			public float Radius;

			public float Phase;

			public bool IsActive;
		}

		[SerializeField]
		private float _speed = 1.5f;

		private readonly List<OscEntry> _entries = new List<OscEntry>(128);

		public static void Register(Transform unitTransform, CapabilityPack pack, CapabilityFlags flags)
		{
			if (!(MonoSingleton<OscillationSystem>.Instance == null) && (flags & CapabilityFlags.Oscillate) != 0 && pack.Oscillator != null)
			{
				MonoSingleton<OscillationSystem>.Instance.RegisterInternal(unitTransform, pack.Oscillator);
			}
		}

		public static void Register(Transform unitTransform, IOscillator oscillator)
		{
			if (!(MonoSingleton<OscillationSystem>.Instance == null))
			{
				MonoSingleton<OscillationSystem>.Instance.RegisterInternal(unitTransform, oscillator);
			}
		}

		public static void Unregister(IOscillator oscillator)
		{
			if (!(MonoSingleton<OscillationSystem>.Instance == null))
			{
				MonoSingleton<OscillationSystem>.Instance.UnregisterInternal(oscillator);
			}
		}

		public void ManualUpdate()
		{
			if (_entries.Count == 0)
			{
				return;
			}
			float now = Time.time;
			for (int i = _entries.Count - 1; i >= 0; i--)
			{
				OscEntry e = _entries[i];
				if (!e.IsActive || e.Transform == null || IsUnityNull(e.Oscillator))
				{
					_entries.RemoveAt(i);
				}
				else
				{
					float t = (now + e.Phase) * _speed;
					float offsetX = e.MidPoint + Mathf.Sin(t) * e.Radius;
					Vector3 p = e.BaseLocalPos;
					p.x = e.BaseLocalPos.x + offsetX;
					e.Transform.localPosition = p;
					_entries[i] = e;
				}
			}
		}

		private void RegisterInternal(Transform unitTransform, IOscillator component)
		{
			if (!(unitTransform == null) && component != null && !IsUnityNull(component))
			{
				float radius = (component.RightOffset + component.LeftOffset) * 0.5f;
				float midPoint = component.RightOffset - radius;
				OscEntry oscEntry = default(OscEntry);
				oscEntry.Transform = unitTransform;
				oscEntry.Oscillator = component;
				oscEntry.BaseLocalPos = unitTransform.localPosition;
				oscEntry.Radius = radius;
				oscEntry.MidPoint = midPoint;
				oscEntry.Phase = Random.Range(0f, 10f);
				oscEntry.IsActive = true;
				OscEntry entry = oscEntry;
				_entries.Add(entry);
			}
		}

		private void UnregisterInternal(IOscillator oscillator)
		{
			if (oscillator == null)
			{
				return;
			}
			for (int i = _entries.Count - 1; i >= 0; i--)
			{
				if (_entries[i].Oscillator == oscillator)
				{
					_entries.RemoveAt(i);
					break;
				}
			}
		}

		private static bool IsUnityNull(object obj)
		{
			if (obj == null)
			{
				return true;
			}
			if (obj is Object uo)
			{
				return uo == null;
			}
			return false;
		}
	}
}
