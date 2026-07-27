using System;
using GamePlay.Effects.Particles;
using DG.Tweening;
using UnityEngine;

namespace GamePlay.Effects
{
    [Serializable]
    public class ParticleFadeConfig
    {
        public float LengthFadeMin = 0.1f;
        public float LengthFadeMax = 2f;
        public float DefaultFadeDuration = 1f;

        public string ColorPropertyName = "_Color"; // Hoặc "_TintColor"
        public string LengthFadePropertyName = "_LengthFade"; // Khớp với Shader OmniShade
    }

    [Serializable]
    public class ParticleFadeEffect_SpaceGate : IParticleEffect
    {
        [SerializeField] private ParticleFadeConfig _config;
        [SerializeField] private ParticleSystemRenderer[] _renderers;

        // Caching
        private Color[] _baseColors;
        private MaterialPropertyBlock _mpb;
        private int _colorId;
        private int _lengthFadeId;


        // Trạng thái runtime
        private float _currentAlpha = 1f;
        private Tweener _fadeTween;


        #region IEffect Implementation


        public void Initialize(Transform ownerTransform)
        {
            if (ownerTransform == null) return;

            _colorId = Shader.PropertyToID(_config.ColorPropertyName);
            _lengthFadeId = Shader.PropertyToID(_config.LengthFadePropertyName);
            _mpb = new MaterialPropertyBlock();

            // Tìm toàn bộ ParticleSystemRenderer trên object này và các con của nó
            _baseColors = new Color[_renderers.Length];

            for (int i = 0; i < _renderers.Length; i++)
            {
                var renderer = _renderers[i];
                if (renderer != null && renderer.sharedMaterial != null)
                {
                    // Lưu lại màu gốc của Material để khi đổi Alpha không làm hỏng màu RGB
                    _baseColors[i] = renderer.sharedMaterial.HasProperty(_colorId)
                        ? renderer.sharedMaterial.GetColor(_colorId)
                        : Color.white;
                }
            }

            // Đặt trạng thái ban đầu (Hiển thị đầy đủ)
            FadeCloseInstant();
        }



        /// <summary>
        /// Apply: Kích hoạt hiệu ứng Fade Open (Mờ đi)
        /// </summary>
        public void Apply()
        {
            FadeOpen(_config.DefaultFadeDuration);
        }

        /// <summary>
        /// Cancel: Dừng hiệu ứng ngay lập tức và khôi phục trạng thái ban đầu (Rõ lại)
        /// </summary>
        public void Cancel()
        {
            CancelCurrentMotion();
            FadeCloseInstant();
        }

        public void Dispose()
        {
            CancelCurrentMotion();

            // Xóa tham chiếu để dọn rác (GC)
            _renderers = null;
            _baseColors = null;
            _mpb = null;
        }

        #endregion

        #region Mở rộng: Các hàm điều khiển linh hoạt

        /// <summary>
        /// Fade mờ dần (Alpha 1 -> 0, LengthFade Min -> Max)
        /// </summary>
        public void FadeOpen(float? duration = null)
        {
            float fadeTime = duration ?? _config.DefaultFadeDuration;
            RunFade(0f, fadeTime);
        }

        /// <summary>
        /// Fade rõ dần (Alpha 0 -> 1, LengthFade Max -> Min)
        /// </summary>
        public void FadeClose(float? duration = null)
        {
            float fadeTime = duration ?? _config.DefaultFadeDuration;
            RunFade(1f, fadeTime);
        }

        /// <summary>
        /// Biến mất ngay lập tức (Không tốn chi phí Tween)
        /// </summary>
        public void FadeOpenInstant()
        {
            CancelCurrentMotion();
            ApplyVisuals(0f);
        }

        /// <summary>
        /// Hiện ra ngay lập tức
        /// </summary>
        public void FadeCloseInstant()
        {
            CancelCurrentMotion();
            ApplyVisuals(1f);
        }

        #endregion

        #region Core Logic

        private void RunFade(float targetAlpha, float duration)
        {
            CancelCurrentMotion();

            // Bỏ qua nếu alpha đã đạt target (Tránh chạy tween thừa)
            if (Mathf.Abs(_currentAlpha - targetAlpha) < 0.001f) return;

            _fadeTween = DOTween.To(() => _currentAlpha, x => ApplyVisuals(x), targetAlpha, duration)
                .SetEase(Ease.InOutSine);
        }

        private void ApplyVisuals(float alpha)
        {
            _currentAlpha = alpha;

            // Công thức: Khi alpha = 1 -> lengthFade = Min. Khi alpha = 0 -> lengthFade = Max.
            float currentLengthFade = Mathf.Lerp(_config.LengthFadeMax, _config.LengthFadeMin, alpha);

            if (_renderers == null || _mpb == null) return;

            for (int i = 0; i < _renderers.Length; i++)
            {
                var renderer = _renderers[i];
                if (renderer == null) continue;

                renderer.GetPropertyBlock(_mpb);

                // Chỉnh sửa alpha nhưng giữ nguyên RGB
                Color col = _baseColors[i];
                col.a *= alpha;

                _mpb.SetColor(_colorId, col);
                _mpb.SetFloat(_lengthFadeId, currentLengthFade);

                renderer.SetPropertyBlock(_mpb);
            }
        }


        private void CancelCurrentMotion()
        {
            if (_fadeTween != null && _fadeTween.IsActive())
            {
                _fadeTween.Kill();
                _fadeTween = null;
            }
        }

        #endregion
    }
}
