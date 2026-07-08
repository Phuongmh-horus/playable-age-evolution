using UnityEngine;

namespace GamePlay.ComponentSystems
{
    public class SimpleDistanceLOD : MonoBehaviour
    {
        [Tooltip("The renderers to disable when far away.")]
        public Renderer[] renderers;

        [Tooltip("Distance at which the object is considered far and renderers are disabled.")]
        public float farDistance = 1000;

        [Tooltip("Distance at which the object is considered near and renderers are enabled.")]
        public float nearDistance = 800f;

        [Tooltip("How often to check distance (in seconds).")]
        public float checkInterval = 0.5f;

        private Transform _mainCameraTransform;
        private float _nextCheckTime;
        private bool _isVisible = true;

        private void Start()
        {
            if (Camera.main != null)
            {
                _mainCameraTransform = Camera.main.transform;
            }

            if (renderers == null || renderers.Length == 0)
            {
                renderers = GetComponentsInChildren<Renderer>(true);
            }

            // Randomize first check to avoid spikes
            _nextCheckTime = Time.time + Random.Range(0f, checkInterval);
        }

        private void Update()
        {
            if (_mainCameraTransform == null) return;

            if (Time.time >= _nextCheckTime)
            {
                _nextCheckTime = Time.time + checkInterval;
                CheckDistance();
            }
        }

        private void CheckDistance()
        {
            float sqrDistance = (transform.position - _mainCameraTransform.position).sqrMagnitude;

            if (_isVisible && sqrDistance > farDistance * farDistance)
            {
                SetRenderersEnabled(false);
            }
            else if (!_isVisible && sqrDistance < nearDistance * nearDistance)
            {
                SetRenderersEnabled(true);
            }
        }

        private void SetRenderersEnabled(bool enabledState)
        {
            _isVisible = enabledState;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].enabled = enabledState;
                }
            }
        }
    }
}
