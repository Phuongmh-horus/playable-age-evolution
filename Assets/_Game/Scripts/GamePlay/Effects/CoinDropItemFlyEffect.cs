using System;
using UnityEngine;
using Pools;
using DG.Tweening;

namespace GamePlay.Effects
{
    [DisallowMultipleComponent]
    public class CoinDropItemFlyEffect : MonoBehaviour, IPoolable
    {
        [Header("Rotation Settings")]
        [SerializeField] private Vector3 rotationAxis = Vector3.up;
        [SerializeField] private float minRotationSpeed = 360f;
        [SerializeField] private float maxRotationSpeed = 720f;
        [SerializeField] private bool rotateAlways = true;

        [Header("Flight Curve Settings")]
        [SerializeField] private float defaultDuration = 0.5f;
        [SerializeField] private float arcHeight = 2.0f;
        [SerializeField] private float lateralSpread = 1.0f;
        [SerializeField] private float startScale = 1.0f;
        [SerializeField] private float endScale = 0.65f;
        [SerializeField] private bool autoDespawnOnComplete = true;

        private float _currentRotationSpeed;
        private bool _isFlying;
        private Tween _flightTween;

        private void Awake()
        {
            InitRotationSpeed();
        }

        private void OnEnable()
        {
            InitRotationSpeed();
        }

        private void Update()
        {
            if (rotateAlways || _isFlying)
            {
                transform.Rotate(rotationAxis, _currentRotationSpeed * Time.deltaTime, Space.Self);
            }
        }

        public void New()
        {
            StopActiveFlight();
            transform.localScale = Vector3.one * startScale;
            InitRotationSpeed();
            _isFlying = false;
        }

        public void Free()
        {
            StopActiveFlight();
            _isFlying = false;
        }

        private void InitRotationSpeed()
        {
            _currentRotationSpeed = UnityEngine.Random.Range(minRotationSpeed, maxRotationSpeed);
            if (UnityEngine.Random.value > 0.5f)
            {
                _currentRotationSpeed *= -1f;
            }
        }

        public void StopActiveFlight()
        {
            if (_flightTween != null && _flightTween.IsActive())
            {
                _flightTween.Kill();
                _flightTween = null;
            }
            _isFlying = false;
        }

        public void FlyTo(Vector3 startPos, Vector3 targetPos, float duration = -1f, float customArcHeight = -1f, Action onComplete = null)
        {
            FlyTo(startPos, () => targetPos, duration, customArcHeight, onComplete);
        }

