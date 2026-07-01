using System;
using System.Collections;
using GamePlay.Entities;
using KBCore.Refs;
using Pools;
using UnityEngine;
using UnityEngine.Serialization;

namespace GamePlay.Effects
{
    public class VisualEffect : PoolEntity
    {
        [Header("VFX Matching")]
        // Nếu để trống: chỉ match theo EntityType. Nếu có giá trị: match thêm theo Unity tag của hitable GameObject.
        [SerializeField] public string VfxTag;

        [Header("Auto Play")]
        [SerializeField] private bool autoPlay = true;

        [Header("Auto Die")]
        [SerializeField] private bool autoDestroy = true;
        [SerializeField] private float waitForDestroy = 0.5f;

        [Header("Visual")]
        [SerializeField] private bool particleEffect;
        [SerializeField] protected ParticleSystem[] particles;


        protected override void OnValidate()
        {
            base.OnValidate();

            if (particleEffect && particles.Length == 0)
            {
                particles = GetComponentsInChildren<ParticleSystem>();
            }
        }

        public override void OnSpawn()
        {
            if (autoPlay)
            {
                StartCoroutine(PlayEffectNextFrameCoroutine());
            }

            if (autoDestroy)
            {
                AutoDie();
            }

        }

        private IEnumerator PlayEffectNextFrameCoroutine()
        {
            // Delay 1 frame so PoolSystem.SpawnInternal can set the parent transform
            // before particles start — prevents all DoT tick VFX from playing at the pool root position.
            yield return null;
            PlayEffect();
        }

        public virtual void PlayEffect(bool repeat = false)
        {
            try
            {
                if (particleEffect)
                {
                    foreach (var particle in particles)
                    {
                        if (particle == null) return;

                        if (repeat && particle.isPlaying) particle.Stop();

                        particle.Play();
                    }
                }
            }
            catch (Exception e) { }
        }

        public virtual void StopEffect()
        {
            try
            {
                if (particleEffect)
                {
                    foreach (var particle in particles)
                    {
                        if (particle == null) return;

                        if (particle.isPlaying) particle.Stop();
                    }
                }
            }
            catch (Exception e) { }
        }

        public void StopAnDie(float time)
        {
            StopEffect();

            StartCoroutine(DespawnIntervalCoroutine(time));
        }

        private void AutoDie()
        {
            StartCoroutine(DespawnIntervalCoroutine(waitForDestroy));
        }

        private IEnumerator DespawnIntervalCoroutine(float timeToWait)
        {
            if (this == null || this.gameObject == null) yield break;
            
            yield return new WaitForSeconds(timeToWait);
            
            if (this != null && this.gameObject != null && this.gameObject.activeSelf)
            {
                this.Despawn();
            }
        }

    }
}

