using System.Collections;
using UnityEngine;
using System.Collections.Generic;

namespace GamePlay.Effects
{
    public class TimedAutoDisable : MonoBehaviour
    {
        private ParticleSystem[] _particleSystems;
        private float _disableTime;
        private bool _isActive;

        private static readonly List<TimedAutoDisable> _activeInstances = new List<TimedAutoDisable>(128);

        public static void TickActiveInstances(float dt)
        {
            if (_activeInstances.Count == 0) return;  // Early exit: no active instances

            float now = Time.time;  // Cache Time.time once per call
            for (int i = _activeInstances.Count - 1; i >= 0; i--)
            {
                var instance = _activeInstances[i];
                if (instance != null && instance._isActive)
                {
                    if (now >= instance._disableTime)
                    {
                        instance._isActive = false;
                        instance.gameObject.SetActive(false);
                        _activeInstances.RemoveAt(i);
                    }
                }
                else
                {
                    _activeInstances.RemoveAt(i);
                }
            }
        }

        private void Awake()
        {
            _particleSystems = GetComponentsInChildren<ParticleSystem>(true);
        }

        public void Play(float lifeTime)
        {
            if (_particleSystems == null || _particleSystems.Length == 0)
                _particleSystems = GetComponentsInChildren<ParticleSystem>(true);

            gameObject.SetActive(false);
            gameObject.SetActive(true);

            for (int i = 0; i < _particleSystems.Length; i++)
            {
                var ps = _particleSystems[i];
                if (ps == null) continue;
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ps.Play(true);
            }

            _disableTime = Time.time + Mathf.Max(0.05f, lifeTime);

            if (!_isActive)
            {
                _isActive = true;
                _activeInstances.Add(this);
            }
        }

        private void OnDisable()
        {
            _isActive = false;
        }
    }
}