        public void FlyTo(Vector3 startPos, Func<Vector3> getTargetWorldPos, float duration = -1f, float customArcHeight = -1f, Action onComplete = null)
        {
            StopActiveFlight();
            _isFlying = true;

            float actualDuration = duration > 0f ? duration : defaultDuration;
            float actualHeight = customArcHeight >= 0f ? customArcHeight : arcHeight;

            transform.position = startPos;
            transform.localScale = Vector3.one * startScale;

            Vector3 endPosInit = getTargetWorldPos != null ? getTargetWorldPos() : startPos;
            Vector3 midPoint = Vector3.Lerp(startPos, endPosInit, 0.5f);
            Vector3 randomOffset = new Vector3(
                UnityEngine.Random.Range(-lateralSpread, lateralSpread),
                actualHeight + UnityEngine.Random.Range(0f, actualHeight * 0.5f),
                UnityEngine.Random.Range(-lateralSpread, lateralSpread)
            );
            Vector3 controlPoint = midPoint + randomOffset;

            _flightTween = DOVirtual.Float(0f, 1f, actualDuration, t =>
            {
                if (this == null || transform == null) return;
                float easeT = t * t * (3f - 2f * t);

                Vector3 currentEndPos = getTargetWorldPos != null ? getTargetWorldPos() : endPosInit;
                Vector3 p0p1 = Vector3.Lerp(startPos, controlPoint, easeT);
                Vector3 p1p2 = Vector3.Lerp(controlPoint, currentEndPos, easeT);
                transform.position = Vector3.Lerp(p0p1, p1p2, easeT);

                float s = Mathf.Lerp(startScale, endScale, easeT);
                transform.localScale = Vector3.one * s;
            })
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                if (this == null || transform == null) return;
                if (getTargetWorldPos != null)
                {
                    transform.position = getTargetWorldPos();
                }
                transform.localScale = Vector3.one * endScale;
                _isFlying = false;

                onComplete?.Invoke();

                if (autoDespawnOnComplete)
                {
                    PoolSystem.Despawn(transform);
                }
            });
        }

        public void AnimateParabolaTo(Vector3 startPos, Vector3 targetPos, float duration = -1f, float parabolaHeight = -1f, Action onComplete = null)
        {
            StopActiveFlight();
            _isFlying = true;

            float actualDuration = duration > 0f ? duration : defaultDuration;
            float actualHeight = parabolaHeight >= 0f ? parabolaHeight : arcHeight;

            transform.position = startPos;
            transform.localScale = Vector3.one * startScale;

            _flightTween = DOVirtual.Float(0f, 1f, actualDuration, t =>
            {
                if (this == null || transform == null) return;
                float easeT = t * t * (3f - 2f * t);

                Vector3 pos = Vector3.Lerp(startPos, targetPos, easeT);
                pos.y += actualHeight * 4f * easeT * (1f - easeT);
                transform.position = pos;

                float s = Mathf.Lerp(startScale, endScale, easeT);
                transform.localScale = Vector3.one * s;
            })
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                if (this == null || transform == null) return;
                transform.position = targetPos;
                transform.localScale = Vector3.one * endScale;
                _isFlying = false;

                onComplete?.Invoke();

                if (autoDespawnOnComplete)
                {
                    PoolSystem.Despawn(transform);
                }
            });
        }

        private void OnDisable()
        {
            StopActiveFlight();
        }

        private void OnDestroy()
        {
            StopActiveFlight();
        }

        public static void SpawnAndFly(Transform prefab, Vector3 startPos, Func<Vector3> getTargetPos, int count = 1, float duration = 2.5f, float arcHeight = 2.5f, Action onComplete = null)
        {
            if (prefab == null || count <= 0)
            {
                onComplete?.Invoke();
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Vector3 randomOffset = count > 1 ? new Vector3(
                    UnityEngine.Random.Range(-2f, 2f),
                    UnityEngine.Random.Range(0f, 0.8f),
                    UnityEngine.Random.Range(-2f, 2f)
                ) : Vector3.zero;

                Vector3 coinStartPos = startPos + randomOffset;
                Quaternion randomRot = Quaternion.Euler(
                    UnityEngine.Random.Range(-30f, 30f),
                    UnityEngine.Random.Range(0f, 360f),
                    UnityEngine.Random.Range(-30f, 30f)
                );

                Transform coinTr = PoolSystem.Spawn(prefab, coinStartPos, randomRot);
                if (coinTr == null) continue;

                coinTr.gameObject.SetActive(true);
                var flyer = coinTr.GetComponent<CoinDropItemFlyEffect>();
                if (flyer == null)
                {
                    flyer = coinTr.gameObject.AddComponent<CoinDropItemFlyEffect>();
                }

                float randomDuration = count > 1 ? duration * UnityEngine.Random.Range(0.75f, 1.25f) : duration;
                float randomHeight = count > 1 ? arcHeight * UnityEngine.Random.Range(0.7f, 1.3f) : arcHeight;

                flyer.FlyTo(coinStartPos, getTargetPos, randomDuration, randomHeight, i == 0 ? onComplete : null);
            }
        }

        public static void SpawnAndFly(Transform prefab, Vector3 startPos, Vector3 targetPos, int count = 1, float duration = 2.5f, float arcHeight = 2f, Action onComplete = null)
        {
            SpawnAndFly(prefab, startPos, () => targetPos, count, duration, arcHeight, onComplete);
        }
    }
}
